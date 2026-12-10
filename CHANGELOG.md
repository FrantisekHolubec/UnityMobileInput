# Change Log

All notable changes to this project will be documented in this file.

## [2.1.1] - 2026-12-10
- ### Fixed
- Text size follows the field on screen, a field created inside a scaled-down popup no longer stays at size zero
- ### Added
- Native field hides while it is off screen or other UI covers it (`IsHiddenWhenObscured`, on by default), Android drew it clamped to the screen edge over other panels

## [2.1.0] - 2026-07-30
- ### Added
- New Input System support, falling back to the legacy Input Manager (upstream PR #145)
- AndroidManifest patched at build time, covering both the classic Activity and the GameActivity entry point (upstream PR #146)
- ### Fixed
- Content type applied at runtime no longer ORs its flags onto the previous type
- Missing Android input type flags: signed integer/decimal numbers, word capitalization for names, explicit number class on numeric passwords
- Pin content type is masked on iOS, matching Android and Unity's own ContentType.Pin
- Tap-to-hide compares taps against the field's screen rect instead of its local one, counts taps per touch rather than per device, and triggers when a tap ends rather than when the next touch starts
- Android key polling detaches its keyboard handler on destroy and no longer resends the last typed character
- AAR filename casing no longer mismatches its .meta
- Keyboard show/hide detection uses a density-based threshold
- Keyboard reopens when tapping an already-focused field
- ### Changed
- Android build: AGP 8.11.1, Gradle 8.13, compileSdk 36, Java 11
- Dropped the unused pre-AndroidX appcompat-v7 and support-test dependencies
- Removed the Russian readme
- ### Performance
- Parent canvas resolved once instead of four times per field per frame, and the corner buffer is shared instead of allocated each frame
- Removed LINQ from the per-frame input polling path

## [2.0.6] - 2026-07-28
- ### Fixed
- Native input lifecycle and visibility races

## [2.0.5] - 2024-12-10
- ### Added
- Set caret position

## [2.0.4] - 2024-09-10
- ### Added
- Change keyboard language

## [2.0.3] - 2024-08-28
- ### Added
- Custom text selection color (Android)

## [2.0.2] - 2024-08-27
- ### Added
- Custom caret/cursor/handles color
- Methods for more flexible keyboard height control #114
- ### Fixed
- Prevent double field initialization

## [2.0.1] - 2024-05-02
- ### Fixed
- Keyboard autohide on tap #110

## [2.0.0] - 2024-03-26
### Release v2
