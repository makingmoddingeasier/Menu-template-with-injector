# F external injector

Start the game, then run F.Injector.exe from the extracted folder. Choose the
running Gorilla Tag process and this build's F.dll, then click Inject F.
Use Reload F to unload the current menu and load the selected build, or Unload
to remove it. Left Alt opens the desktop menu after a successful load.

The app loads the payload bytes through the running Mono runtime. It does not
install a bridge, copy DLLs into the game, or require a restart for setup.
This F build still requires your existing BepInEx 5 environment to be running:
its dispatcher performs Unity object creation and cleanup on the main thread.
The app does not install BepInEx. The target must be the managed, 64-bit build.

Keep Payload and the .NET runtime files beside F.Injector.exe. The app requires
the .NET 11 Windows Desktop runtime. F.dll remains beside this app. Runtime
acknowledgements are small status files under %LOCALAPPDATA%/FMenu/Runtime,
outside the game directory. No arbitrary process names or entry methods are
accepted by the app.

The Mono injector component is derived from warbler/SharpMonoInjector, pinned
at 73566c1be1e8e1bb25ab60683557958368b2cd47, under its MIT license:
https://github.com/warbler/SharpMonoInjector
See ThirdParty/SharpMonoInjector/UPSTREAM.md for local adaptations and LICENSE.
No obfuscation, protection bypass, or anti-cheat changes are included.

Build with .\Export.ps1 -WithInjector from the project root. The old -WithLoader
switch is an alias for this build only. The --self-test OUTPUT mode checks
metadata, status framing, non-game target rejection, native calls inside its
own process, and an off-screen UI render. It never injects a game during tests.
Live Mono/game injection still requires a real game test.

Mono retains loaded assemblies until the process exits, so repeated reloads
can accumulate memory. A timed-out native call has an uncertain outcome; the
app blocks additional actions for that process until it is restarted.