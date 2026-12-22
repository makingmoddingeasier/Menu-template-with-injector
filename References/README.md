# Local build references

Install BepInEx 5 in the game's directory, or put a local copy of `BepInEx.dll`
in this directory for compilation. You can also pass `-p:BepInExPath=...` to
`dotnet build`.

Reference DLLs are ignored by Git and excluded from the template source ZIP.
Unity and game assemblies are referenced directly from `GamePath`.
