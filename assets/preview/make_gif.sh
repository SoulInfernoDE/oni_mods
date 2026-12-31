# Usage: make_gif.sh <size> <colours> <lossy> <tolerance> <step> <fps>; the published film used: 480 180 66 12 2 10
# Needs ffmpeg, gifsicle, python3 with numpy and Pillow, and infinity.svg rendered to inf.png (rsvg-convert).
# 4, 288 and 28: first picture, length and beginning of the loop; the ranges are pictures without the Duplicant.
python3 cut.py "$1" 4 288 "$5" pictures inf.png "$4" 0-8,128-142,262-291 28
ffmpeg -v error -y -framerate "$6" -i pictures/%03d.png -vf "split[a][b];[a]palettegen=max_colors=$2:stats_mode=full[p];[b][p]paletteuse=dither=none:diff_mode=rectangle" -loop 0 raw.gif
gifsicle -O3 --lossy="$3" -o preview.gif raw.gif
