# Changelog

Document notable user-visible changes to this project here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project may follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html)
when that matches its release model.

> Maintenance: add a `## [<artifact>][<version>] — YYYY-MM-DD` section in the
> same change that bumps a released artifact's version. Keep released entries
> newest-first and write them for users rather than contributors.

## [PartsProof][1.0.2] — 2026-12-27

### Fixed

- With Windows text set to 150% or larger, the words on the two blue buttons and in the results table were cut off. The whole window now grows with the text.

## [PartsProof][1.0.1] — 2026-12-27

### Changed

- PartsProof no longer asks for administrator permission each time it opens. It still reads every part, but Windows usually keeps a drive's hours of use hidden without that permission.
- A package for the Microsoft Store is built and tested with every change.

## [PartsProof][1.0.0] — 2026-12-27

### Added

- A setup program that needs no administrator password, and normal removal from Windows settings.
- A **Copy to USB stick** button that copies the program and your saved lists.
- Lists on a plugged-in USB stick are found automatically.

### Fixed

- On real Windows, the two main buttons were very tall and left little room for the results.
- The bottom buttons could be off the screen on small laptops with large text.
- Dates were saved in the local calendar, such as Thai or Hijri, which mixed up the order of saved lists.
- A battery that was removed was marked "Check by hand" instead of "Missing".
- Lists were lost if the program was opened from inside a zip file.

## [PartsProof][0.9.0] — 2026-12-26

- First version.
