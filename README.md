# Mobile-Game-Dev

Repository for mobile game development module project, DriftWake.

## Android Keystore

- **Keystore file:** `zenrun-release.keystore`
- **Location:** Stored outside the project directory.
- **Alias:** `zenrun`
- **Validity:** 50 years

The keystore is stored separately from the project directory. Passwords are stored securely in a password manager and are not included in this repository.

An encrypted backup of the keystore is also maintained in a separate location.

**Security:** The keystore and its passwords must never be committed to the repository.

## Build Instructions

### Android Release Build

1. Open the project in Unity.
2. Open **File → Build Profiles**.
3. Select the Android Release build profile.
4. Confirm that Android is the selected platform.
5. Check that the package name and application version are correct.
6. Ensure the release keystore is selected.
7. Click **Build**.
8. Save the generated APK in the `releases/` directory.

### Installing the APK

The APK can be installed on a connected Android device using Android Debug Bridge (ADB).

Example command:

```bash
adb install releases/Driftwake-x.x.x.apk
```

### Development Build

For testing purposes, use the Android Development Build profile instead of the release profile.

## Repository Structure

The repository uses a branch-based development workflow:

- **Main:** Contains stable code intended for production releases.
- **Develop:** Used to combine and test new features before merging them into the main branch.
- **Feature branches:** Used for individual features and changes. Branches should have clear names describing the work being completed.

## Release Artefacts

Final Android release APKs are stored in the `releases/` directory.

Example:

```text
releases/
└── ZenRun-0.1.0.apk
```

## Development Environment

- **Engine:** Unity 6000.3.10f.1
- **Platform:** Android
- **Architecture:** ARM64
- **Scripting backend:** IL2CPP
- **Test device:** Samsung Galaxy A05s

