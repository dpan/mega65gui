#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."

runtimes=({linux,win,osx}-{x64,arm64})
usage() {
  echo "Usage: scripts/release.sh [runtime ...] | <major.minor> [--publish]"
  echo "Default: test and build all Avalonia targets (${runtimes[*]})."
  echo "A version prepares ZIPs and commits the version. Only --publish pushes and releases."
}
fail() { echo "$*" >&2; exit 2; }

version=
publish=false
if [[ ${1:-} == --help || ${1:-} == -h ]]; then
  usage
  exit 0
elif [[ ${1:-} =~ ^[0-9]+\.[0-9]+$ ]]; then
  version=$1
  shift
  if [[ ${1:-} == --publish ]]; then publish=true; shift; fi
  (( $# == 0 )) || fail "Versioned releases always build all targets."
  notes="publish/release-notes-$version.md"
  [[ $(git branch --show-current) == main && -z $(git status --porcelain) ]] || fail "Release from a clean main branch."
  if git rev-parse --verify --quiet "refs/tags/v$version" >/dev/null; then fail "v$version already exists."; fi
  if $publish; then
    [[ -s $notes ]] && ! grep -q '<describe changes>' "$notes" || fail "Prepare $notes before publishing."
  fi
elif (( $# )); then
  for rid in "$@"; do
    [[ $rid != *" "* && " ${runtimes[*]} " == *" $rid "* ]] || fail "Unsupported runtime '$rid'. See --help."
  done
  runtimes=("$@")
fi

dotnet=$(command -v dotnet || command -v dotnet.exe)
"$dotnet" test tests/Mega65Gui.Core.Tests -c Release -v q
archives=()
binaries=()
for rid in "${runtimes[@]}"; do
  suffix=
  if [[ $rid == win-* ]]; then suffix=.exe; fi
  stage="obj/desktop/$rid"
  target="publish/$rid/Mega65Gui$suffix"
  "$dotnet" publish src/Mega65Gui.Desktop -c Release -r "$rid" --self-contained true \
    -o "$stage" -v q ${version:+-p:Version=$version} -p:PublishSingleFile=true \
    -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none
  mkdir -p "publish/$rid"
  mv -f "$stage/Mega65Gui.Desktop$suffix" "$target"
  echo "Built $target"
  if [[ -n $version ]]; then
    archives+=("publish/Mega65Gui-$version-$rid.zip")
    binaries+=("$target")
  fi
done

if command -v sha256sum >/dev/null; then hash=(sha256sum); else hash=(shasum -a 256); fi
(
  cd publish
  shopt -s nullglob
  "${hash[@]}" {linux,osx}-*/Mega65Gui win-*/Mega65Gui.exe > SHA256SUMS
)
[[ -n $version ]] || exit 0

python3 -I - "$version" "${archives[@]}" "${binaries[@]}" <<'PY'
from pathlib import Path
import re, sys, zipfile

version = sys.argv[1]
readme = Path("packaging/README.txt").read_text(encoding="utf-8").replace("{VERSION}", version)
paths = list(map(Path, sys.argv[2:]))
n = len(paths) // 2
for archive, binary in zip(paths[:n], paths[n:]):
    with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as z:
        z.write(binary, binary.name)
        z.write("LICENSE", "LICENSE.txt")
        z.writestr("README.txt", readme)

props = Path("src/Gui.props")
props.write_text(re.sub(r"<Version>[^<]+</Version>", f"<Version>{version}</Version>", props.read_text()))
PY
(cd publish && "${hash[@]}" "${archives[@]#publish/}" > "SHA256SUMS-$version")
git diff --quiet -- src/Gui.props || git commit -q -m "Version $version" -- src/Gui.props
if ! $publish; then
  [[ -f $notes ]] || printf 'MEGA65 GUI %s\n\n<describe changes>\n' "$version" > "$notes"
  echo "Review $notes and the packages before running scripts/release.sh $version --publish"
  exit 0
fi

git push origin main
gh release create "v$version" "${archives[@]}" "publish/SHA256SUMS-$version" \
  --target main --title "MEGA65 GUI $version" --notes-file "$notes" --latest
digests=$(gh api "repos/{owner}/{repo}/releases/tags/v$version" --jq '.assets[] | "\(.digest)  \(.name)"')
while read -r sum name; do
  grep -Fxq "sha256:$sum  $name" <<< "$digests" || fail "Checksum mismatch for $name"
done < "publish/SHA256SUMS-$version"
