# Interface audit

## Where the design gets in the way

The audit combines the clean-profile captures with the visible controls and underlying command bindings.

### 1. Device

The right half is an idle FTP console while common actions, tests and the BASIC editor run below the fold. Similar mode buttons have different reset effects.

Put actions with different consequences in separate groups. Name the reset, keep the screenshot preview and Open PNG and Close actions together, and retain the output log. Give every drop zone a file picker.

[View proposal](screenshots/Device-Control.png)

### 2. SD Card Browser

Two small arrow buttons sit between file lists. An empty right pane can mean no connection, an unopened card or an empty folder.

Keep the destination path and active selection visible. Distinguish not connected, opening, empty, busy, access denied and disconnected. Show the next action in words. Label both file lists for screen readers.

[View proposal](screenshots/Files-Browse.png)

### 3. SD Card Sync

A card reader is treated as a second workflow. Compare, layout check and approval compete for attention. The card field alone does not establish a safe destination.

Move sync and layout to Files. Bound the picker to the active card. Present selection, changes and exceptions together. Offer a read-only scan without a package. Announce unknown layouts independently of copy success.

[View proposal](screenshots/Files-Sync%20to%20SD%20card.png)

### 4. MEGA65 File Host

A result, a version and a downloaded file are three selections with no obvious handoff to transfer. A connection error can look like an empty catalog.

Expose versions, ownership, chosen filename and destination. Keep retry and last refresh visible. After download, select the exact file in Files, disclose any temporary filter override, then ask for the destination.

[View proposal](screenshots/Filehost-Browse.png)

### 5. MEGA65 File Host Upload

The signed-out screen offers a long set of unavailable tasks. The file, its releases and GitHub publishing are split across separate starts.

Offer sign-in in context. Keep drafts when moving between versions, details and media. Label required fields and errors. Keep startup checks separate from publishing. Review the destination, account, visibility and payload before every upload.

[View proposal](screenshots/Filehost-My%20uploads.png)

### 6. Core Manager

A duplicate connection block takes up space. A local file, a copied card file and an installed flash slot look related but are different states.

Device → Control boots the installed slot. Files → Core library checks compatibility and copies the selected COR to the SD card. Install it separately in MEGAFLASH on the machine.

[View proposal](screenshots/Files-Core%20library.png)

### 7. Update My MEGA65

A single update button obscures when writes begin. Twelve pending rows compete with the choice of model, location and ROM.

Keep the machine and options in place. Show one current result. Keep the twelve-step detail and past reports in Activity. Warn before loading the helper, approve individual writes separately and finish with an explicit no-change, partial, cancelled or completed report.

[View proposal](screenshots/System%20Update-Ready.png)

### 8. Terminal and remote keyboard

An unconnected transcript is blank. Developer actions sit in an expander. Captured Tab and Escape can block keyboard navigation.

Keep registers, memory dumps and breakpoints together in [Device → Monitor](screenshots/Device-Monitor.png). Share the serial session with [Device → Keyboard](screenshots/Device-Keyboard.png). Escape releases capture. Confirm the reset before running [Files → SD commands](screenshots/Files-SD%20commands.png).

### 9. Disk & ROM Tools

Core conversions are separated from Cores. Several editors reuse generic Open, Choose and Save actions.

Open local disk images in [Files → D81 editor](screenshots/Files-D81%20editor.png). Use [Tools → ROM editor](screenshots/Tools-ROM%20editor.png) for startup settings and [ROM patches](screenshots/Tools-ROM%20patches.png) for RDF files. Conversions stay in [Core files](screenshots/Tools-Core%20files.png).

### 10. Device Tools

The separate installer can read as a prerequisite for the entire app. File paths alone do not explain why a connection fails.

Give each executable a purpose, path, source and status. Expose folder selection, rescan, and both channels. A missing optional tool disables only operations that require it.

[View proposal](screenshots/Tools-MEGA65%20CLI%20tools.png)

### 11. Features

A dense list mixes implementation progress, hardware validation, requirements and commands. Tested does not mean available on this target.

Make every entry searchable. Keep availability, required tools and test evidence in separate columns, with a direct route to the feature. Retain the command and verification details.

[View proposal](screenshots/Help%20%26%20about-Feature%20status.png)

### 12. About

Credits, issue filing and app update checks share a page. An app update and a MEGA65 update are easy to confuse.

Keep application version checks here. Preserve all credits, licence, support links and update preferences. A single problem-report editor retains the original page and lets the user redact before opening an issue.

[View proposal](screenshots/Help%20%26%20about-About%20%26%20updates.png)

## What the application actually does

Source links point to the fork at `b714bcf`. This review used static screens and source inspection. It did not issue commands to hardware.

### What GitHub supplies

An upload can be linked to a repository. The app checks one or all linked releases and asks for permission before publishing to Filehost. The design keeps this in My uploads. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/MyUploadsViewModel.cs#L636-L720)

### What media means

Pictures, video and audio are shown to visitors of a Filehost listing. The design calls this Media and keeps it with Edit listing. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/MyUploadsViewModel.cs#L300-L327)

### Current manual sync uses a local path

A folder, ZIP or 7z archive supplies files. Compare leaves extra files on the SD card. Apply handles only approved additions and replacements. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/SdSyncViewModel.cs#L29-L114)

### Remote folder sync is a proposed extension

The core installer already compares folder trees, backs up originals and verifies uploads with CardTreeSync. The manual Sync page needs to reuse that capability for the selected destination folder. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Cores/CoreStaging.cs#L134-L150)

### SD session lifetime

Opening a remote SD session can overwrite memory. Ending the session resets the MEGA65. The browser releases it when leaving or after 90 idle seconds. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/CardBrowserViewModel.cs#L65-L90)

### Remote file layout

The existing browser can request the cluster list for one file. Whole-card checks require complete enumeration and usable layout data. A successful connection alone cannot establish this. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/CardBrowserViewModel.cs#L476-L486)

### Serial monitor

A single open serial monitor handles machine commands, keyboard input, memory reads and breakpoints. The current view releases the port when hidden. The proposed Keyboard and Monitor tabs share the same session and keep the output after closing. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/TerminalViewModel.cs#L19-L172)

### Keyboard capture

The current app sends physical Escape as RUN/STOP. In the proposal Escape releases capture and both RUN/STOP and ESC have separate on-screen keys. The full on-screen layout is proposed. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/Views/TerminalView.Shared.cs#L14-L74)

### Transfer folder

The file transfer API accepts a working folder for get and put. The current single-command path leaves it implicit. Choosing the folder on the SD commands tab is proposed. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L236-L248)

### SD card commands

The original device page passes one command to mega65_ftp. The proposed SD commands tab keeps this beside the other file operations. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/DeviceViewModel.cs#L488-L495)

### Filtered Downloads

The Downloads view shows related file types by default. Show all files removes the extension filter. The remote browser closes after idle time. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/CardBrowserViewModel.cs#L29-L106)

### The unit-test runner is real

Upstream chooses a .prg, releases the serial port, runs the test with a 60-second limit and records a log. The program must send test tokens to \$D643. A normal game PRG does not automatically produce test results. [Runner](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/DeviceViewModel.cs#L341-L357). [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L196-L205)

### The hardware self-test writes to the card

It resets the machine, overwrites memory and performs a file round trip. The code uses M65GTEST.TXT and deletes it without a prior collision check. The design calls for an unused name and cleanup only of a file created by this run. This protection has not been implemented. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/HardwareSelfTest.cs#L139-L155)

### Virtual drive 8 is a live file

The app saves a backup. The MEGA65 reads and writes the local image over USB until ejected. PRG autoload instead sends changed programs through the program loader. Do not disconnect while a disk write is active. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L68-L77)

### USB and Ethernet have different capabilities

m65 handles USB/JTAG. etherload provides Ethernet discovery and machine operations. mega65_ftp has its own USB and Ethernet arguments. A missing etherload cannot establish whether the machine is reachable by USB. The proposed picker keeps availability separate from connection status. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L134-L150)

### Program options depend on transport

The USB path has independent reset and file-address flags. Ethernet selects a startup mode and can mount a card-root D81 alongside the program. Both paths can load without running. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L47-L65)

### Where a core copy goes

The staging operation uploads a COR to the SD card and verifies its contents. It does not write a numbered FPGA flash slot. Only MEGAFLASH on the machine selects the installation slot. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Cores/CoreStaging.cs#L41-L68)

### Disk images and ROMs

The D81 editor writes a disk name and two-character ID inside a local image. New images start with ID 65. Editing a ROM changes startup settings in a file. Applying or creating an RDF patch uses romdiff. None of these tasks needs a device connection. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.App/ViewModels/ToolsPageViewModel.cs#L27-L360)

### Slots and video

Booting a slot restarts the FPGA without writing a core. Personal labels are stored in the local library by slot number. They do not update the MEGA65. Captures save PNGs in Pictures. USB Reset and Reset to MEGA65 share a command. Ethernet uses -5 for MEGA65 mode. Changing PAL or NTSC over Ethernet also resets the machine. [Source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L26-L45)

### Ethernet setup

Enable listening with Shift + £ on a compatible core. The light blinks yellow and green. Earlier boards may require DIP switch 2. [MEGA65 User’s Guide](https://files.mega65.org/files/m/mega65-userguide_IiMViY.pdf#page=96)

The app runs `etherload -D` and accepts only results prefixed with “MEGA65 found at”. IPv6 addresses include the interface suffix. The dropdown is the proposed trigger. Discovery does not start a transfer. Connect selects an address and does not prove that the machine is still responding. [Discovery source](https://github.com/dpan/mega65gui/blob/b714bcf66c55d3b55a6b969fe26469b7fef4e9ee/src/Mega65Gui.Core/Device/Mega65Commands.cs#L223-L235)

### Interaction checks still required

Verify keyboard navigation, focus return, real native file dialogs, screen readers, text scaling and connection loss on Linux, Windows and macOS.

## Features beyond the command map

The [command map](command-map.tsv) tracks 173 unique view and command pairs. Test each binding and these additional interactions before removing existing routes.

### Outside direct commands

File and folder drops, double-click navigation, keyboard shortcuts, filtering, sorting, multiselect, clipboard, favourites, channel and model choices, recent paths, auto-reconnect and autoload watch. Every gesture needs a named alternative. Keep page help in the same keyboard-accessible help system.

### Filehost forms

Retain username, ownership redemption guidance, Windows remember-password consent, platform-specific credential storage, sign-out, listing media, versions, replace-latest, descriptions, tags, short link, PAL/NTSC, platform flags, access, ROM and core requirements, Intro Disk permission, high scores, artwork, video links, repository, asset pattern and pre-release choices.

### Dialogs and status

Provide named confirmations for resets, deletes and writes. Preserve single and batch replacement choices, rename input, item picker with multi-select, selection totals, sign-in, storage errors, GitHub token creation, checking and removal, issue draft editing, status history, cancel and retry. Never rely on a toast as the only evidence.

### Core and device details

Retain firmware and compatibility evidence, manual board comparison, distinct core and supporting-file stages, MEGAFLASH steps, slot notes, artwork, metadata, screenshot preview and original file, card free space, ROM list, uppercase conversion, folder transfers and device test output.

### Monitor and utilities

Keep history, full modifier and special-key combinations, arrow keys, Home, F1–F14, help and hardware-only exceptions. Preserve hex address and length limits, progress, clear and continue, D81 name and ID, presets, ROM patches, core metadata and conversion to .bit, .cor and .mcs.

### Shared features

Keep the entire searchable Feature status catalog with stages, prerequisites, evidence and command details. Preserve credits, all original external links, application-update checks and original problem-report context. Test direct navigation and draft retention from every source page.

### Assets

MEGA65 GUI logo and current application by Chris Freeman and contributors. Fork review based on dpan/mega65gui. Concept icons from Lucide.

### Icon licensing

```text
ISC License

Copyright (c) 2026 Lucide Icons and Contributors

Permission to use, copy, modify, and/or distribute this software for any
purpose with or without fee is hereby granted, provided that the above
copyright notice and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES
WITH REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF
MERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR
ANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES
WHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN
ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF
OR IN CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.

---

The following Lucide icons are derived from the Feather project:

airplay, alert-circle, alert-octagon, alert-triangle, aperture, arrow-down-circle, arrow-down-left, arrow-down-right, arrow-down, arrow-left-circle, arrow-left, arrow-right-circle, arrow-right, arrow-up-circle, arrow-up-left, arrow-up-right, arrow-up, at-sign, calendar, cast, check, chevron-down, chevron-left, chevron-right, chevron-up, chevrons-down, chevrons-left, chevrons-right, chevrons-up, circle, clipboard, clock, code, columns, command, compass, corner-down-left, corner-down-right, corner-left-down, corner-left-up, corner-right-down, corner-right-up, corner-up-left, corner-up-right, crosshair, database, divide-circle, divide-square, dollar-sign, download, external-link, feather, frown, hash, headphones, help-circle, info, italic, key, layout, life-buoy, link-2, link, loader, lock, log-in, log-out, maximize, meh, minimize, minimize-2, minus-circle, minus-square, minus, monitor, moon, more-horizontal, more-vertical, move, music, navigation-2, navigation, octagon, pause-circle, percent, plus-circle, plus-square, plus, power, radio, rss, search, server, share, shopping-bag, sidebar, smartphone, smile, square, table-2, tablet, target, terminal, trash-2, trash, triangle, tv, type, upload, x-circle, x-octagon, x-square, x, zoom-in, zoom-out

The MIT License (MIT) (for the icons listed above)

Copyright (c) 2013-present Cole Bemis

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
