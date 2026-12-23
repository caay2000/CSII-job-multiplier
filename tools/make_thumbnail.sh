#!/bin/bash
set -e
if [ $# -ne 1 ]; then echo "usage: $0 <output folder>" >&2; exit 2; fi
OUT="$1"; T="$(mktemp -d)"
trap 'rm -rf "$T"' EXIT
F=/mnt/c/Windows/Fonts/segoeui.ttf
FB=/mnt/c/Windows/Fonts/seguibl.ttf
ICON="$(dirname "$0")/thumbnail-icon.svg"
convert -background none -density 828 "$ICON" -resize 276x276 "$T/icon.png"
convert -size 512x512 gradient:"#1b3247-#0b1520" "$T/icon.png" -geometry +118+22 -composite \
  -gravity north -font $F -pointsize 34 -kerning 9 -fill "#4cc9f0" -annotate +0+330 "JOB" \
  -font $FB -pointsize 88 -kerning 0 -fill white -annotate +0+368 "Multiplier" -depth 8 "$OUT/Thumbnail.png"
