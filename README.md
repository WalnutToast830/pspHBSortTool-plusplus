pspHBSortTool++ v1.0.0

> [!WARNING]
> **Disclaimer:** This tool has been improved using AI. If this bothers you, please use the original pspHBSortTool.

This is a utility for Windows that enables you to "sort" HB items on your
PSP into a preferred display order. It is designed around Bubbletune's Game
Categories plug-in (credit where credit is due...) and built ontop of the original 
pspHBSortTool by partqual. It allows you to move items between categories and 
to add new items/categories on the fly.

It also includes category sorting and savedata backup utilities.

Instructions can be found in "instructions.txt".

Credits:

Many thanks to Bubbletune for the superb Game Categories plug-in.

Many thanks to partqual for creating the original pspHBSortTool.



______________________________________________________________________________
INTRODUCTION:

Something that always bothered me about the orignal tool was how slow it was.
It often hung when opening, requiring you to reopen the tool multiple times,
and even then it would take some time to load all the items from the PSP.

With the rise of AI programming, I wanted to see how much the program could 
be improved with the power of modern programming. 

The result is a much faster and far more pleasant program to use. 


Note 1:
This application was built using C# - and needs the .NET Framework 4.8 to run.

Note 2:
File/Folder timestamps on the source drive *ARE* updated by this application.
The details of these changes are listed in the instructions. Please do *not*
use this app if you need file/folder timestamps to remain constant.

______________________________________________________________________________

CLAIMS:

Loading items from the PSP is up to 5x faster

CSO loading is up to 6x faster

PIC1 loading is up to 4x faster

Sorting is up to 30x faster

Overall, 3-10x more responsive to use, with loading 2-5x faster

______________________________________________________________________________

HISTORY:

v1.0.0
+ Renamed to pspHBSortTool++ and versioned 1.0.0; INI file is now pspHBSortTool++.ini;
+ Rebuilt for .NET Framework 4.8 and replaced embedded Ionic.Zlib with built-in System.IO.Compression;
+ Reworked ISO/CSO reading with bounds-checked block/index/offset arithmetic, ceiling block counts, safe decompression limits and graceful failure on corrupt images;
+ Added a shared validated ISO/CSO directory walker with a configurable path-table limit (now supports 4096-byte tables) and per-file directory metadata caching;
+ Made CSO block-index reads lazy (512-entry chunks) instead of loading the whole index up front;
+ Deferred PIC1 image loading until the info popup is opened instead of decoding every PIC1 during the initial scan;
+ Fixed PBP PIC1 extraction (correct header offsets) and PBP title editing validation/stream handling;
+ Replaced the PARAM.SFO reader/writer with a bounds-checked implementation; malformed SFO data is rejected safely and title edits enforce the original length and underscore padding;
+ Fixed GDI+ stream/bitmap lifetime and disposal leaks (icons, thumbnails, PIC1 and missing-icon resources);
+ Fixed file-handle leaks and overly strict file locks (small reads now use FileShare.Read; PBP/INI writes use using blocks);
+ Made INI parsing case-insensitive and INI saving atomic via a temporary file;
+ Fixed SaveData backup/restore to replace target folders atomically, preserve file/folder timestamps, remove stale files instead of merging, handle UNC paths and return on free-space errors instead of copying anyway;
+ Replaced O(n^2) list sorts with a stable O(n log n) Array.Sort helper across the main grid, category sorter and SaveData/Restore tools;
+ Batched ListView population (BeginUpdate/EndUpdate + AddRange) to speed up and de-flicker loading;
+ Parallelized drive readiness checks with per-drive timeouts (1.5 s fixed / 250 ms network/CD-ROM) and observed task exceptions;
+ Scanned "%" homebrew folders with one directory pass and a dictionary lookup instead of repeated linear searches;
+ Moved main item scan, drive detection, drag/drop copies, cleanup/read-only tools and SaveData loading/backup/restore/delete off the UI thread; removed Application.DoEvents() calls;
+ Added cached item lookups by UniqueID and unified sorting helpers for faster grid actions;
+ Optimized folder size calculation to enumerate cached FileInfo metadata without extra per-file stat calls;
+ Cached the filename-sanitizing regex and switched culture-sensitive ToUpper()/ToLower() calls to invariant variants;
+ Added cancellation-aware, timestamp-preserving file/folder copy helpers and overwrite confirmation for dropped items;
+ Fixed short-path extension checks in drag/drop, copy error vs cancel reporting, and the split-EBOOT percentage-folder check;
+ Fixed category moves creating empty destination folders before conflict validation;
+ Added unsaved-changes prompts on exit, reload, options, warning/eboot-size changes, category sort, cleanup and validation; closing now goes through FormClosing;
+ Added a one-time PIC1 failure warning instead of silently ignoring corrupt images;
+ Updated version/About display and documentation for pspHBSortTool++ v1.0.0.
