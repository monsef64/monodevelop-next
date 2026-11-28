#!/usr/bin/env bash
# Package an already-built Linux tree. This does not bundle Mono or GTK#.
set -euo pipefail

if [[ $# -ne 1 ]]; then
  echo "Usage: $0 OUTPUT.tar.gz" >&2
  exit 2
fi

repo_root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
build="$repo_root/main/build"
output=$1

for file in "$build/bin/MonoDevelop.exe" "$build/bin/MonoDevelop.Ide.dll" "$build/bin/MonoDevelop.Core.dll"; do
  if [[ ! -f "$file" ]]; then
    echo "Missing build output: $file" >&2
    exit 1
  fi
done
if [[ ! -d "$build/AddIns" ]]; then
  echo "Missing build output: $build/AddIns" >&2
  exit 1
fi

stage=$(mktemp -d)
trap 'rm -rf "$stage"' EXIT
root="$stage/monodevelop"
app="$root/lib/monodevelop"
mkdir -p "$root/bin" "$app"
cp -a "$build/bin" "$build/AddIns" "$app/"
for dir in data lib locale; do
  if [[ -d "$build/$dir" ]]; then
    cp -a "$build/$dir" "$app/"
  fi
done

# The development addins file also searches the source checkout's local-config;
# a distributable must not load arbitrary addins from outside its own directory.
cat > "$app/bin/MonoDevelop.exe.addins" <<'ADDINS'
<Addins>
  <Directory include-subdirs="true">../AddIns</Directory>
</Addins>
ADDINS

cat > "$root/bin/monodevelop" <<'LAUNCHER'
#!/usr/bin/env bash
set -euo pipefail
root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
app="$root/lib/monodevelop"
export UBUNTU_MENUPROXY=0
export LIBOVERLAY_SCROLLBAR=0
export OXYGEN_DISABLE_INNER_SHADOWS_HACK=1
export MONODEVELOP_LOCALE_PATH="$app/locale"
export LD_LIBRARY_PATH="$app/bin${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
exec mono "$app/bin/MonoDevelop.exe" "$@"
LAUNCHER
chmod +x "$root/bin/monodevelop"
cp "$repo_root/main/COPYING" "$root/COPYING"
cat > "$root/README.txt" <<'README'
MonoDevelop Linux x86_64 experimental build

This is not a self-contained installer. Install a compatible Mono runtime,
Mono MSBuild, GTK# 2.12 and GTK 2 native libraries on your Linux system first.
Extract the archive and start it with: ./monodevelop/bin/monodevelop

The build and Unity support are experimental. A successful --help smoke test
only checks the managed entry point; it does not verify the GUI, Unity project
loading, code completion, or debugging.
README
mkdir -p "$(dirname "$output")"
tar -C "$stage" -czf "$output" monodevelop
