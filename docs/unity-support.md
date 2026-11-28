# Unity integration (work in progress)

The first target is Unity 2018.1 on Linux. This repository does **not** yet
provide full Unity integration or a Unity debugger, and compatibility has not
been verified against a Unity installation. The Unity-specific add-in shipped
with old Unity releases is not present in this checkout.

## Opening scripts with project context

When MonoDevelop is asked to open a single existing C# file under a Unity
project's `Assets` directory, and no workspace is open or loading, it looks
for a previously generated solution in the project root. A Unity project is
identified by `ProjectSettings/ProjectVersion.txt`. The solution named after
the project directory is preferred; otherwise, a single root-level `.sln` is
used. If there are multiple differently named solutions, none is opened
automatically. An existing workspace is never replaced by this feature.

This feature does not generate the solution or guarantee that its references
can be resolved. Generate the project files using your Unity editor first, and
configure MonoDevelop as the external script editor. If no solution is found,
the script opens on its own as before. Opening the generated solution manually
is also possible.

## Still needed

- Test solution/project loading and C# completion against real Unity 2018.1
  projects and their installed reference assemblies, then other Unity versions.
- Handle Unity's project-file regeneration and additional source locations.
- Implement and test Unity Editor/player debugger discovery, attachment,
  breakpoints, stepping, and domain reload behavior.
- Verify Linux installation, external-editor invocation, and line navigation.
- Test newer Unity versions and other platforms separately; compatibility cannot
  be inferred from the 2018.1 target.
