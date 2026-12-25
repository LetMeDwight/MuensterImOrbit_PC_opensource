# Münster im Orbit (PC - Open Source)

Open-source Unity PC project for **Münster im Orbit**, originally developed by **LetMeDwight**.

## About This Release
This project was originally developed for a German-speaking audience without the intention of ever being open-sourced. Polishing the entire codebase or translating everything for a public audience would take far more effort than is practical.

The main goal of this repository is simply to make the code and assets freely accessible **as-is**, so anyone interested can explore the project, build mods, reuse assets, or continue developing it further.

> **Note on Languages:** The in-game UI was updated to English to make the game more accessible internationally. Under the hood, however, the C# scripts still contain a mix of English and a lot of original German comments (as well as some German internal naming). Some parts were kept or translated into English, but there was simply too much German left to translate everything-hope you can forgive that!

## Requirements
- **Unity Version:** `6000.3.23f1`
- **Required Unity Hub Modules:**
  - Windows Build Support (Mono)
  - Linux Build Support (Mono)
  - Mac Build Support (Mono)

## Getting Started
1. Install Unity `6000.3.23f1` via **Unity Hub** including the three Mono Build Support modules listed above.
2. Clone or download this repository.
3. Open the project folder in **Unity Hub** using Unity `6000.3.23f1`.
4. Unity will automatically rebuild the `Library` folder on first launch.

## License & Third-Party Notices

Unless explicitly excluded below, this Unity project (C# scripts, scenes, prefabs, graphics, UI elements, and original audio) is licensed under the **MIT License** (see `LICENSE`).

### Excluded Files (All Rights Reserved)
The following audio files are **excluded from the MIT License** and remain the property of their respective rights holders. They are included solely for completeness of the original project and may not be reused, extracted, or redistributed under the MIT License. For third-party builds, releases, or commercial projects, these files must be removed or replaced prior to distribution:
- `Assets/Audios/Resources/voice_StabileSprechStunde.ogg`
- `Assets/Audios/Resources/TrollwutLachen.ogg`
- `Assets/Audios/Resources/TrollwutEndingMusic.ogg`

### Third-Party Libraries & Assets
- **Save Game Free** by Bayat Games - licensed under the **MIT License** (Copyright (c) 2025 Bayat Games, see [`Assets/BayatGames/LICENSE.txt`](Assets/BayatGames/LICENSE.txt) / [GitHub](https://github.com/BayatGames/SaveGameFree)).
- **Third-Party Fonts** (e.g., *JetBrains Mono*, *Fortress Tech*) - remain subject to their respective accompanying licenses (SIL OFL 1.1 / CC0 1.0) rather than the MIT License.

For full details (including attribution, disclaimer of liability, and data protection notes), please refer to the license text file inside the `Assets` folder.
