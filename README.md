# Unity UI Toolkit Settings Screen (Mobile)

A mobile settings screen built with Unity UI Toolkit (UXML + USS + C#) in Unity 6.

## What it does

- Master, music and sound effects volume sliders, a vibration toggle and a graphics quality dropdown
- Settings saved with PlayerPrefs when the screen closes or the app is backgrounded, not on every slider drag
- One column in portrait, two columns in landscape. USS has no media queries, so the controller adds a `landscape` class when the panel is wider than 1.2 times its height
- Content kept inside `Screen.safeArea`, so notches and rounded corners do not cover controls
- Touch targets sized for phones (rows at least 112 reference pixels tall on a 1080 x 1920 reference)
- Settings data (`SettingsData`) kept separate from the UI (`SettingsController`), so game scenes can read settings without loading this screen

## Tested on

Tested in Unity's Device Simulator.

| Device profile | Portrait | Landscape |
|---|---|---|
| iOS Notch Device (1170 x 2532) | Pass | Dropdown clips long names (see Known issues) |
| Punch Hole Center, Android (1440 x 3088) | Pass | Dropdown clips long names |
| Tablet Large (2048 x 2732) | Pass | Pass |

## Structure

```
Assets/UI/SettingsScreen.uxml        Layout (structure)
Assets/UI/SettingsScreen.uss         Styles, including the .landscape rules
Assets/Scripts/SettingsData.cs       Settings values and saving
Assets/Scripts/SettingsController.cs Binds the UI, handles orientation and safe area
```

## Known issues

- Phone landscape: the quality dropdown clips longer option names, because the two-column layout is too narrow on phones. Planned fix: two columns on tablets only.
- The dropdown option list uses default theme sizes and is too small on phones. Planned fix: a theme style sheet on the Panel Settings.

## How it was built

AI-assisted. I set up the project, tested it on simulated devices, and fixed layout bugs by hand: flexbox sizing, label spacing and label length.