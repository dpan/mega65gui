# Proposed feature tree

Each of the 55 tasks has one owner. Shared is the window header. Other headings are sidebar / tab. Planned capabilities remain design proposals. System Update is a single page. Its heading describes the whole workflow.

## Shared / Target

- **Target selection** — Open and eject a mounted SD card here. While a remote helper is active, offer End SD session and reset MEGA65 under the selected connection. Block both actions during a transfer. Show the serial port, scoped IPv6 address or volume name. Offer Ethernet setup beside the editable address dropdown. Discovery lists only MEGA65 responses by interface. Disambiguate duplicates with short address suffixes. Show the full address for manual input and the selected target. Keep controls in place and explain unavailable actions on hover and keyboard focus.

## Shared / Activity

- **Activity** — One job history. Select an entry to inspect, export or clear its output and return to the owning task. Progress and recovery stay with that task.
- **System update reports** — Select a run in Activity to open its twelve-step report or folder. The current result links directly to the same report. Distinguish unchanged, cancelled, partial and completed outcomes.

## Shared / Filehost account

- **Manage Filehost sign-in** — Sign in, show password, redeem ownership, sign out. Proposed secure storage across platforms, forget saved credentials and session-only fallback.

## Device / Control

- **Machine details** — Show the hardware model, running core and ROM at equal prominence. Keep their positions when values cannot be read. Control is read-only. Manual compatibility choices belong in the library and System Update.
- **Switch mode without reset** — Enter C64 or MEGA65 mode without restarting.
- **Restart** — Restart directly in C64 or MEGA65 mode. The same two columns apply to switching without a restart. Confirm loss of unsaved work.
- **Boot from slot** — Choose a flash slot from 0 to 7, then restart without writing to flash. Slot 0 is the factory core.
- **Personal slot label** — Edit the label beside the selected slot. It is saved locally by slot number and does not change or identify the installed core.
- **Set video standard** — Use a single PAL/NTSC switch. Do not select either state until known. Confirm a restart over Ethernet.
- **Take screenshot** — Save to Pictures and open a large preview with Fit, Actual size, Open PNG and Close. Escape closes the preview without deleting the file.

## Device / Keyboard

- **Keyboard** — Use the on-screen keys or explicitly forward the computer keyboard. Keep modifiers, navigation, function and special keys. Escape releases capture. Provide separate ESC and RUN/STOP keys. Identify physical-only keys.

## Device / Monitor

- **Monitor commands** — Switch the USB/JTAG serial monitor on or off for Monitor and Keyboard. Send commands, recall history, inspect version, registers and BASIC memory. Save or clear monitor output.
- **Memory and breakpoints** — Enter a hexadecimal start and length, verify the inclusive range and byte count and save up to 1 MiB to a BIN file. Set a CPU breakpoint at a 16-bit address. Clear and resume removes it and restarts execution.

## Device / Tests

- **Run hardware self-test** — Reset the machine, exercise BASIC, keyboard, loading and modes, then write, read and delete a card test file. Require confirmation and a safe unused filename.
- **Run unit tests** — Choose a test PRG that reports results to m65. Run separately, then show pass, fail or timeout and a link to the log.

## Files / Browse

- **Browse locations** — Show This computer beside SD card in MEGA65 or the named local reader. Navigate through clickable parent folders in the path. Warn before opening remote SD access because the helper overwrites memory and the machine resets when the session ends. Release the session on exit or after 90 idle seconds. Explain expiry and allow reopening. Navigate, refresh, sort, multi-select and inspect details. Downloads shows related files by default. Show all files removes that filter.
- **Manage folders and files** — Create folders, rename and delete entries. Preserve read-only access for inspection.
- **SD card details** — Show free space as plain text when known. Open SD card details with the adjacent info icon to query capacity and inspect ROMs. Never run a costly remote free-space scan on every refresh.
- **Transfer files** — One selection toolbar names the copy destination. The copy dialog shows both paths and optional uppercase names. One queue handles files and folders both ways. Validate names, skip or replace one or all, stop, recover and verify. Drag and drop invokes this same queue.
- **Mount D81 from card** — Select an image already on the machine’s card for use by the machine.
- **Load program** — The selected PRG determines the action. Load only or run, with mode, video, reset and address options. Ethernet resets, uses the file address and can additionally mount a D81 in the card root.
- **Play SID** — Play a tune in C64 mode.
- **Try ROM until power off** — Start with a local ROM or compatible binary until power off.
- **Load temporary HICKUP** — Load a temporary hypervisor from HICKUP.M65.
- **Update SD card files from Filehost** — Planned. Check the current folder or a selected file. Show newer versions beside verified matches. Exclude system packages, unknown matches and locally changed copies from bulk writes. Confirm selected files and destination. Use the shared transfer workflow to back up, stage, verify contiguous allocation and safely replace. Skip unsafe updates and preserve the original.

## Files / Core library

- **Core library** — Manage local core files alongside Browse. Import local COR, BIT and archives or selected card files. Search, filter by compatibility, favourite, export, reveal, remove or edit artwork, tags and notes. Selecting a file never boots or flashes the device.
- **Import cores from the SD card** — Search the root and /CORE using the Files picker. Show header and duplicate status. Add selected cores to the library without conflating card files and installed slots.
- **Run temporary core** — Check board compatibility and load a local BIT or the bitstream from a COR over JTAG until power off. File selection hands off here without requiring permanent import.
- **Copy core to SD card** — Copy a compatible COR to the root of the active SD card. Offer its support files if present. Share approval, backup and verification with Browse and System Update. Report only the verified copy. The user chooses a slot and installs the core on the machine in MEGAFLASH.

## Files / BASIC editor

- **Edit BASIC files** — New, Open, Save and Save As. Show the filename and unsaved state after Save as. Expose the path and Undo and Redo shortcuts on hover and focus. Keep save errors with the document. First save asks for name and location. Guard unsaved changes on close or replacement.
- **Type into MEGA65** — Use the editor buffer at the READY prompt. This does not save a file or issue NEW or RUN.

## Files / D81 editor

- **D81 editor** — Create or open a local D81. Save the image and track unsaved edits by filename. Edit its disk name and two-character disk ID, which defaults to 65. Show free blocks. Add files, copy entries from another D81, extract, rename or delete selected entries.

## Files / Sync to SD card

- **Compare a folder or archive** — Choose a folder, ZIP or 7z on this computer through one picker. Detect its type. Compare with the destination folder on the active SD card over USB/JTAG, Ethernet or a local reader. Remote sync is proposed. Require listing and reads to compare, then write access and verified read-back to apply. Select additions and replacements, back up originals, apply and verify. Never delete files found only on the card. Invalidate the plan when either location changes.

## Files / Fragmentation

- **Check fragmentation** — Check one file or inspect allocation after copying. Enable a check when the reader exposes physical layout or the remote session can list clusters. Keep a disabled control in place and explain missing capabilities on focus and hover. Whole-card scanning and report export are planned. Choose the scope, then Check fragmentation. An unreadable layout is unknown. A check never changes files.
- **Defragment selected files** — Planned. Check eligibility, exclusive local access, recovery copy and capacity. Confirm selected repairs and recheck layout and content.

## Files / Backup & restore

- **File backup and restore** — Planned. Backup, Restore and History are tabs. Verify snapshots and manifests over USB/JTAG, Ethernet or a reader when supported. Show unreadable files. Restore only selected files after conflict review. History lists backup sets and reuses the same Restore tab. A full sector image requires separate verified raw access.

## Files / SD commands

- **Run SD card commands** — Use mega65_ftp for the SD card inside the MEGA65 via USB/JTAG or Ethernet. Select the local folder for get and put. Confirm the command, memory loss, reset and any idle monitor release before running. Keep separate command history, output, save and clear actions.

## Filehost / Browse

- **Browse Filehost** — Search, filter or sort public and accessible listings. Show new arrivals since the previous visit, related files, versions and website links. Download to the platform Downloads folder. Reveal the saved file in Files for copying.
- **Core filter** — Use the existing Filehost catalog filtered by board and core category. Hand verified downloads to the core library.

## Filehost / My uploads

- **Publish files and versions** — My uploads lists existing files and version history. Edit listing manages details, tags, visibility, compatibility and media on the listing. New upload creates a listing in a dialog. Upload version adds to the selected listing. Confirm publishing and any destructive replacement.
- **Use GitHub releases as upload sources** — Choose a release asset in New upload or Upload version. Prefill metadata and tag suggestions. Edit listing manages the repository, asset pattern and prerelease policy. Check one or all linked sources, optionally on startup. Manage a GitHub token separately from Filehost credentials. Confirm before publishing any selection.

## Tools / PRG autoload

- **Auto-load changed programs** — Monitor one build folder for new or changed PRGs. Reuse program load options. Display the active folder and latest result. Stop automatically sending programs on request.

## Tools / Virtual drive 8

- **Mount local D81** — Back up the image before mounting. Drive 8 reads and writes this computer’s file over USB until ejected. No card copy.

## Tools / ROM editor

- **ROM editor** — Open a local ROM. Edit startup speed, font and six colours with a preview. Load or save a preset and save the edited ROM as a separate file.

## Tools / ROM patches

- **ROM patches** — Use romdiff locally. Apply an RDF patch to the required original ROM and save a new ROM. Create an RDF patch by comparing an original and a modified ROM.

## Tools / Core files

- **Core files** — Inspect COR header and checksum, extract BIT, build COR with board and version metadata, export MCS for a slot.

## Tools / MEGA65 CLI tools

- **MEGA65 CLI tools** — Inspect each executable, location and purpose. Rescan, open a containing folder, use an existing installation or install a stable or development package. A missing executable affects only dependent actions.

## System Update

- **Check for updates** — Keep hardware, current core, ROM, channel and owner ROM choice on one page. Stable is the default. Development builds are a proposed per-check option. Ask before any reset.
- **Compare a release** — Verify package and board, request permission before resetting the machine and compare local or remote files. Show progress and cancellation.
- **Approve release changes** — Select the system files to write. A target change invalidates this approval.
- **Install approved files** — Back up and verify approved release files. Stop at a safe boundary. Delegate core staging to the core library.

## Help / Feature status

- **Feature status** — Search feature support, prerequisites, verification evidence and commands. Open the relevant page and contextual help.

## Help / About

- **App updates and credits** — Version, application update checks, project, support, credits, licences and external links.

## Help / Report a problem

- **Report a problem** — Inspect, copy and redact diagnostics. Edit and open a GitHub draft.

## Ownership rules

- A shortcut carries a selection to its owner. It never creates another editor, picker, queue or runner. A selected .bas opens in the BASIC editor. A .bit uses the temporary core runner. A discovered core uses the regular Filehost catalog and library.
- Files owns storage. Copying a PRG to the card and loading it into RAM are distinct actions. The PRG autoloader only decides when to invoke the same loader. A virtual drive exposes a live local file. Mounting a card image uses the remote copy.
- Device owns booting an installed slot and editing its personal label. Files owns the core library and copies core files to SD storage. No slot is selected or programmed during a file transfer. MEGAFLASH handles slot selection and installation on the machine. System Update owns official or development MEGA65 core, ROM and system file changes. Sync to SD card owns the one-way folder or archive comparison. They share file comparison, transfer, backup and verification, with one job record per operation.
- Files owns updates to ordinary files on the SD card. Filehost supplies downloads and manages publishing. GitHub is an optional release source for an upload. Application updates remain in Help.
- Shared controls handle targets, accounts and job history. Device owns the CPU monitor, memory reads, breakpoints and keyboard. Files owns SD commands. The BASIC editor edits a document. Only one USB session can own the port at a time.
- Use the active sidebar item as the section name. Use tabs only for independent tasks. System Update shows successive results on one page. Keep an accessible section name and place any page actions on the same row. Commands use the same button treatment. Direct inputs stay visible. A named action stays beside its object. Explain disabled actions beside the affected control. Use native pickers, accessible names, keyboard navigation and focus return. Never trap the pointer.
