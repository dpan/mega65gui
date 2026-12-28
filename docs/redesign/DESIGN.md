# Interface design principles

A person should be able to tell what they are working on, what they can do, and what will happen next by looking at the interface.

## 1. Give each concept one home
Combine the current value, its status and the way to change it in one control when they concern the same choice. Keep distinct facts separate. Repeat information only where it prevents a mistake.

**Test** — If two elements answer the same question, what would someone lose by combining them?

## 2. Group by what the action affects
Put an action on its item, a setting in its group, and a result where the user initiated the work. Reserve global controls for genuinely global actions.

**Test** — If you removed an item or section, would every action specific to it disappear too?

## 3. Let people act directly
Show the field, choice or toggle where it is needed. Offer suggestions in the same field that accepts typed input. When discovery only supplies choices for a field, populate its list on demand. Keep progress, results, errors and retry inside that list. Selecting a value must not commit a separate action. Keep extra steps for meaningful decisions, unavoidable system interactions or protection from loss.

**Test** — Does this click accomplish anything beyond revealing the control the person already needs?

## 4. Make the outcome predictable
Use the most specific verb and object the surrounding context requires. Distinguish finding, selecting, connecting, previewing and applying. A label should make both scope and side effects clear.

**Test** — Before clicking, can someone tell what will change, what will stay untouched and where the result will appear?

## 5. Organize around the task
Put the task beside the item it changes. Treat a provider as a source within that workflow. Give each task one consistent workflow. Carry the selected item, filters, destination and progress across steps. Let shortcuts enter the same workflow with context intact.

**Test** — Does the user have to find, enter or decide something the interface already knows?

## 6. Keep capabilities discoverable
Make common actions visible. Give less frequent actions clear names in a predictable place. If something is unavailable, explain why and offer a remedy nearby. Keep unrelated work usable.

**Test** — Can a first-time user find the action and understand what is blocking it without hovering, right-clicking or reading a manual?

## 7. Make state and recovery visible
Distinguish empty, loading, unavailable, failed and complete. Show progress, what changed, what remains and how to resume. Preserve work after failures. Confirm consequential changes with the affected object and a specific action.

**Test** — After an interruption, can the user continue without guessing what succeeded or repeating completed work?

## 8. Preserve meaning across platforms and abilities
Keep the same concepts, language and consequences across screens. Respect native conventions. Match visual grouping with keyboard order and accessible names. Support enlarged text, clear focus, escape and focus return. Never rely on colour, icons or a pointer alone.

**Test** — Can someone finish the same task with keyboard only, a screen reader or enlarged text, without losing information or control?

## 9. Use controls consistently
Use tabs for related views, switches for persistent choices and one button style for commands. Keep folder navigation with the path. Put actions for the current selection together in one toolbar. Use icons alone only for familiar commands and supply accessible names and tooltips on hover and focus. Put document identity and save state beside the save controls.

**Test** — Does changing a selection leave the layout predictable and make its available actions obvious?

## 10. Show each workflow once
Keep one review image per distinct task or decision. Document file-type rules and connection limits alongside the design. Show another image only when it demonstrates a meaningful difference in interaction or risk.

**Test** — Would removing this screenshot lose a decision the reviewer needs to evaluate?

## 11. Spend space on the work
Let the selected sidebar item name the page. Keep the accessible heading and use the first visible row for tabs and relevant actions. Give reclaimed space to files, results and editing. Show readings as text. Use a separate control for any related action.

**Test** — What useful information or action would disappear if this row were removed?

## 12. Infer what is known and verify what is possible
Accept folders and archives in one picker. Determine type from the selection. Resolve the active target once and check what each operation needs. When only a write is unavailable, keep reading available. Explain the specific limitation and remedy on focus and hover.

**Test** — Is the user being asked to repeat a fact or switch connections for a reason unrelated to this operation?

## 13. Keep sequential work on one page
Use tabs for independent tasks. When each step depends on the previous one, keep the target and settings in place and show the next action with the current result. Preserve access to progress, cancellation and recovery. Let shared history own earlier reports.

**Test** — Could the user choose this view independently, or does the application already know when to show it?

## Review the whole interface
When a defect reveals a pattern, check every occurrence across screens, dialogs and states. Fix the shared design first. Verify the exceptions. A simpler interface removes unnecessary reasoning, duplication and steps while keeping capabilities visible.

## What belongs together?

For each control, ask what it acts on, what changes when it is used, and where the result will appear. If the answer depends on reading another part of the window, change the grouping or the label.

[Group by connection method](screenshots/Device-Control-Target%20picker.png) · [Browse network devices](screenshots/Device-Control-Network%20discovery.png) · [Enter an IP address](screenshots/Device-Control-Manual%20IP.png)

### Discovery and connection

| Within | Action | Result | What commits the choice |
|----|----|----|----|
| USB/JTAG | Expand the serial port list | Refresh the list of serial ports. A listed port does not prove a MEGA65 is attached. Leave busy ports alone. | Connect on the chosen port, then verify the machine. |
| Ethernet | Expand the MEGA65 dropdown | Look for MEGA65 devices on the local network in this field. Show progress, results and Refresh immediately below it. No separate window. Show only MEGA65 responses, identified by interface. Always show the editable IP field. Selecting a result keeps its full address for the connection. Typing works without discovery. | Connect to a discovered device or the entered IP address. |
| Local SD card | Expand the card list | List mounted volumes by name and capacity. Include Browse for card… in the list for a location the system did not identify. Validate the volume and its access. | Open the selected card. Eject a mounted volume here when idle. Browsing cannot format or write to a volume. |

Opening the target picker alone does not search the network. Typing an IP skips discovery. Closing the list stops discovery. Late results never replace typed text or move focus. Refresh only the relevant group. Keep the current target until the user chooses another and it succeeds. Show a result count, an empty result or an error inside that group. Discovery never starts a session, loads a helper, resets a machine or changes the destination. Saved automatic reconnect is a separate, explicit preference. Suppress it after a deliberate disconnect.

### Direct input first

If a button only reveals a field, show the field. Let the same editable control accept typed or discovered addresses. Use a serial port selector directly. Reserve extra steps for a real choice, such as a system file picker, or a consequence that needs approval.

### 1. Let the control show its current value

One target button shows the connection state, transport and port, address or card name. One Filehost button shows “Sign in to Filehost” or the account name and opens account actions. Keep a separate status only when it adds a distinct fact, such as a card being read-only.

### 2. Put actions next to the thing they affect

A footer is for choices about the entire dialog. An IP field belongs under Ethernet. Eject belongs beside the active local SD card in the connection dropdown. An active remote session ends automatically on exit or idle timeout. In the connection menu, End SD session and reset MEGA65 lets the user release the machine early. Warn about resets before starting the helper. Refresh belongs to the file list it refreshes. Forget saved sign-in belongs to the Filehost account. Test by hiding the neighbouring group. Its actions should disappear with it.

### 3. Name the object and the consequence

Replace “Scan again”, “Choose” and “Yes” with words that predict the result. A short “Open” works on a named volume row. Its accessible name includes the volume. Specify the service for sign-in and the destination for copies.

### 4. Separate looking from changing

Finding devices, comparing files and checking for development builds leave the current selection intact. Connecting, writing, repairing and switching channels require separate choices. Warn about a reset before a read that loads a helper.

### 5. Keep one home for each task

Use one Activity history with filters for transfers, core operations and updates. Preserve specific outputs such as saved update reports. Filehost opens the exact download in Files. A shortcut carries the selection to its owner instead of starting another workflow.

### 6. Keep context where it matters

The navigation says Files. The pane says SD card in MEGA65 or SD card in local reader. Repeat the exact destination at the point of an overwrite, restore or flash operation. Cancel approvals if that destination changes.

### 7. Make failure and recovery local

A disconnected card, an empty folder and a read failure need different messages in the affected pane. Preserve other selections. Show the remedy beside each blocked action. Never require hovering over a disabled button.

### 8. Use the same structure for sight, keyboard and speech

Group related controls under named headings. Follow the visual order with Tab. Give row buttons names such as “Select the MEGA65 on this network interface”. A popover expands to its content, stays within the window and returns focus on Escape. Keep the pointer free.

### Before accepting a screen

Can a first-time user predict the result of each action, distinguish a preview from a change, identify the affected machine or file, and recover from failure without a tooltip or manual? Try the same task with keyboard only and enlarged text on all three platforms.

### One toolbar for the selection

Keep navigation with each path. The file selection drives one action row. Copy names its destination. Load, play and edit use the selected file. Show persistent choices as fields or switches, related views as tabs, and familiar icon actions with accessible names and keyboard-focus tooltips.

### Put the action beside the thing it changes

Check SD files for new versions in Files. Update the machine’s core, ROM and system files in System Update. Publish a GitHub release from My uploads. Keep the provider with the source field, and keep the destination visible at confirmation.

### One page for sequential work

System Update has no tabs. Keep the machine, channel and ROM choice in place. Change the status, progress and available action as the operation proceeds. A new approval is needed before overwriting files. The current report links to its record in Activity.

### Separate copying a core from booting a slot

Files → Core library copies and verifies a core file on the active card. The user selects an installation slot on the machine in MEGAFLASH. Boot from slot in Device → Control runs the installed core. Temporary JTAG execution ends on power off.

## What should be enabled?

A design policy for the selected target, subject to a real capability check. A missing tool, write lock, busy port or unknown board always takes precedence. The Files view for a local reader is a proposed extension. Future rows are not shipped functionality.

| Action | USB/JTAG | Ethernet | Local reader |
|----|----|----|----|
| Read model, core and ROM | Probe device | Unavailable | Unavailable |
| Browse files and copy | Card session | Card session | Mounted volume |
| Browse cores, stage files, System Update | Probe and verify | Manual model + verify | Manual model + writable card |
| Program, temporary ROM, reset and video | Supported | Supported options only | Needs a machine |
| Monitor, keyboard, screenshot, SID, BASIC transfer, tests | Serial session | Needs USB | Needs USB |
| Run core, load bitstream, boot slot | Check JTAG or serial requirement | Needs USB/JTAG | Needs USB/JTAG |
| Serve a computer D81 as drive 8 | USB session | Unavailable | Unavailable |
| Mount a root D81 with PRG | Unavailable | Supported | Unavailable |
| Sync to SD card | Proposed · read and verify via USB | Proposed · read and verify via Ethernet | Mounted SD card |
| Eject from connection dropdown | Unavailable | Unavailable | When idle and supported |
| Files · SD commands | mega65_ftp | mega65_ftp | Unavailable |
| File fragmentation | Read cluster list if available | Read cluster list if available | Native layout query |
| Filehost, local library, disk and ROM editing | Independent | Independent | Independent |
| Future · full file backup / restore | Require reads / verified writes | Require reads / verified writes | Check mount permissions |
| Future · whole-card scan | If cluster lists available | If cluster lists available | If physical mapping available |
| Future · defragment | Needs verified exclusive access | Needs verified exclusive access | Only with proven repair support |
| Files · Check for updates (planned) | Read + catalog access | Read + catalog access | Read + catalog access |
| Files · Install file updates (planned) | Verify safe replacement and layout | Verify safe replacement and layout | Verify safe replacement and layout |

### 1. Choose once

The target selector always names a specific endpoint. USB/JTAG and Ethernet are ways to reach a machine. A local reader is a volume. Do not guess internal versus rear slot. If a separate USB machine is available while writing to a reader, allow an explicit “Use detected model” reference without changing the destination.

### 2. Enable actions from evidence

Combine transport, exact tools, responding firmware, card identity, permissions, session ownership and selection. A green device link does not mean a card is open. Do not block USB when etherload alone is missing. For Ethernet retain IPv6, firmware, DIP switch and SHIFT+£ checks, discovery and manual address. Never promise read-back until proven.

### 3. Make unavailable actions useful

Keep their position. Show a short reason and remedy, such as “Needs USB/JTAG”, “Card is read-only” or “Turn off the serial monitor”. Expose the same reason on hover, keyboard focus and to screen readers. Disable only the affected action. A read-only SD card can still be compared or checked when it supplies the required data. Do not start a helper, install packages or change permissions on discovery. Prevent duplicate app sessions from racing for the same port.

### 4. Lock the target during work

Before a write, compare the live volume and path to the approved plan. A changed card, path, target or file invalidates approval. Keep Stop and Activity accessible. On disconnect preserve the completed list, mark partial files unverified and require rechecking before resuming. Never silently fail over to another transport.

### 5. Keep future work honest

The mockups show the intended end state. Do not ship empty future tabs. A file backup covers accessible files and a manifest. A sector image is a separate capability that must include partition metadata and inaccessible areas or explicitly say incomplete. File restore never claims to restore flash slots.

### 6. Verify before repair

Scan all reachable files and count unreadable or excluded entries. Do not infer continuity from size. Require a supported local volume, exclusive access, complete verified recovery copy and adequate space. Recheck hashes and actual layout after moving each file. No automatic formatting, repair or privilege escalation.

### 7. Compare releases conservatively

Keep stable as the default. A one-time development check must show board, source, build ID, package contents and a recovery path. Never silently switch channels. Match Filehost IDs and hashes against extracted file manifests, not archive filenames. Keep changed local files and uncertain matches out of bulk replacement. Use the same visibility scope and last successful catalog snapshot for new listings.

### 8. Remember Filehost sign-in only by request

Proposed storage uses [Windows Credential Manager](https://learn.microsoft.com/en-us/windows/win32/api/wincred/nf-wincred-credwritew), [macOS Keychain](https://developer.apple.com/documentation/security/keychain-services) or [Linux Secret Service](https://specifications.freedesktop.org/secret-service/latest/). Prefer a revocable credential if Filehost supports it. Keep secrets out of settings, logs, backups and drafts. If storage is unavailable or denied, offer session-only sign-in. Sign out ends the session and stops automatic sign-in. Forget removes the stored credential and reports deletion failures. Manage GitHub separately.

## Release checks for all three platforms

Static renders let us inspect hierarchy, density, focus styling and legibility. They cannot establish keyboard behavior, screen-reader support or native contrast compliance.

[Compact desktop in light mode](screenshots/Device-Control-Compact.png) [Device → Keyboard](screenshots/Device-Keyboard.png)

### Keyboard and focus

Tab enters each region once. Arrow keys move within the tab strip, table or tree. Enter opens a folder or non-destructive selection. Space toggles a row. Provide named buttons for drag, double-click and context actions. Keep a persistent focus outline and restore focus after dismissing a dialog.

### No traps

In a dialog keep focus inside the visible dialog only, never confine the pointer, and restore the invoking control on close. Escape cancels. Capture remote keys only after explicit activation. Escape and loss of focus release capture. Provide an accessible button for the original RUN/STOP mapping.

### Readable state

Specify at least 4.5∶1 for normal text and 3∶1 for interaction boundaries and focus. Use icon plus text for state. Selected rows have a marker as well as tint. Aim for 36–44 logical pixel targets. Keep labels visible, never use hover as the only instruction.

### Scale and reflow

At the 860 × 560 minimum and 200% text size, switch to a wrapped top navigation and a single file pane with two named location tabs. Keep selection, active target and copy destination visible. Wrap paths or expose the full selectable value. Scroll long dialog bodies independently of their buttons.

### Screen readers

Give each pane an accessible name, each field a real label and each grid meaningful column and row headers. Expose selected, locked and busy states. Announce phase changes, completion and failures once, not every byte. Keep unavailable actions discoverable through adjacent reasons and keyboard-readable help.

### Platform conventions

Respect system theme, contrast, reduced motion and text scaling. Use system pickers, Downloads and eject behavior. Support the platform primary modifier, Cmd on macOS and Ctrl on Windows/Linux. Separate keyboard input for the app from input for the MEGA65.

### Acceptance before release

Test without a mouse. Repeat on Windows with Narrator or NVDA, macOS with VoiceOver and Linux with Orca. Verify the actual Avalonia accessibility tree, tab order, high contrast, 100–200% scaling, long translations and no off-screen dialogs. These platform tests remain pending.

### Single target control

Announce “USB/JTAG, /dev/ttyUSB1, change target” with expanded state. Enter opens the picker. Tab visits groups and their actions. Escape returns focus. Announce discovery results without stealing focus.

### Fixed controls across transports

Keep Control geometry stable. Expose a disabled action’s specific reason on hover and keyboard focus, with an accessible description and Escape dismissal. Use a focusable wrapper if the native disabled button cannot receive focus. A dash means the device did not supply that value. Announce the reason to a screen reader. Do not infer firmware or video state from the selected model.
