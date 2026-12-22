#include "app/app.h"
#ifndef WIN32_LEAN_AND_MEAN
#define WIN32_LEAN_AND_MEAN
#endif
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>

#include <cstdint>

#include "core/input.h"
#include "overlay.h"

// console language (XC_LANGUAGE): 1 English, 2 Japanese, 3 German, 4 French, 5 Spanish, 6 Italian
static uint32_t g_language = 1;
static uint32_t Language() { return g_language ? g_language : 1; }

// keyboard on the console's controller port 1: arrows or WASD drive, Enter is A, Space is X, P is Start
static void KeyboardPad(int port, input::Pad& pad) {
    if (port != 0) return;
    auto down = [](int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; };
    bool up = down(VK_UP) || down('W'), dnd = down(VK_DOWN) || down('S');
    bool left = down(VK_LEFT) || down('A'), right = down(VK_RIGHT) || down('D');
    // the console always sees a controller on port 1, so the menus respond with the keyboard alone
    pad.connected = true;
    if (up) pad.analog[0] = 0xFF;
    if (dnd) pad.analog[1] = 0xFF;
    if (down(VK_RETURN)) pad.analog[0] = 0xFF;
    if (down('J')) pad.analog[2] = 0xFF;
    if (down('K')) pad.analog[3] = 0xFF;
    if (down('Q')) pad.analog[4] = 0xFF;
    if (down('E')) pad.analog[5] = 0xFF;
    if (down(' ')) pad.analog[2] = 0xFF;
    if (down(VK_LSHIFT)) pad.analog[3] = 0xFF;
    if (down(VK_LCONTROL)) pad.analog[7] = 0xFF;
    if (left) pad.lx = -32768;
    if (right) pad.lx = 32767;
    if (up) pad.buttons |= 0x0001;
    if (dnd) pad.buttons |= 0x0002;
    if (left) pad.buttons |= 0x0004;
    if (right) pad.buttons |= 0x0008;
    if (down('P')) pad.buttons |= 0x0010;
    if (down(VK_ESCAPE) || down(VK_BACK)) pad.buttons |= 0x0020;
}

// what the runtime asks of the game; strings must be set, hooks may stay null
const app::GameInfo app::kGame = {
    .title = L"Quantum RedCompShifht 0.1.0", // window, splash and compiler
    .short_title = L"Quantum RedCompShifht",          // message boxes
    .name = L"QuantumRedCompShifht",                    // window classes, crash dumps, handover event
    .log = "quantum_redcompshifht",                     // log file prefix
    .settings = "settings.toml",               // settings file beside the exe
    .splash = L"splash",                       // optional splash.png or splash.bmp beside the exe
    .missing = L"Put the game in the assets folder: its disc image (.iso), or default.xbe with its folders beside it.",
    .images = {{"default.xbe", "QuantumRedshift"}},  // each recompiled xbe and its exe, for title launches
    .options = {{"language", nullptr, &g_language}},  // in-game language (XC_LANGUAGE id)
    .load = nullptr,                           // reads more from the settings file's toml::table
    .save = nullptr,                           // writes more into it
    .init = nullptr,                           // after the settings load, before the window and boot
    .loaded = nullptr,                         // image in memory, before its entry point runs
    .window = nullptr,                         // the game window is up
    .message = OverlayMessage,                 // window messages first; true takes one
    .ui = OverlayUi,                           // ImGui drawing each frame
    .pad = KeyboardPad,                        // changes a polled pad
    .rumble = nullptr,                         // changes a rumble before it is set
    .releases = {},
    .frame_aspect = nullptr,
    .frame_colour = nullptr,
    .language = Language,
};
