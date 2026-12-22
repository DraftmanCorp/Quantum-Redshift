// Hooks for default.xbe.
#include <chrono>
#include <cstdint>

#include "xdk/hle.h"

using namespace kernel;

// 0x0013AB9F: IDirectSound_GetTime (XDK 4721 calls the import thunk it wraps; not in the SDK's HLE table).
// Writes the mixer time as a 64-bit REFERENCE_TIME (100 ns units) and returns S_OK.
X86_FUNC(sub_0013AB9F) {
    uint32_t out = R32(ctx.esp + 8);
    if (out) {
        using namespace std::chrono;
        static const steady_clock::time_point start = steady_clock::now();
        uint64_t t = uint64_t(duration_cast<nanoseconds>(steady_clock::now() - start).count() / 100);
        W32(out, uint32_t(t));
        W32(out + 4, uint32_t(t >> 32));
    }
    ctx.eax = 0;
    ctx.esp += 12;  // ret 8
}

// 0x0013B808: IDirectSoundBuffer_SetDistanceFactor (not used by the SDK's mixer): accept and apply at once.
X86_FUNC(sub_0013B808) {
    ctx.eax = 0;
    ctx.esp += 16;  // ret 12
}
