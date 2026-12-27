namespace Mega65Gui.App.ViewModels;

public sealed record HelpLine(string Heading, string Description);

public static class PageHelp
{
    public static IReadOnlyList<HelpLine> CardBrowser { get; } =
    [
        new("What it does", " – Copies files between this PC (left) and the SD card inside the MEGA65 (right) over the USB cable, without taking the card out. For a card in this PC's card reader, use SD Card Sync or the file manager."),
        new("Open card", " – Loads a small helper program into the MEGA65. Anything unsaved in its memory is lost, and the MEGA65 resets when you close the card."),
        new("Arrows", " – → copies the selected PC files and folders onto the card; ← copies the selected card files and folders to the PC folder. You can also drag them, including from the file manager. Folders are copied with everything inside them."),
        new("Files already there", " – You choose for each one: Replace, Skip, or Replace all / Skip all for the rest of the copy. Stop finishes the file being copied, then stops."),
        new("Name check", " – Before copying to the card, names that BASIC cannot load (a leading $, commas, colons, quotes), empty files and disk images that are not 819,200 bytes are pointed out. Capital names writes names in capitals, as the MEGA65's directory shows them."),
        new("Card reader", " – Pick an SD card in this PC's card reader as the left side, and Eject it safely when you are done."),
        new("New folder, Rename, Delete", " – Change the files on the card. Delete always asks first."),
        new("Mount D81", " – Inserts the selected .D81 disk image into the MEGA65's virtual floppy drive."),
        new("Info", " – Shows a file's size and where it is stored on the card."),
        new("Card space", " – Counts the free space on the card and lists its MEGA65 ROMs. Counting reads the whole card, so it takes a while on large cards."),
    ];

    public static IReadOnlyList<HelpLine> CoreManager { get; } =
    [
        new("Library", " – Add .cor and .bit files (or a .zip/.7z that contains them) with Add cores or by dropping them on the list. Each file is checked and stored once; favourites, categories, tags, notes and artwork are yours to set."),
        new("Compatible", " – Only when the core's header names the same board the MEGA65 reports. A .bit file does not say which board it is for, so it shows as Not confirmed; boards named in a file name are hints, never proof."),
        new("Run now (temporary)", " – Loads the core into the FPGA over USB/JTAG with m65 (a .cor through the .bit it contains; a .bit only after you set its board). Nothing is written to flash and the MEGA65 goes back to its normal core when switched off."),
        new("Flash slots", " – Restarts the MEGA65 from a core already in a slot. This app cannot read what a slot holds; the notes there are your own."),
        new("Install to a flash slot", " – Copies the .cor to the SD card (you approve the change; anything replaced is backed up and the copy is verified). You then install it with MEGAFLASH on the MEGA65. Storing a core on the card does not make it startable."),
        new("Filehost", " – Alternate, arcade and official cores from files.mega65.org. Downloads are checked and added to the library, and the library shows when a newer version is published."),
    ];

    public static IReadOnlyList<HelpLine> Device { get; } =
    [
        new("Connection", " – Pick the USB/JTAG serial port and press Connect, or find the MEGA65 on your network with Ethernet. Most features need USB/JTAG."),
        new("Reset, C64, MEGA65", " – Restart the machine, or restart it straight into C64 or MEGA65 mode. Anything unsaved in memory is lost."),
        new("Camera button", " – Saves a picture of the MEGA65's screen as a PNG file in your Pictures folder and shows it on this page."),
        new("Without a reset", " – Go 64 switches to C64 mode the way typing GO64 does; Go 65 types SYS 58552 in C64 mode to come back. Neither restarts the machine."),
        new("Drop a file to send it", " – Drag a program (.prg) here, or press Choose, to load it into the MEGA65. Tick Run to start it; tick C64 program for C64 software."),
        new("More options", " – Reset first (untick to load into the running machine), load to the address stored in the file (like LOAD\"…\",8,1), switch to PAL or NTSC, and over Ethernet mount a .D81 from the card's root folder with the program."),
        new("Disk from this PC", " – Uses a .D81 on your PC as the MEGA65's drive 8 over the USB cable, without copying it to the card. The MEGA65 can read and save to it until you press Stop. A backup copy is made first. Do not reset the MEGA65 while it is in use."),
        new("BASIC editor", " – Write or paste a BASIC listing, save it as a .bas text file, and type it into the MEGA65 at the READY prompt."),
        new("SID tune", " – Plays a C64 music file (.sid). The MEGA65 switches to C64 mode; keys 1–9 on the MEGA65 pick the song."),
        new("BASIC text", " – Types a BASIC listing saved as text (.bas/.txt) into the MEGA65, as if you typed it yourself."),
        new("ROM (temp)", " – Starts the MEGA65 with a ROM file from this PC, to try it out. Your SD card is not changed; switching off brings back your normal ROM."),
        new("Bitstream", " – Loads a core (.bit) into the FPGA until you switch off, without touching flash. Needs the WinUSB driver on the adapter's JTAG side."),
        new("HICKUP", " – Loads a different hypervisor (HICKUP.M65) until the next reset. Mainly for developers."),
        new("PAL / NTSC", " – Switches the video mode. Your screen may go blank for a moment while it re-syncs."),
        new("Start slot", " – Restarts the MEGA65 from a core already stored in one of its flash slots. Nothing is written to flash."),
        new("Run hardware self-test", " – Checks that connecting, typing, loading programs and the SD card all work. It leaves the machine as it found it."),
        new("Run unit tests", " – For programmers: runs a test program that reports its results to the PC (the official m65 unit-test mode) and shows how many tests passed or failed. A log is saved in the reports folder."),
        new("PRG autoload", " – For programmers: choose a folder and press Watch, and every .prg you build there is sent to the MEGA65 and run straight away."),
        new("Remote SD card", " – Type mega65_ftp commands (dir, get, put…) for the card inside the MEGA65. The SD Card Browser does the same with buttons. Save keeps everything shown below in a text file."),
    ];

    public static IReadOnlyList<HelpLine> MyUploads { get; } =
    [
        new("What it is", " – The same as My File Uploads on files.mega65.org, for developers who publish cores, ROMs and programs. Sign in with your Filehost account first."),
        new("Start with the task", " – First choose what you want to do: upload a new file, upload a new version, or edit details. The page then only shows what that task needs, and the heading names the file it works on."),
        new("New version", " – Choose the file on the left, choose the new file, check the version number and press Upload version. Create new version adds it and makes it active; Replace latest version deletes the latest one."),
        new("New file", " – Choose the file to upload (or fill it from GitHub), fill in title, type, description, platform and access, then press Upload new file."),
        new("Details", " – Change the attributes and press Save details. They are also saved with every upload, as on the website."),
        new("Fill from GitHub", " – Paste a repository link and press Fill from GitHub: the newest release file is downloaded and the title, description, search tags, version and comment are filled in from GitHub. Check them, then upload."),
        new("GitHub link", " – Link a file to its GitHub repository and the release file to use (such as MegaST-*.zip). Sync uploads the newest release as a new version if it is not on the Filehost yet. The version number is taken from the tag (v1.2 becomes 1.2)."),
        new("Safety", " – Nothing is uploaded or changed on the Filehost until you confirm it. Previews, deleting files and versions, and choosing the active version are done on the website."),
    ];

    public static IReadOnlyList<HelpLine> SdSync { get; } =
    [
        new("What it does", " – Copies a set of files (for example a release package or a game collection) onto an SD card in this PC's card reader, only changing what is different."),
        new("Package", " – The files you want on the card: a downloaded .7z/.zip archive, or a folder."),
        new("SD card", " – The card in this PC's card reader."),
        new("Check fragmentation", " – Select a disk image on the card to check whether its data is stored in one continuous run. This does not move or repair files."),
        new("Compare", " – Lists every file as new, changed or the same. Nothing is written yet."),
        new("Eject", " – Safely ejects the card from the card reader when you are done, so it can go back into the MEGA65."),
        new("Review and apply", " – Shows the changes for approval, backs up any file that will be replaced, then copies. Files are never deleted from the card."),
    ];

    public static IReadOnlyList<HelpLine> Terminal { get; } =
    [
        new("Open", " – Connects to the MEGA65's built-in serial monitor over USB/JTAG. The monitor replies to short commands; its prompt is a dot (.)."),
        new("Useful commands", " – h shows the core version · r shows the CPU registers · m 2001 shows memory from $2001 · d 2001 disassembles from $2001. Type a command in the box at the bottom and press Enter."),
        new("Careful", " – Some monitor commands change memory or stop the CPU. If the MEGA65 stops responding, press Reset on the Device page."),
        new("Remote keyboard", " – Turn it on, click the blue box and type: your keys are pressed on the MEGA65. Enter is RETURN, Esc is RUN/STOP, F1–F12 are the function keys. The buttons press keys a PC does not have (ESC, HELP, NO SCROLL, F13, F14 …); CTRL, MEGA and ALT are held for the next key you press."),
        new("Developer", " – Save a range of the MEGA65's memory to a file, or stop the CPU at an address (breakpoint), look at the registers, then clear it and continue."),
        new("Close", " – Frees the USB connection for the other pages. It closes by itself when you leave this page."),
    ];

    public static IReadOnlyList<HelpLine> Tools { get; } =
    [
        new("Why they are needed", " – MEGA65 GUI talks to the MEGA65 through the official MEGA65 tools (m65, mega65_ftp, etherload)."),
        new("Install device tools", " – Downloads the recommended (development) build, which has the newest fixes."),
        new("Stable release", " – Downloads the latest stable build from the Filehost. Some features require a newer development build."),
        new("Use existing folder", " – Use tools you already have on this PC instead of downloading them."),
    ];

    public static IReadOnlyList<HelpLine> ToolsPage { get; } =
    [
        new("D81 disk image", " – A .D81 file is a virtual 3.5\" floppy disk. Create one, put programs from your PC or from another D81 on it, or take files off it. Copy it to the SD card and mount it on the MEGA65, or use it straight from this PC with Disk from this PC on the Device page."),
        new("ROM start-up settings", " – The MEGA65 ROM remembers a few start-up choices: CPU speed, font and screen colours. Open a copy of your MEGA65.ROM, change them and save a new ROM file. Save settings keeps your choices, so you can load them onto the next ROM version."),
        new("ROM patch (.rdf)", " – Some ROM changes are shared as small patch files instead of whole ROMs. Choose the patch and your ROM, and a patched copy is saved. Your original ROM is never changed. You can also make a patch from an original and a changed ROM."),
        new("Core file (.cor)", " – Check that a core file is complete and undamaged before flashing it, or build a .cor from a .bit bitstream (for core developers). You can also save the .bit inside a .cor, or make an .mcs for Vivado."),
        new("Using the results", " – Copy a new disk or ROM to the SD card with the SD Card Browser. To try a ROM without copying it, use ROM (temp) on the Device page."),
    ];

    public static IReadOnlyList<HelpLine> Update { get; } =
    [
        new("What it does", " – Brings your MEGA65 up to the latest official release: the core (the FPGA \"hardware\"), the ROM and the system files on the SD card."),
        new("Model", " – Leave on Auto to read it from the MEGA65 over USB, or pick it if the MEGA65 is not connected (for example when its SD card is in a PC card reader)."),
        new("SD card", " – \"In the MEGA65\" updates the card while it stays in the machine (needs the USB cable). \"In a PC card reader\" updates a card you have put into this PC."),
        new("Include the closed ROM", " – The MEGA65 ROM is only available to owners. Tick it, and sign in with your Filehost account, to update the ROM too."),
        new("Update My MEGA65", " – Runs the 12 steps below. Nothing on the card changes until you approve the list of changes; replaced files are backed up first."),
        new("The core", " – Installing a core into flash is done on the MEGA65 itself (MEGAFLASH). The update copies the core to the card and tells you exactly what to press."),
    ];
}
