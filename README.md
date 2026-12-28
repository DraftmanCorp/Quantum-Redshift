"Quantum RedCompShift" is an unofficial project aiming to bring "Quantum Redshift", the futuristic Xbox racing game originally released in 2002, to Windows through static recompilation of its original Xbox executable with a fresh new HD texture pack (in progress).
The goal is to preserve the original game experience while providing modern PC functionality, configurable graphics settings, new textures and a dedicated launcher.

<p align="center">
  <a href="https://draftmancorp.github.io/Quantum-Redshift-Recompiled/" target="_blank">
    <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/docs/images/adm.jpg?raw=true"
         alt="Quantum RedCompShift - Texture Comparison"
         width="800"/>
  </a>
</p>

<p align="center">
  <a href="https://draftmancorp.github.io/Quantum-Redshift-Recompiled/" target="_blank">
    <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/docs/images/marcus.jpg?raw=true"
         alt="Quantum RedCompShift - Texture Comparison"
         width="800"/>
  </a>
</p>

<p align="center">
  <a href="https://draftmancorp.github.io/Quantum-Redshift-Recompiled/" target="_blank">
    <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/docs/images/vladimir.jpg?raw=true"
         alt="Quantum RedCompShift - Texture Comparison"
         width="800"/>
  </a>
</p>

<p align="center">
  <a href="https://draftmancorp.github.io/Quantum-Redshift-Recompiled/" target="_blank">
    <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/docs/images/jordan.jpg?raw=true"
         alt="Quantum RedCompShift - Texture Comparison"
         width="800"/>
  </a>
</p>

### AVATARS REMAPPED
<p align="center">
  <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/Remapping 1.png?raw=true" alt="Sublime's custom image"/>
</p>

🚀 Features
- Xbox-to-Windows Recompilation: Recompilation of the original Xbox game executable.
- Direct3D 12 Rendering: Modern graphics runtime for Windows.
- XAudio2 Audio: Windows audio backend.
- DirectSound and Direct3D 8 Compatibility: Initial API mapping and compatibility hooks for the original XDK 4721 environment.
- Dedicated Windows Launcher: Manage game files, compilation, launching, and configuration from one interface.
- Graphics Configuration: Resolution, fullscreen/windowed mode, VSync, HDR, FPS limit, internal rendering resolution, anisotropic filtering, and renderer selection.
- In-Game Settings Overlay: Change supported graphics settings without leaving the game.
- Performance Monitoring: Optional in-game FPS and frame-time counter.
- Keyboard Support: Play using WASD or arrow keys, with configurable controller-based overlay shortcuts.
- Custom Save Directory: Choose where game saves are stored.
- Multilingual Interface: Launcher and game language selection (English, Italian, French, German, and Spanish).
- GitHub Update Checking: Built-in launcher update checker.

🛠️ Current Development Status
Quantum RedCompShift is an early-stage project under active development.
The original game code has been successfully recompiled (33 files), and the Windows runtime can launch the game, pass the initial loading stages, and reach an actual race. Core compatibility work is ongoing. Not all original game functionality and features have been verified or fully implemented yet.

📋 Requirements
- A Windows PC.
- A legally obtained copy of the original Xbox version of Quantum Redshift.
- The original game files required by the recompilation process.
  
💻 Build without sdk/ and generated/
This repository does not include `sdk/` (third-party Xbox XBE Recomp SDK)
and `generated/` (code derived from the game).
To build:
1. Get the Xbox XBE Recomp SDK and put it in `sdk/`.
2. Put your legal copy of `default.xbe` in `assets/` (local junction).
3. Run `xbe_recomp` to generate the `generated/` folder.
4. Run `build.bat` (or use CMake).

<p align="center">
  <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/Title_mini.png?raw=true" alt="Sublime's custom image"/>
</p>

⚖️ Disclaimer
Quantum RedCompShift is an unofficial, non-commercial fan project. It is not affiliated with, endorsed by, or associated with Microsoft, Curly Monsters Ltd., or any of the original game's rights holders.
All original game assets, trademarks, and intellectual property remain the property of their respective owners.
This project focuses on recompiling the original game code. It does not claim ownership of the original game or its content.
You must provide your own legally obtained copy of Quantum Redshift.

🙏 Credits & Acknowledgements
Special thanks to the original creators of Quantum Redshift (2002):
- Curly Monsters Ltd. — Original game development.
- Microsoft Game Studios — Original game publisher.
Quantum Redshift and all associated game assets, characters, trademarks, and intellectual property belong to their respective rights holders.

🛠️ Technology & Third-Party Software
This project makes use of the following third-party technologies and open-source software:
- Xbox XBE Recomp — Xbox executable static recompilation technology.
- SDL — Cross-platform development library.
- Dear ImGui — Immediate-mode graphical user interface.
- toml++ — TOML configuration file parser.
- LLVM — Compiler infrastructure.
- DirectX Shader Compiler (DXC) — Shader compilation infrastructure.
We are grateful to the developers and contributors of these projects for making their work available to the community.

❤️ Community & Preservation
This project would not be possible without the work of the developers who created the original game and the open-source community whose tools make game preservation and recompilation possible. Quantum RedCompShift is an independent fan-made preservation project, created to help keep a classic Xbox racing game accessible on modern Windows systems.

⚖️ Copyright & Trademarks
All trademarks, copyrights, and intellectual property related to Quantum Redshift remain the property of their respective owners.
Third-party software remains subject to its own licenses and copyright notices. See THIRD_PARTY.txt for additional licensing information.
