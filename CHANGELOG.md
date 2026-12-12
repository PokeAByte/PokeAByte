[Version 0.11.5](#0115)  
[Version 0.11.4](#0114)  
[Version 0.10.3](#0103)  
[Version 0.9.2](#093)  

# 0.11.5

This is a maintenance release.

- Upgraded the .NET target framework to 11.
- Updated various packages

Performance should improve a little.

# 0.11.4

This is a housekeeping release focused on documentation improvements and refactoring.

- Updated various packages.
- Added an [OpenAPI specification](https://en.wikipedia.org/wiki/OpenAPI_Specification) to the release artifacts.
- Overhauled the [manual documentation](https://github.com/PokeAByte/PokeAByte/tree/main/docs) detailing how mappers work.
- Fixed a bug where the frontend would fail to refresh the list of installed mappers in some cases.

# 0.11.3

## Bugfixes
- Fixed debug information being shown in some edgecases when the user has outdated favorites.
- Fixed a bug where new users would be unable to download mappers.

## General
- Updated the JavaScript engine, which may improve performance very slightly on some mappers.

# 0.11.2

## Bugfixes

- `EDPS.Bizhawk.dll` would fail with Nintendo DS games.
- The button "Check for updates" did not properly fetch new mapper information from GitHub.

## General

- Improved logging for when a mapper contains multiple overlapping glossary values.

# 0.11.1

## Bugfixes
- When trying to rearrange favorites in the UI settings, favorites got deleted or would not be moved.

# 0.11.0

## General

- Reworked how Poke-A-Byte downloads mapper files and how it manages those files after they are downloaded.
- Properties of type `binaryCodedDecimal`  can now be written to.
- Updated the JavaScript engine, which should lower memory and CPU utilization a little on certain mappers.
- Made a small optimization in game memory management, reducing CPU work in the gen 3, 4 and 5 mappers.
- Updated the JavaScript engine for a moderate performance boost.

## Breaking changes

- **The legacy BizHawk driver has been removed.** You can still use the `EDPS.Bizhawk.dll` with the emulator protocol driver
  if you wish to continue using BizHawk. 
- The general application settings are no longer read from `appsettings.json`  but instead stored in the Poke-A-Byte configuration directory (where the mappers are also stored). 
- Local mapper directories are no longer supported (a "mappers" folder next to the PokeAByte.Web.exe).

## Breaking technical changes

- `GET /mapper-service/get-mappers` now returns a different type of object.
- `PUT /mapper` Has been removed, please use `PUT /mapper-service/change-mapper`.
- `PUT /mapper-service/change-mapper` now expects a path, not an ID.
- Removed the "StaticMemoryDriver".
- `PUT /driver/memory` has been removed (allowed to interact with the StaticMemoryDriver)

# 0.10.3

## UI

### Improvements 
- The "sticky header" and "track recent recent mapper" options now default true.
- When copying an address via the button, the "0x" prefix is no longer copied with it.
- Added button to collapse all properties & attributes.
- When reloading a mapper, a toast notification is now shown on success.
- Improved layout on small / narrow windows.
- Improved the behavior of the combined input/select box for properties with reference values.

### Bugfixes
- Fixed hover effect on icon buttons.
- Fixed the display of the secondary property name (e.g. "Item -> 0 Potion").
- Fixed various small layout issues, particularly with margins around input elements and buttons.
- Fixed vertical alignment of "0x" prefix in attribute table.
- When loading a mapper via the favorites panel, a loading indicator is now shown.

## Core

### Improvements
- Clients can now write the integer value of a reference property as well as the string value.

For example if the byte value `20` is mapped to `"Potion"`, writing `20` is now allowed, but was previously met with an error.

- Properties reading from select bits of a memory byte now behave more consistently when freezing their values.

When freezing a property with `bits="1"` to `1` and then writing to the property with `bits="2"`, previously 
the value of bit 2 would have been overwritten. 

So, before:
```
Property A: write and freeze 1 to bit 1:
00000000 -> 00000001
Property B: write 1 to bit 2:
00000001 -> 00000011
Property A: Is frozen, but byte was modified. Reapply value:
00000011 -> 00000001
```

Now:
```
Property A: write and freeze 1 to bit 1:
00000000 -> 00000001
Property B: write 1 to bit 2:
00000001 -> 00000011
Property A: Is frozen, but byte was modified, ensure bit stays the same:
00000011 -> 00000011
```

## Bugfixes

- Fixed a timing issue with notifying clients about certain property changes (mainly affected freezing).
- Writing boolean values to a `bit` now works properly.
- Fixed some potential deadlocks (hangs).

# 0.10.2

- Fixed properties rendered as drop-downs not updating after a write.
- Fixed property editor not updating correctly when switching between different mappers
- Fixed a timing issue with the Emulator Data Protocol driver, mainly affecting the Bizhawk tool.
  It could lead to the UI not showing the correct data for some mappers until the page is refreshed.

# 0.10.1

## Bugfixes

- Fixed a silent crash that occurs when running PokeAByte 0.10.0 as the first version used (or a fresh user profile).
- Fixed defaults in `appsettings.json`.
  - Note that if you have configured your appsettings in the UI, you'll have to reset them if you use the appsettings.json
    provided with this release. This may change in the future.
- Fixed performance issues in the UI:
  - Searching for properties (advanced mode) should be a lot more responsive.
  - Frontend should use slightly less CPU and memory.

## Other changes

- Added an icon to the windows executable.
- Replaced the old blazor favicon with an original icon

The icon is subject to change.

# 0.10.0

**Important**: The drivers for the RetroArch protocol and the old BizHawk external tools are being deprecated.

## Features

### UI

- Added a "Poke-A-Byte settings" panel to the settings tab.
  Allows configuration of the `appsettings.json` options through the Web UI.
- Added a "UI settings" panel to the settings tab.
  - Added an option to preserve frozen property values between mapper reloads (via the button in the header).
- Added favorites 
  - You can favorite a mapper via the heart icon in the mapper select.
  - Favorite mappers are shown as buttons above the "Load mapper" panel for those mappers with one click.
  - In the UI settings panel, you can clear your favorites or change their order.
- Added "recently used mapper" panel
  - Must be enabled in the UI settings
  - Shows the last 5 most recently used mappers.

### Core

- Emulator Data Protocol: Added "FREEZE" and "UNFREEZE" instructions. This can reduce communication overhead when freezing properties that update frequently in the game.

## Bugfixes

### Core

- When freezing properties, sometimes the displayed value and the actual value would desync. This was mostly a display
  issue but could cause undeseriable behavior in some scenarios.
- Fixed handling of string property writing. String values are now properly limited to the properties `Length` in bytes, minus the terminator character.

## Mapper changes

- Mapper syntax version is now `4`
- Added `game_functions` module to mapper scripts with `pokemon` class.
  - You should add `syntax="4` to the mapper XML so users get prompted to upgrade Poke-A-Byte when trying to load it.

```js
import { pokemon } from "game_functions";
// `pokemon` has the following methods:
pokemon.Decrypt(gameGeneration, byteArray);
pokemon.Encrypt(gameGeneration, byteArray);
```

## Other changes

### Core

- Tweaks to the format of the logging.
- Improved several error messages, especially JavaScript related errors.
- EDPS.Bizhawk: Reject Poke-A-Byte setup if more than half of blocks are unreadable. This prevents Poke-A-Byte from loading a mapper "succesfully" on the wrong game.

### UI

- Minor UI tweaks (phrasing, margins, etc).
- When loading a new mapper, or reloading the current one, old error notifications are cleared.
- Fixed display of the Poke-A-Byte version in the footer of the UI.
- The "Settings" tab is no longer exclusive to advanced mode.
- Tab and escape now work properly in dropdowns.
- Improved feedback when a mapper download fails.

# 0.9.3

## Bugfixes

- Accidentally introduced and incompatibility in the emulator data procotol, causing property writes to fail when
  using the EDPS bizhawk tool.

# 0.9.2

## Features

- The EDPS driver can now work on macOS (thanks to Snowy).
- Changes to the EDPS protocol. The Bizhawk Tool will now stop providing memory if Poke-A-Byte unloads the mapper.

## Bugfixes

- Fixed and edgecase where some properties may not get updates correctly the first time the game memory changes.
- Fixed an inconsistent spacing in the property table in the UI.
- EDPS: Create the memory mapped file in /tmp/ on macOS.

## Performance

- Improved *perceived* performance of property search in the UI (advanced mode).
- Upgraded to .NET 10, which gives a small performance improvement for some mappers.
- Updated several dependencies, which should make memory utilisation more consistent when switching between mappers.

# 0.9.1

## General
- The mapper syntax version is now `2`. If you use new mapper features (see below) add `syntax="2"` to the
  `<mapper />` element. That way people using older versions of Poke-A-Byte will get an error message telling them to
  update when they try to load that mapper.

## Features
- UI: The first item in a combobox will automatically be submitted if enter is pressed without a selection.
- Added a search function to the property editor (advanced mode)
- Added a new (old) property type: `byteArray`. Their `Value` is always the same as their `Bytes`.
- Added support for the `containerprocessor`, allowing the mapper JavaScript to react to  writes of properties that
  live outside the default memory container. This can be used to update encrypted memory regions in a game. 

## Bugfixes
- Fixed the "freeze" button turning completely blue, instead of just the icon inside.
- Fixed an issue with bogus memory reading when using the EDPS bizhawk integration tool.
- Fixed style inconsistencies with the comboboxes.
- EDPS BizHawk tool: Changed when memory is written back to the game, increasing reliability.
- Fixed "0" and null options not being available in dropdowns for certain properties (such as Yellow -> status_condition).

## Performance
- Skip memory boundary checks when address has not changed. Reduces CPU work by ~10% for mappers with a lot of properties.
- EPDS BizHawk Tool: Reduced amount of memory used, reduced number of memory copy operations.

# 0.9.0
- [Features](#features)
- [UI Features](#ui-features)
- [UI Features](#ui-features)
- [Bug fixes](#bug-fixes)
- [Performance](#performance)
- [Other changes](#other-changes)

## Features

* Added Linux support for the BizHawk integration tool.
* Added Linux support for the BizHawk driver.
* Added a "Reload mapper" button to the property editor.
* Reduced the download size from roughly 40mb to 10mb (zipped, exact numbers depend on platform).

## UI features
## Notable UI Changes

### Header
- Status information is displayed in a more direct fashion.
- Removed the "power" button that was just a link to the mapper tab.
- Added a button to unload the current mapper.
- Added a button to reload the current mapper.
- Added a button to toggle advanced mode.

### Advanced mode

Some UI elements are now only shown when the "advanced mode" is active. This mode can be toggled by clicking on the rocket icon in the header.

- Disabled by default
- If disabled, the following features are hidden by default (compared to the old version).
  - "Open mapper folder" and "open archive folder" buttons in the mapper management tab.
  - The "Settings" tab.
  - The property details table (the fold-out that shows type, length, path, ...).

### "Mapper" tab
- Now organized in panels underneath each other, rather than tabs. 
- Poke-A-Byte will remember which panels you opened and closed. This information is stored in your browser.
- "Open Mapper Folder" now creates a toast notification.
- Added a filter dropdown to narrow the mapper selection by category (GEN1, GEN2, ...)
- When restoring or deleting a mapper from the backups, the dialog will inform you about the files that are going to be restored / deleted.

### "Properties" tab

- The save icon button is only shown when a change was made (but not yet saved).
- An undo button has been added to discard pending changes.
- The "freeze" icon button was moved to the left side of the input.
- When clicking on the freeze icon with a pending edit, the property will be saved as frozen with the new value.
  Same as if you saved first and then froze.
- Advanced mode: The address of the property is shown to the right of the input.
- Advanced mode: Properties can be hidden. To unhide the properties, click the eye-icon at the top of the properties
  page to show all hidden properties, then toggle the ones you want to display again.
- The property details table only shows entries that have data. e.g. if a property does not have a `size`, then the size
  row is omitted.
- Edits made in the "bytes" row can now be saved. A contextual undo button was also added.
- When clicking on the "copy" button of the bytes row: The string copied to clipboard has a different format.
  Previous: "00 00 00 00"
  New: "0x00 0x00 0x00 0x00"
- Removed the warning text about "deprecated" mappers.
- Removed "unload mapper" button (see header).

### Settings:
- When clearing your github settings, a confirmation dialog will open first.


### Other:
- Toast notifications now appear on the right.
- Errors encountered by Poke-A-Byte while processing the mapper are now shown as toast notifications
  - These notifications do not automatically disappear.
  - Repeat notifications with the same text are merged.
- If more than 5 notifications are active at the same time, a "Delete all" button is shown.
- Added a link to a newly added license page in the footer. Click on the underlined "AGPL" to get there.
- Various tweaks to the wording of confirmation notifications.
- Various errors are now communicated via notification instead of just via the error log.

## Bug fixes
* The Poke-A-Byte Integration Tool for BizHawk no longer crashes if it is closed and then re-opened in the emulator.
* Fixed compatibility of the RetroArch driver with macOS (with a lot of help from MVF).

## Performance

* The UI should be more responsive. Having the UI open should also be less of a strain on Poke-A-Byte.
* Improved the performance of the BizHawk driver by being smarter with the work done per read and reducing memory overhead.
* Various performance improvements in property processing.
* Various performance improvements for reading the memory from the individual emulator drivers.
* Dropping the old UI reduced the base CPU and memory load.
* Avoid some work and memory use by only initializing drivers if and when they are used.

### Performance comparison

Mapper: "(GEN3) pokemon emerald deprecated ne:"
- CPU: 1 core @ **10.75  %** -> **5.43 %**
- RAM: **203 MB**  -> **163 MB**

Mapper: "(GEN3) pokemon emerald":
- CPU: 1 core @ **20.96 %** -> **6.07 %**
- RAM: **212 MB** -> **166 MB**

Performance gains may vary by platform. They definitely vary by mapper and target emulator. 
Tested by starting Poke-A-Byte fresh, loading the mapper, closing the Poke-A-Byte UI tab, connect a WebSocket client, 
then taking the average CPU load over 60 seconds and noting memory usage after those 60 seconds. 
All tests used the BizHawk driver available to both versions.

### EDPS Bizhawk integration performance

CPU load reported for `EmuHawk.exe`  (as percent of a single CPU core):  
**Pokemon Emerald**  
`PokeAByte.Integrations.BizHawk.dll`: **80 %**, 240 fps  
`EDPS.Bizhawk.dll`: **53 %**, 240 fps

**Pokemon Platin**  
`PokeAByte.Integrations.BizHawk.dll`: 120 %, **185 fps**  
`EDPS.Bizhawk.dll`: 125%, **240 fps**

## Other changes
- The frontend no longer references public CDNs for fonts or images. This should mean Poke-A-Byte can be used offline with less problems.
- Some calls to the GitHub API are now being cached for 60 seconds.

# 0.8.1 (2024-11-09)
## Bug Fix

* Fixed a race condition in MapperClientService.cs in function HandlePropertyChangedEvent where _pendingUpdates was being modified while it was being read

# 0.8.0 (2024-11-09)

## Features

* Added a new Websocket message Hello that provides the current mapper metadata and glossary.
* Added a new API for mapper javascripts: __mapper.copy_properties(sourcePath, destinationPath) can be used to
* copy properties in bulk from C#, as the JavaScript implementation may be slow for some mappers.
* Added new REST APIs:
	* /mapper-service/get-mappers
	* /mapper-service/is-connected
	* /mapper-service/change-mapper
	* /mapper-service/get-properties
	* /mapper-service/get-glossary
	* /mapper-service/unload-mapper

## Bugfixes

* Fixed the "Open Mapper Folder" button on Linux (and hopefully macOS)
* Fixed downloading of mappers on Linux caused by case mismatch of the target download folder.
* Fixed a failure to reconnect to RetroArch after restarting the emulator. 
* Fixed some values not updating in the Poke-A-Byte web UI properly (caused by failing to length-validate a glossary string).

## Performance

* Drastically improved the performance of the RetroArch driver (also used for SuperShuckie).
* Improved performance of various mappers by avoiding the silent throwing and catching of exceptions when
    re-calculating memory addresses. Any mapper that sets variables.reload_addresses = true; will likely benefit.
* Reduced memory use and in property processing.
* Various other general performance improvements in property processing.
* The Poke-A-Byte web-UI no longer creates excessive CPU load:
    * Now only updates every 15 milliseconds, to reduce the amount of work needed.
    * The UI now only updates properties that have actually changed.
    * Fixed an issue with lingering unused memory after browser tab has been closed.

## Other

* Poke-A-Byte now logs the version and commit hash on startup.
