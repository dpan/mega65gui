# Proposed screens

These mockups show sample data. Select an image to open its full-size PNG. The three Help screens are still awaiting review.

[Device](#device) · [Files](#files) · [Filehost](#filehost) · [Tools](#tools) · [System Update](#system-update) · [Help](#help)

## Device

### Control

Choose C64 or MEGA65 directly. The first row switches without restarting. The second row restarts in the chosen mode. Running core and ROM are read from the machine. Boot starts the core already installed in the selected slot. The personal label is editable in place. Enter or leaving the field saves it on this computer. Escape cancels. PAL is shown after a successful selection.

[![Device — Control](screenshots/Device-Control.png)](screenshots/Device-Control.png)

### Control · Unknown video standard

The app cannot infer the video standard from its connection probe. Neither side is selected until the user applies a standard. Clear the selection after a reset or target change until verified again.

[![Device — Control · Unknown video standard](screenshots/Device-Control-Unknown%20video%20standard.png)](screenshots/Device-Control-Unknown%20video%20standard.png)

### Control · Restart confirmation

The prompt repeats the selected mode. Cancel receives initial focus.

[![Device — Control · Restart confirmation](screenshots/Device-Control-Restart%20confirmation.png)](screenshots/Device-Control-Restart%20confirmation.png)

### Control · Boot confirmation

The selector offers slots 0–7, with slot 0 marked as factory. Boot runs what is already in the selected slot.

[![Device — Control · Boot confirmation](screenshots/Device-Control-Boot%20confirmation.png)](screenshots/Device-Control-Boot%20confirmation.png)

### Control · Screenshot

The full preview opens over the current screen. Fit preserves aspect ratio. Actual size allows scrolling. Close or Escape returns to Take screenshot. Closing never deletes the saved PNG. The BASIC example is illustrative.

[![Device — Control · Screenshot](screenshots/Device-Control-Screenshot.png)](screenshots/Device-Control-Screenshot.png)

### Control · Ethernet

Hardware fields are read-only. The PAL/NTSC switch is unselected until a setting is known. Ethernet supports mode resets and video commands through etherload. Its video changes reset the machine and need confirmation. The address identifies the selected endpoint. Selection alone does not verify connectivity.

[![Device — Control · Ethernet](screenshots/Device-Control-Ethernet.png)](screenshots/Device-Control-Ethernet.png)

### Control · Disabled action

Disabled controls explain their own requirement on hover or keyboard focus. Expose that reason to screen readers and dismiss it with Escape.

[![Device — Control · Disabled action](screenshots/Device-Control-Disabled%20action.png)](screenshots/Device-Control-Disabled%20action.png)

### Control · Ethernet video confirmation

Only confirm a restart when the underlying command actually resets the machine.

[![Device — Control · Ethernet video confirmation](screenshots/Device-Control-Ethernet%20video%20confirmation.png)](screenshots/Device-Control-Ethernet%20video%20confirmation.png)

### Control · Local reader

Eject is beside the selected volume. Disable it until active transfers finish. Machine controls remain visible. Hardware details are read-only. A local SD card can receive a core for manual installation. Boot requires a USB/JTAG connection.

[![Device — Control · Local reader](screenshots/Device-Control-Local%20reader.png)](screenshots/Device-Control-Local%20reader.png)

### Control · Disconnected

The same geometry remains when disconnected. The target picker is available from every screen.

[![Device — Control · Disconnected](screenshots/Device-Control-Disconnected.png)](screenshots/Device-Control-Disconnected.png)

### Control · Compact

Same actions and ordering in light mode at 900 pixels.

[![Device — Control · Compact](screenshots/Device-Control-Compact.png)](screenshots/Device-Control-Compact.png)

### Control · Target picker

The header shows the selected port, network address or mounted volume. Ethernet setup opens instructions here. Open the list to discover MEGA65s or enter an IP directly.

[![Device — Control · Target picker](screenshots/Device-Control-Target%20picker.png)](screenshots/Device-Control-Target%20picker.png)

### Control · Network discovery

Only MEGA65 responses are listed. Show the network interface as secondary text. If multiple devices share it, add the shortest distinguishing address suffix. Preserve the full scoped address for connection, manual editing and the selected target. The interface here is illustrative.

[![Device — Control · Network discovery](screenshots/Device-Control-Network%20discovery.png)](screenshots/Device-Control-Network%20discovery.png)

### Control · Searching Ethernet

Discovery runs only while requested and never resets or connects to a machine. Manual input remains available.

[![Device — Control · Searching Ethernet](screenshots/Device-Control-Searching%20Ethernet.png)](screenshots/Device-Control-Searching%20Ethernet.png)

### Control · No Ethernet results

Only a completed MEGA65 search with no responses shows this message. Missing tools and disabled IPv6 get separate errors. Refresh repeats discovery. Ethernet setup remains accessible.

[![Device — Control · No Ethernet results](screenshots/Device-Control-No%20Ethernet%20results.png)](screenshots/Device-Control-No%20Ethernet%20results.png)

### Control · Manual IP

The address field accepts a link-local IPv6 address with its interface suffix directly. The USB connection stays selected while editing.

[![Device — Control · Manual IP](screenshots/Device-Control-Manual%20IP.png)](screenshots/Device-Control-Manual%20IP.png)

### Control · Ethernet setup

The setup link beside Ethernet opens this dialog. Close or Escape returns to the address field with its contents intact. Confirm before any later operation that resets the machine.

[![Device — Control · Ethernet setup](screenshots/Device-Control-Ethernet%20setup.png)](screenshots/Device-Control-Ethernet%20setup.png)

### Keyboard

Use on-screen keys directly or choose Use computer keyboard to forward typing. A modifier applies to the next key. The four cursor keys move the cursor. The other arrows type characters. Physical Esc releases capture. The on-screen ESC and RUN/STOP keys send distinct keys to the MEGA65. Release on loss of focus or tab change.

[![Device — Keyboard](screenshots/Device-Keyboard.png)](screenshots/Device-Keyboard.png)

### Monitor

Keyboard and Monitor share a serial session. Version, Registers and BASIC memory run h, r and m2001. Enter sends a command. Recall commands with ↑ and ↓ or the history list. Set a breakpoint at $0000–$FFFF, inspect registers above and clear it to resume. Save a memory range to a local BIN file. Save output exports the transcript. Sample data.

[![Device — Monitor](screenshots/Device-Monitor.png)](screenshots/Device-Monitor.png)

### Tests

Both runners exist in the original app. Choose PRG only selects the test program. Run unit tests invokes m65 in test mode and writes a timestamped log. A normal PRG cannot report test outcomes unless it implements that protocol.

[![Device — Tests](screenshots/Device-Tests.png)](screenshots/Device-Tests.png)

### Tests · Self test confirmation

The proposed self-test must check for a filename collision and never overwrite an existing file. The upstream implementation currently uses M65GTEST.TXT.

[![Device — Tests · Self test confirmation](screenshots/Device-Tests-Self%20test%20confirmation.png)](screenshots/Device-Tests-Self%20test%20confirmation.png)

### Tests · Unit test confirmation

A timeout is distinct from a failed assertion. Keep both standard output and the original report accessible.

[![Device — Tests · Unit test confirmation](screenshots/Device-Tests-Unit%20test%20confirmation.png)](screenshots/Device-Tests-Unit%20test%20confirmation.png)

## Files

### Browse

Check folder for updates checks the current SD folder. Selecting one SD file changes the scope to Check file for updates. New versions appear beside matched files. Select a file to update it individually or clear the selection to update the folder. The same toolbar provides copy, run and file actions for the selection. Free space is read-only.

[![Files — Browse](screenshots/Files-Browse.png)](screenshots/Files-Browse.png)

### Browse · Update files

Proposed update workflow. Download and validate each selected asset. Verify the backup, stage a separate contiguous copy, verify its bytes and allocation, then replace safely and recheck. If layout, free space or safe replacement cannot be established, leave the original in place.

[![Files — Browse · Update files](screenshots/Files-Browse-Update%20files.png)](screenshots/Files-Browse-Update%20files.png)

### Core library

The library works offline. Import accepts local COR, BIT and archives or cores found on the active card. Details includes headers, favourites, compatibility, notes, tags, artwork, location and removal. Running a compatible core temporarily uses JTAG. Copy to SD card uses the same verified transfer as Browse.

[![Files — Core library](screenshots/Files-Core%20library.png)](screenshots/Files-Core%20library.png)

### Core library · Copy to SD card

The selected COR is copied to the root of the active card. Offer support files when available, back up replacements and verify the copy. A verified file copy leaves flash unchanged. MEGAFLASH instructions remain available after copying.

[![Files — Core library · Copy to SD card](screenshots/Files-Core%20library-Copy%20to%20SD%20card.png)](screenshots/Files-Core%20library-Copy%20to%20SD%20card.png)

### BASIC editor

First Save asks for a filename and location. Saved documents expose their full path on focus or hover. Undo and Redo have accessible names and shortcut tooltips. New, Open and Close guard unsaved changes. Typing at READY sends the buffer without saving or running it.

[![Files — BASIC editor](screenshots/Files-BASIC%20editor.png)](screenshots/Files-BASIC%20editor.png)

### D81 editor

The toolbar shows the local filename and unsaved changes. Disk name and Disk ID are stored inside the image. New disks start with ID 65. Add local files or copy entries from another image. The bottom toolbar acts on the selection. Save asks for a filename on first use.

[![Files — D81 editor](screenshots/Files-D81%20editor.png)](screenshots/Files-D81%20editor.png)

### Sync to SD card

One picker accepts a folder, ZIP or 7z archive. Compare against the selected SD card over USB/JTAG, Ethernet or a local reader. Changing paths or connections clears the comparison. Approve only the files to add or replace. Files unique to the card stay untouched. Remote folder sync is proposed for this page.

[![Files — Sync to SD card](screenshots/Files-Sync%20to%20SD%20card.png)](screenshots/Files-Sync%20to%20SD%20card.png)

### Fragmentation

Check one file or the entire SD card where allocation data is available. USB/JTAG and Ethernet can request cluster information. Whole-card checks and repairs are planned. Here Ethernet allows inspection but cannot guarantee exclusive access for repair. Hover or keyboard focus explains the disabled action. Unknown files cannot be repaired.

[![Files — Fragmentation](screenshots/Files-Fragmentation.png)](screenshots/Files-Fragmentation.png)

### Backup & restore · Backup

Planned file backup over USB/JTAG, Ethernet or a local reader. Ask before opening remote file access if a reset is needed. The example uses an open session. Only count files that could be read and verified. Keep incomplete backups separate from verified ones.

[![Files — Backup & restore · Backup](screenshots/Files-Backup%20%26%20restore-Backup.png)](screenshots/Files-Backup%20%26%20restore-Backup.png)

### Backup & restore · Restore

Planned selective restore. Verify the source, preview conflicts and ask before writing. Retain the original of each replacement. Keep other files on the SD card and verify the restored data.

[![Files — Backup & restore · Restore](screenshots/Files-Backup%20%26%20restore-Restore.png)](screenshots/Files-Backup%20%26%20restore-Restore.png)

### Backup & restore · History

Planned backup history. Select a saved set to inspect its location and verification report. Select files to restore opens Restore with this set selected. It never writes immediately.

[![Files — Backup & restore · History](screenshots/Files-Backup%20%26%20restore-History.png)](screenshots/Files-Backup%20%26%20restore-History.png)

### SD commands

Run one mega65_ftp command on the SD card inside the MEGA65 over USB/JTAG or Ethernet. The proposed folder picker sets where get saves and put reads files. Run confirms the command and reset before releasing a busy monitor. Each console has separate output and command history. Sample listing.

[![Files — SD commands](screenshots/Files-SD%20commands.png)](screenshots/Files-SD%20commands.png)

## Filehost

### Browse

Search, select a listing and choose its version. Download saves to the system Downloads folder. When ready, Show in Files selects the exact download for copying. Related files opens linked listings here. Sort by recently updated or new since the last visit.

[![Filehost — Browse](screenshots/Filehost-Browse.png)](screenshots/Filehost-Browse.png)

### Browse · Sign in

Filehost sign-in is independent of the MEGA65 connection. Storage is opt-in. If the system store is unavailable, disable Remember me and keep session-only sign-in available.

[![Filehost — Browse · Sign in](screenshots/Filehost-Browse-Sign%20in.png)](screenshots/Filehost-Browse-Sign%20in.png)

### My uploads

Choose a listing to edit its details, media or GitHub source. Upload version uses the same listing. New upload starts a separate listing. Refresh checks linked releases for all uploads. A release indicator offers the newer asset without publishing it.

[![Filehost — My uploads](screenshots/Filehost-My%20uploads.png)](screenshots/Filehost-My%20uploads.png)

### My uploads · New upload

Select a local file or a GitHub release. Only the chosen source asks for input. Compatibility includes platforms, PAL/NTSC and core and ROM requirements. Access sets visibility and publishing options. Confirm the file and audience before publishing.

[![Filehost — My uploads · New upload](screenshots/Filehost-My%20uploads-New%20upload.png)](screenshots/Filehost-My%20uploads-New%20upload.png)

### My uploads · Edit listing

Media means images, audio and videos shown to visitors. No duplicate preview of the form. Stage edits locally and confirm Filehost changes before sending them. Details also includes tags, short link and listing metadata.

[![Filehost — My uploads · Edit listing](screenshots/Filehost-My%20uploads-Edit%20listing.png)](screenshots/Filehost-My%20uploads-Edit%20listing.png)

### My uploads · Upload version

A GitHub release supplies the file and suggested metadata. Choose an asset or use a local file. Edit listing → GitHub manages the link, token and release checks. Keep the prior version by default. Confirm replacement separately.

[![Filehost — My uploads · Upload version](screenshots/Filehost-My%20uploads-Upload%20version.png)](screenshots/Filehost-My%20uploads-Upload%20version.png)

### My uploads · Account

Forgetting a saved credential stops automatic sign-in and leaves the current session active. Sign out ends that session.

[![Filehost — My uploads · Account](screenshots/Filehost-My%20uploads-Account.png)](screenshots/Filehost-My%20uploads-Account.png)

## Tools

### PRG autoload

This tool reacts to file changes. It uses the same PRG loader and options as Files, but it does not synchronize directories or create a card copy.

[![Tools — PRG autoload](screenshots/Tools-PRG%20autoload.png)](screenshots/Tools-PRG%20autoload.png)

### PRG autoload · Running

Stop autoload prevents future launches. A changed target or lost connection pauses automatic transfers and requires explicit resumption.

[![Tools — PRG autoload · Running](screenshots/Tools-PRG%20autoload-Running.png)](screenshots/Tools-PRG%20autoload-Running.png)

### Virtual drive 8

Mount connects a local D81 to the MEGA65 as a live USB drive. Unlike an SD card mount, writes affect the local file.

[![Tools — Virtual drive 8](screenshots/Tools-Virtual%20drive%208.png)](screenshots/Tools-Virtual%20drive%208.png)

### Virtual drive 8 · Mounted

Show the actual backup location and keep Eject available while the USB port is in use. The path in this example is illustrative.

[![Tools — Virtual drive 8 · Mounted](screenshots/Tools-Virtual%20drive%208-Mounted.png)](screenshots/Tools-Virtual%20drive%208-Mounted.png)

### ROM editor

Edit the startup settings of a local ROM, version 920252 or later. Each colour has a name and a swatch. The preview illustrates the six colours. A preset stores settings. Save ROM as writes an edited copy.

[![Tools — ROM editor](screenshots/Tools-ROM%20editor.png)](screenshots/Tools-ROM%20editor.png)

### ROM patches

Apply patch reads the required original ROM name and proposed output name from the RDF file. Select the matching original before applying. Create patch compares two local ROMs. Both actions open a save dialog and keep the inputs intact. Only these patch operations require romdiff.

[![Tools — ROM patches](screenshots/Tools-ROM%20patches.png)](screenshots/Tools-ROM%20patches.png)

### Core files

Inspect headers and checksums, extract a bitstream, build a COR or export an MCS for Vivado. All operations create local files. Selecting a slot for export does not program the board.

[![Tools — Core files](screenshots/Tools-Core%20files.png)](screenshots/Tools-Core%20files.png)

### MEGA65 CLI tools

All seven known commands have a purpose and a path. Missing etherload affects Ethernet discovery, control and loading. It does not imply a failed USB connection or rule out mega65_ftp access by address.

[![Tools — MEGA65 CLI tools](screenshots/Tools-MEGA65%20CLI%20tools.png)](screenshots/Tools-MEGA65%20CLI%20tools.png)

### MEGA65 CLI tools · Not installed

Choose an existing folder or install a stable or development package. A rescan only checks availability. Offline editing, Filehost browsing and local files remain usable.

[![Tools — MEGA65 CLI tools · Not installed](screenshots/Tools-MEGA65%20CLI%20tools-Not%20installed.png)](screenshots/Tools-MEGA65%20CLI%20tools-Not%20installed.png)

## System Update

### Ready

One page with stable releases selected by default. The release channel also offers development builds for this check only. Use the connected model when known. A reader or an unidentified machine can use a manual model. Confirm before starting the remote helper. Checking never authorizes a write.

[![System Update — Ready](screenshots/System%20Update-Ready.png)](screenshots/System%20Update-Ready.png)

### Checking

The same area shows detection, release lookup, download and comparison. Lock the target while working. Report the file, elapsed time and last progress. If a connection stalls, offer safe cancellation and reconnection. Activity retains all twelve steps.

[![System Update — Checking](screenshots/System%20Update-Checking.png)](screenshots/System%20Update-Checking.png)

### Updates available

Select individual files or all changes. The install action confirms the destination, replacements, backup and reset before writing. Changing the target, channel or selection invalidates prior approval. The checkbox in the File heading toggles all eligible rows. An incompatible package cannot be applied.

[![System Update — Updates available](screenshots/System%20Update-Updates%20available.png)](screenshots/System%20Update-Updates%20available.png)

### Installing

Back up, write and verify only approved files. Stop at a safe file boundary. Leave the verified files in place and list remaining or failed changes. If a new FPGA core is staged, show the MEGAFLASH steps here until the user can verify the running version.

[![System Update — Installing](screenshots/System%20Update-Installing.png)](screenshots/System%20Update-Installing.png)

### Complete

The current report opens directly. A staged core still awaiting installation, partial result or failed verification gets its own next action and never appears as a completed update. Open earlier reports from Activity.

[![System Update — Complete](screenshots/System%20Update-Complete.png)](screenshots/System%20Update-Complete.png)

### Up to date

A completed comparison with no changes is an explicit result. Nothing was written to the card or flashed. View report opens the saved twelve-step record. Check again starts a fresh comparison.

[![System Update — Up to date](screenshots/System%20Update-Up%20to%20date.png)](screenshots/System%20Update-Up%20to%20date.png)

### Activity

The shared Activity history can be filtered by task. Select a run to open the saved report or its folder. View report on the result page goes directly to that run.

[![System Update — Activity](screenshots/System%20Update-Activity.png)](screenshots/System%20Update-Activity.png)

## Help

### Feature status

Separate availability for this target from implementation and hardware verification. Keep every catalog entry, evidence, tool command and confidence status searchable.

[![Help — Feature status](screenshots/Help%20%26%20about-Feature%20status.png)](screenshots/Help%20%26%20about-Feature%20status.png)

### About & updates

Keep application update settings separate from hardware updates. Retain creator credit, support, project links, acknowledgements and licence.

[![Help — About & updates](screenshots/Help%20%26%20about-About%20%26%20updates.png)](screenshots/Help%20%26%20about-About%20%26%20updates.png)

### Report a problem

Keep one problem report editor in Help. Capture the originating page. Keep review, editing and copying local until the user chooses the external draft.

[![Help — Report a problem](screenshots/Help%20%26%20about-Report%20a%20problem.png)](screenshots/Help%20%26%20about-Report%20a%20problem.png)
