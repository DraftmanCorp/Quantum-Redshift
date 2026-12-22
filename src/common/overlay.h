#pragma once

// drawn by the runtime each frame: the FPS counter when perf_overlay is on, and the live graphics
// settings overlay, shown and hidden only with the keyboard key and controller buttons
void OverlayUi(double fps);
// window thread: the keyboard key that shows and hides the settings overlay
bool OverlayMessage(void* hwnd, uint32_t msg, uintptr_t wp, intptr_t lp, intptr_t* result);
