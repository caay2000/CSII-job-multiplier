#!/usr/bin/env bash
set -euo pipefail
cmd="${1:-}"
case "$cmd" in Publish|NewVersion|Update) ;; *) echo "Usage: $0 Publish|NewVersion|Update" >&2; exit 2 ;; esac

here="$(cd "$(dirname "$0")" && pwd)"
publisher="/mnt/c/Program Files (x86)/Steam/steamapps/common/Cities Skylines II/Cities2_Data/Content/Game/.ModdingToolchain/ModPublisher/ModPublisher.exe"
stage="/mnt/c/Users/caay2/AppData/Local/Temp/JobMultiplier-publish"
[ -f "$publisher" ] || { echo "ModPublisher.exe not found (install the Modding Toolchain from the game)." >&2; exit 1; }

csv=$(grep -oP '(?<=<Version>)[^<]+' "$here/JobMultiplier.csproj")
xmlv=$(grep -oP '(?<=<ModVersion Value=")[^"]+' "$here/Properties/PublishConfiguration.xml")
[ "$csv" = "$xmlv" ] || { echo "Version mismatch: csproj $csv, PublishConfiguration $xmlv." >&2; exit 1; }
if [ "$cmd" != Publish ] && grep -q '<ModId Value="" />' "$here/Properties/PublishConfiguration.xml"; then
    echo "ModId missing in Properties/PublishConfiguration.xml (it is returned by the first Publish)." >&2; exit 1
fi

rm -rf "$stage"
mkdir -p "$stage/content" "$stage/Properties"
if [ "$cmd" != Update ]; then
    dotnet build "$here" -c Release -p:Deploy=true -p:LocalModsPath="$stage/content"
    rm -f "$stage/content/"*.pdb
    echo "Content:"; ls -R "$stage/content"
fi
cp "$here/Properties/PublishConfiguration.xml" "$stage/"
cp -r "$here/Properties/Thumbnail.png" "$here/Properties/Screenshots" "$stage/Properties/"

cd "$stage"
DOTNET_ROLL_FORWARD=Major WSLENV=DOTNET_ROLL_FORWARD \
    "$publisher" "$cmd" "$(wslpath -w "$stage/PublishConfiguration.xml")" -c "$(wslpath -w "$stage/content")" -v
