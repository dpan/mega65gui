# Releasing MEGA65 GUI

## Local builds

Use Bash and the .NET 10 SDK. Run `./scripts/release.sh` to run the core tests and build Avalonia for Linux, Windows and macOS on x64 and ARM64. The legacy WPF app and its Windows-only tests are outside the release workflow.

```bash
./scripts/release.sh
./scripts/release.sh linux-x64 osx-arm64
./scripts/release.sh --help
```

Local builds leave Git and the version alone. Executables go in `publish/<runtime>/` and `publish/SHA256SUMS` covers the binaries present there.

## Prepare a version

From a clean `main` branch, run `./scripts/release.sh 1.4` with the intended major.minor version. This also requires Python 3. It builds all six targets, packages each executable with the licence and README, writes ZIP checksums, and commits the version change in `src/Gui.props`. The ZIPs and draft release notes stay in `publish/`.

## Check each platform

Start with the MEGA65 disconnected. Run `Mega65Gui.exe` on Windows or `Mega65Gui` on Linux and macOS.

- [ ] **No MEGA65, card in a PC card reader.** Update My MEGA65 opens on "In a PC card reader". With Model on Auto, Run says to choose the model and never asks for a serial port. With a model chosen, the update starts.
- [ ] **A serial port that is not a MEGA65** (Bluetooth, or a USB serial adapter). The port lists label it, e.g. "COM3 – Bluetooth (not a MEGA65)", and do not pick it by themselves.
- [ ] **SD Card Browser with nothing connected** shows "No MEGA65 connected" with Device page and SD Card Sync buttons.
- [ ] **Report a problem** (sidebar) shows the details and opens a filled-in GitHub issue. Close it without posting.
- [ ] **About → Check now** reports the newest version, or that this one is the newest.

Then with the MEGA65 on and its USB cable in:

- [ ] The port lists select the MEGA65 USB/JTAG serial interface. Connect reads the model, core and ROM.
- [ ] Whatever the release changed, tried on the hardware.

## Publish

Edit `publish/release-notes-1.4.md` and replace the placeholder with the changes and any hardware testing limitations. With the GitHub CLI authenticated, run `./scripts/release.sh 1.4 --publish` to rebuild, push main and create the latest GitHub release with the six ZIPs and their checksums. The app checks GitHub for newer release tags.
