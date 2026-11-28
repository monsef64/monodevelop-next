# Experimental Linux build workflow

`.github/workflows/linux-build.yml` builds the GNOME release configuration on
GitHub's Ubuntu 22.04 x86_64 runner. It runs on pushes, pull requests and manual
`workflow_dispatch`. The branch containing the workflow must be pushed to
GitHub before it can run. The manual **Run workflow** option is available only
once the workflow also exists on the default branch; then select **Actions →
Linux build → Run workflow**, and choose the branch.

On success the workflow uploads `monodevelop-linux-x86_64.tar.gz` as an Actions
artifact for 14 days. This is **not** a GitHub Release and is not published as a
prerelease. Extract it and run `./monodevelop/bin/monodevelop`. The archive is
not self-contained: it requires a compatible Mono runtime, Mono MSBuild, GTK#
2.12 and native GTK 2 libraries on the target machine.

The workflow installs F# from Mono's official `stable-focal` package repository
(the runner's Ubuntu package lacks the required v16.0 MSBuild targets). It checks
the repository signing-key fingerprint and verifies the targets exist before
attempting the build.

The workflow builds the archived project's existing `ReleaseGnome`
configuration and performs a `--help` smoke test on the packaged launcher. It
does not test the GUI, Unity integration, or debugging, and has not yet been
validated by a successful GitHub run. The old NuGet and Paket feeds and GTK#
versions may require further repair. A green build alone does not establish
Unity compatibility or mean the archive is ready to be published as a release.
