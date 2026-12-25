# CityLife — Android-ready Unity prototype

This project packages the CityLife source scripts as a Unity project and includes a cloud-build preparation hook.

## What is included

- Procedurally generated low-poly city blocks, roads and buildings
- Third-person player movement and mobile touch controls
- Three driveable prototype vehicles
- Basic pedestrian and traffic loops
- Three simple missions, a mini-map, menu and saved cash/mission progress
- Android APK build script and Unity Build Automation pre-export hook

## Important limitations

This is a playable prototype, not a finished GTA-scale game. The city and characters are made from Unity primitive shapes; there are no detailed 3D character models, voice acting, licensed music, large story campaign, multiplayer, or real-world city assets. The scripts have not been run in the Unity Editor in this environment, so a Unity build and device test are still required.

## Unity version

Open with Unity `6000.6.12f1` (Unity 6.7 LTS). Install Android Build Support if building locally.

## Build locally (on a computer)

1. Open this folder in Unity Hub.
2. Wait for Unity to import the project.
3. Select **City Life → Prepare Android Build** once.
4. Select **City Life → Build APK**.
5. The APK is written to `Builds/CityLife.apk`.

## Build in Unity Build Automation (cloud)

1. Push the entire project folder (including `Assets`, `Packages`, and `ProjectSettings`) to a GitHub repository.
2. In Unity Dashboard, connect the repository to a new Build Automation configuration.
3. Set the target platform to **Android** and choose Unity `6000.6.12f1`.
4. In the Android target's **Advanced settings**, set **Pre-export Method** to `Builder.PreExport`.
5. Use the project's enabled scenes / Build Settings scene list. The pre-export hook creates `Assets/Main.unity` if needed and enables it for the build.
6. Select APK output if the configuration exposes an APK/AAB choice, then start a build.
7. Download the build artifact only after the cloud build reports success.

Unity Build Automation has a shared free usage allowance, but build minutes, concurrency and storage are usage-metered. Check the organisation's allowance and cost page before starting a build; do not enable paid usage unless you understand the cost.

## Mobile controls

- Left-side touch: movement joystick
- Right-side drag: rotate camera
- Jump: jump
- Run: sprint
- Enter: enter/exit nearby vehicle
- Gas / Brake / HB: vehicle controls

Keyboard controls for testing: WASD, Shift, Space and E.
