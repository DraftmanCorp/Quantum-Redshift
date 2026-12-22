// in-game overlay: FPS bar, frame time and the graphics settings that apply while the game runs
#ifndef WIN32_LEAN_AND_MEAN
#define WIN32_LEAN_AND_MEAN
#endif
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>

#include <algorithm>
#include <atomic>
#include <cstdint>
#include <cstdio>
#include <initializer_list>
#include <utility>

#include <imgui.h>

#include "app/app.h"
#include "core/input.h"
#include "core/log.h"
#include "overlay.h"

namespace {

std::atomic<bool> g_visible = false;
std::atomic<bool> g_focus = false;  // the overlay window takes keyboard focus when it opens
bool g_prev_pad = false;            // controller combo held on the last frame

void SetVisible(bool visible) {
    if (g_visible.exchange(visible) == visible) return;
    g_focus = visible;
    LOGR("overlay: %s", visible ? "shown" : "hidden");
}

// controller button ids as the settings file has them: 0 none
bool ButtonHeld(uint32_t id, uint16_t buttons, const uint8_t analog[8]) {
    switch (id) {
        case 1: return (buttons & 0x0040) != 0;  // left stick click (L3)
        case 2: return (buttons & 0x0080) != 0;  // right stick click (R3)
        case 3: return (buttons & 0x0010) != 0;  // Start
        case 4: return (buttons & 0x0020) != 0;  // Back
        case 5: return analog[0] != 0;           // A
        case 6: return analog[1] != 0;           // B
        case 7: return analog[2] != 0;           // X
        case 8: return analog[3] != 0;           // Y
        case 9: return analog[6] != 0;           // left trigger
        case 10: return analog[7] != 0;          // right trigger
        case 11: return analog[4] != 0;          // left bumper
        case 12: return analog[5] != 0;          // right bumper
        case 13: return (buttons & 0x0001) != 0; // d-pad up
        case 14: return (buttons & 0x0002) != 0; // d-pad down
        case 15: return (buttons & 0x0004) != 0; // d-pad left
        case 16: return (buttons & 0x0008) != 0; // d-pad right
    }
    return false;
}

// true once each time the controller buttons go down together
bool PadToggled(const app::Settings& s) {
    bool toggled = false;
    if (s.overlay_pad1 || s.overlay_pad2) {
        uint16_t buttons = 0;
        uint8_t analog[8] = {};
        for (int port = 0; port < 4; port++) {
            input::Pad p = input::Poll(port);
            if (!p.connected) continue;
            buttons |= p.buttons;
            for (int i = 0; i < 8; i++)
                if (p.analog[i] >= 128) analog[i] = 1;
        }
        bool first = ButtonHeld(s.overlay_pad1, buttons, analog);
        bool second = s.overlay_pad2 == 0 || ButtonHeld(s.overlay_pad2, buttons, analog);
        bool down = first && second;
        toggled = down && !g_prev_pad;
        g_prev_pad = down;
    } else {
        g_prev_pad = false;
    }
    return toggled;
}

// one entry per choice; value printed when it is not in the list
bool Combo(const char* label, uint32_t& value, std::initializer_list<std::pair<uint32_t, const char*>> items) {
    char current[64] = "";
    for (const auto& [v, name] : items)
        if (v == value) snprintf(current, sizeof(current), "%s", name);
    if (!current[0]) snprintf(current, sizeof(current), "%u", value);
    bool changed = false;
    ImGui::SetNextItemWidth(170.0f);
    if (ImGui::BeginCombo(label, current)) {
        for (const auto& [v, name] : items) {
            bool selected = v == value;
            if (ImGui::Selectable(name, selected) && !selected) {
                value = v;
                changed = true;
            }
            if (selected) ImGui::SetItemDefaultFocus();
        }
        ImGui::EndCombo();
    }
    return changed;
}

void DrawSettings(app::Settings& s) {
    bool changed = false, display = false;

    if (ImGui::Checkbox("FPS counter", &s.perf_overlay)) changed = true;
    if (ImGui::Checkbox("VSync", &s.vsync)) changed = true;
    if (ImGui::Checkbox("HDR output", &s.hdr_output)) changed = true;

    changed |= Combo("FPS limit", s.fps_cap,
                     {{0, "Unlimited"}, {30, "30"}, {60, "60"}, {90, "90"}, {120, "120"}, {144, "144"}, {240, "240"},
                      {360, "360"}, {app::kFpsCapRefresh, "Monitor refresh"}});
    changed |= Combo("Internal resolution %", s.render_percent,
                     {{50, "50"}, {75, "75"}, {100, "100"}, {125, "125"}, {150, "150"}, {200, "200"}});
    changed |= Combo("Anisotropic filter", s.aniso, {{0, "Off"}, {2, "2x"}, {4, "4x"}, {8, "8x"}, {16, "16x"}});

    uint32_t renderer = uint32_t(s.renderer);
    if (Combo("Renderer", renderer,
              {{uint32_t(app::Renderer::D3D12), "Direct3D 12"}, {uint32_t(app::Renderer::D3D11), "Direct3D 11"},
               {uint32_t(app::Renderer::Vulkan), "Vulkan"}})) {
        s.renderer = app::Renderer(renderer);
        changed = true;
    }

    uint32_t mode = uint32_t(s.display_mode);
    if (Combo("Display mode", mode,
              {{uint32_t(app::DisplayMode::Windowed), "Windowed"},
               {uint32_t(app::DisplayMode::Borderless), "Borderless"},
               {uint32_t(app::DisplayMode::Fullscreen), "Fullscreen"}})) {
        s.display_mode = app::DisplayMode(mode);
        changed = true;
        display = true;
    }

    // the resolution as one number, 0 is the desktop mode
    uint32_t res = (s.width << 16) | (s.height & 0xFFFF);
    if (Combo("Resolution", res,
              {{0, "Desktop"},
               {(1280u << 16) | 720u, "1280x720"},
               {(1600u << 16) | 900u, "1600x900"},
               {(1920u << 16) | 1080u, "1920x1080"},
               {(2560u << 16) | 1440u, "2560x1440"},
               {(3440u << 16) | 1440u, "3440x1440"},
               {(3840u << 16) | 2160u, "3840x2160"}})) {
        s.width = res >> 16;
        s.height = res & 0xFFFF;
        changed = true;
        display = true;
    }

    if (display) app::ApplyDisplay();
    if (changed) {
        app::Save();
        LOGR("overlay: settings changed and saved");
    }
}

}  // namespace

void OverlayUi(double fps) {
    app::Settings& s = app::Get();
    if (PadToggled(s)) SetVisible(!g_visible);

    // the text follows the screen height
    ImGuiIO& io = ImGui::GetIO();
    io.FontGlobalScale = std::clamp(ImGui::GetMainViewport()->Size.y / 720.0f, 1.0f, 2.5f);

    // the FPS counter is a small bar of its own, on only when the setting is on
    if (s.perf_overlay) {
        ImGui::SetNextWindowPos(ImVec2(10, 10), ImGuiCond_FirstUseEver);
        ImGui::SetNextWindowBgAlpha(0.6f);
        ImGui::Begin("##fps", nullptr,
                     ImGuiWindowFlags_AlwaysAutoResize | ImGuiWindowFlags_NoSavedSettings | ImGuiWindowFlags_NoDecoration |
                         ImGuiWindowFlags_NoMove | ImGuiWindowFlags_NoFocusOnAppearing | ImGuiWindowFlags_NoNav |
                         ImGuiWindowFlags_NoInputs);
        if (fps > 0) {
            ImGui::Text("%.0f FPS   %.1f ms", fps, 1000.0 / fps);
        } else {
            ImGui::Text("-- FPS");
        }
        ImGui::End();
    }

    // the settings overlay opens only with the key combination, whatever the counter setting
    if (!g_visible) return;

    ImGui::SetNextWindowPos(ImVec2(10, s.perf_overlay ? 52 : 10), ImGuiCond_FirstUseEver);
    ImGui::SetNextWindowBgAlpha(0.85f);
    if (g_focus.exchange(false)) ImGui::SetNextWindowFocus();
    ImGui::Begin("Quantum Redshift", nullptr, ImGuiWindowFlags_AlwaysAutoResize | ImGuiWindowFlags_NoSavedSettings);
    ImGui::SeparatorText("Graphics");
    DrawSettings(s);
    ImGui::End();
}

bool OverlayMessage(void*, uint32_t msg, uintptr_t wp, intptr_t lp, intptr_t*) {
    if (msg != WM_KEYDOWN && msg != WM_SYSKEYDOWN) return false;
    const app::Settings& s = app::Get();
    if (!s.overlay_key || wp != s.overlay_key) return false;
    if (lp & 0x40000000) return false;  // auto repeat
    SetVisible(!g_visible);
    return false;
}
