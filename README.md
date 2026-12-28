## Quantum Redshift Recompiled
An unofficial, independent PC recompilation project aiming to bring *Quantum Redshift*, the futuristic Xbox racing game originally released in 2002, to modern Windows systems through static recompilation of its original Xbox executable.
The project also includes work on a new HD texture pack (currently in progress), with the goal of preserving the original game experience while introducing modern PC functionality, configurable graphics settings, enhanced textures and a dedicated launcher.

## A Message to the Original Developers and Rights Holders
First and foremost, I would like to express my sincere gratitude to **Curly Monsters Ltd.**, **Microsoft Game Studios**, and everyone who contributed to the creation of *Quantum Redshift*. Thank you for creating such a distinctive and memorable racing game, which still holds a special place in the memories of many players.
I created this independent project out of personal passion for the original game, technical curiosity and a desire to contribute to video game preservation.
I sincerely hope that the original developers and rights holders will understand the independent, hobbyist and non-commercial nature of my work. I have no intention of replacing or redistributing the original commercial product, competing with its legitimate distribution, or claiming ownership of anyone else's intellectual property.
**This project is a tribute to the original work, not a substitute for it.**

<p align="center">
  <a href="https://draftmancorp.github.io/Quantum-Redshift-Recompiled/" target="_blank">
    <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/docs/images/adm.jpg?raw=true"
         alt="Quantum Redshift Recompiled - Texture Comparison"
         width="800"/>
  </a>
</p>

<p align="center">
  <a href="https://draftmancorp.github.io/Quantum-Redshift-Recompiled/" target="_blank">
    <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/docs/images/marcus.jpg?raw=true"
         alt="Quantum Redshift Recompiled - Texture Comparison"
         width="800"/>
  </a>
</p>

## AVATARS REMAPPED
<p align="center">
  <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/Remapping 1.png?raw=true" alt="Quantum Redshift Recompiled - Remapped Avatars"/>
</p>

## 🚀 Features
- **Xbox-to-Windows Recompilation:** Static recompilation of the original Xbox game executable.
- **Direct3D 12 Rendering:** Modern graphics runtime for Windows.
- **XAudio2 Audio:** Windows audio backend.
- **DirectSound and Direct3D 8 Compatibility:** Initial API mapping and compatibility hooks for the original XDK 4721 environment.
- **Dedicated Windows Launcher:** Manage game data locations, compilation, launching and configuration from one interface.
- **Graphics Configuration:** Resolution, fullscreen/windowed mode, VSync, HDR, FPS limit, internal rendering resolution, anisotropic filtering and renderer selection.
- **In-Game Settings Overlay:** Change supported graphics settings without leaving the game.
- **Performance Monitoring:** Optional in-game FPS and frame-time counter.
- **Keyboard Support:** Play using WASD or arrow keys, with configurable controller-based overlay shortcuts.
- **Custom Save Directory:** Choose where game saves are stored.
- **Multilingual Interface:** Launcher and game language selection (English, Italian, French, German and Spanish).
- **GitHub Update Checking:** Built-in launcher update checker.

## 🛠️ Current Development Status
Quantum Redshift Recompiled is an early-stage independent project under active development.
The original executable has been successfully processed through the recompilation toolchain, with 33 files recompiled. The Windows runtime can launch the game, pass the initial loading stages and reach an actual race.
Core compatibility work is ongoing. Not all original game functionality and features have been verified or fully implemented yet.
The HD texture remapping project is also in progress, with the aim of improving selected original textures while respecting the visual identity of the original game.

## 📋 Requirements
- A Windows PC.
- Independently obtained original game data required by the recompilation process.
- The necessary development tools and dependencies, where applicable.
The project does not provide the original game or instructions intended to circumvent technological protection measures. Users are responsible for ensuring that any acquisition, extraction, reproduction or use of original game data complies with the laws and restrictions applicable in their jurisdiction.

## 💻 Build without sdk/ and generated/
This repository does not include:
- `sdk/` — Third-party Xbox XBE Recomp SDK.
- `generated/` — Code generated through the recompilation process from the original executable.

To build:
1. Obtain the Xbox XBE Recomp SDK from its respective source and place it in `sdk/`, respecting its licensing terms.
2. Make the required original game data available locally, in accordance with applicable copyright laws and technological protection restrictions. Configure the local `assets/` directory or junction as required by the build environment.
3. Run `xbe_recomp` to generate the `generated/` directory, provided that you are legally entitled to perform the relevant operations.
4. Run `build.bat` (or use CMake).
No original game executable, disc image, disc dump or proprietary game assets are distributed through this repository.

<p align="center">
  <img src="https://github.com/DraftmanCorp/Quantum-Redshift/blob/main/Title_mini.png?raw=true" alt="Quantum Redshift Recompiled"/>
</p>

## ⚖️ Disclaimer
Quantum Redshift Recompiled is an unofficial, independent, non-commercial and hobbyist PC recompilation project.
It is not affiliated with, endorsed by, sponsored by or associated with Microsoft, Curly Monsters Ltd., Microsoft Game Studios or any other original developers, publishers or rights holders.
All original game code, assets, characters, audiovisual materials, trademarks, names and associated intellectual property remain the property of their respective owners.
This project focuses on independent technical work involving the recompilation of the original Xbox executable and the development of a compatible Windows runtime. It does not claim ownership of the original game or any of its proprietary content.
**No original game executables, disc images, disc dumps, extracted assets or other proprietary game content are distributed through this repository.**
The project does not provide the original commercial game or an alternative means of acquiring it.
Users are responsible for independently obtaining and managing any original game data required for their own use. The acquisition, extraction, reproduction and use of such data may be subject to copyright laws and technological protection restrictions, which vary by jurisdiction.
Ownership of an original physical copy does not, by itself, guarantee that every method of copying, extracting or modifying its contents is legally permitted.
This project does not encourage copyright infringement, unauthorized distribution of copyrighted material or the circumvention of technological protection measures.
Its purpose is to contribute to video game preservation and to explore the technical possibility of experiencing a classic Xbox title on modern Windows hardware, while respecting the original creators and their intellectual property.
**This project is a tribute, not a substitute.**

## 🙏 Credits & Acknowledgements
Special thanks to the original creators of *Quantum Redshift* (2002):
- **Curly Monsters Ltd.** — Original game development.
- **Microsoft Game Studios** — Original game publisher.
I would like to express my sincere appreciation to everyone involved in creating this remarkable racing game.
Quantum Redshift and all associated game assets, characters, trademarks and intellectual property remain the property of their respective rights holders.

## 🛠️ Technology & Third-Party Software
This project makes use of the following third-party technologies and open-source software:
- **Xbox XBE Recomp** — Xbox executable static recompilation technology.
- **SDL** — Cross-platform development library.
- **Dear ImGui** — Immediate-mode graphical user interface.
- **toml++** — TOML configuration file parser.
- **LLVM** — Compiler infrastructure.
- **DirectX Shader Compiler (DXC)** — Shader compilation infrastructure.
I am grateful to the developers and contributors of these projects for making their work and tools available to the community.
Please refer to the respective licenses and copyright notices for each third-party component.

## ⚖️ Copyright & Trademarks
All trademarks, copyrights and intellectual property related to Quantum Redshift remain the property of their respective owners.
Third-party software remains subject to its own licenses and copyright notices. See `THIRD_PARTY.txt` for additional licensing information.
