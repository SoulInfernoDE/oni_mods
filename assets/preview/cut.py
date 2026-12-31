# Cuts the filmed take src/s_NNNN.jpg (960x960) into the loop: frozen background, only the worker, hatches and windows move.
# Usage: cut.py <size> <first picture> <pictures of one loop> <step> <output folder> <infinity sign png> <tolerance> <empty ranges a-b,c-d> <picture to begin with>
import sys, os, numpy as np
from PIL import Image, ImageFilter, ImageDraw
SIZE, FIRST, LOOP, STEP, OUT, LOGO, TOL = int(sys.argv[1]), int(sys.argv[2]), int(sys.argv[3]), float(sys.argv[4]), sys.argv[5], sys.argv[6], float(sys.argv[7])
START = int(sys.argv[9])
EMPTY = [tuple(map(int, r.split('-'))) for r in sys.argv[8].split(',')]
LEFT, TOP, P = 9.9, 6.75, SIZE / 5.2  # the camera: left and upper edge in tiles, pixels per tile


def picture(i):
    return np.asarray(Image.open(f'src/s_{i:04d}.jpg').convert('RGB').resize((SIZE, SIZE), Image.LANCZOS)).astype(np.float32)


def rect(x0, x1, y1, y0):
    return [int(round(v)) for v in ((x0 - LEFT) * P, (TOP - y1) * P, (x1 - LEFT) * P, (TOP - y0) * P)]


def components(a):
    """Connected areas of a boolean picture, as lists of points."""
    seen, found = np.zeros_like(a), []
    h, w = a.shape
    for sy, sx in zip(*np.nonzero(a)):
        if seen[sy, sx]:
            continue
        stack, points = [(sy, sx)], []
        seen[sy, sx] = True
        while stack:
            y, x = stack.pop()
            points.append((y, x))
            for yy, xx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                if 0 <= yy < h and 0 <= xx < w and a[yy, xx] and not seen[yy, xx]:
                    seen[yy, xx] = True
                    stack.append((yy, xx))
        found.append(points)
    return found


plate = np.median(np.stack([picture(i) for a, b in EMPTY for i in range(a, b, 3)]), 0)
live = np.zeros((SIZE, SIZE), bool)
for x0, y0, x1, y1 in (rect(12.09, 12.97, 2.92, 2.09), rect(13.06, 13.95, 3.89, 2.09), rect(12.0, 13.04, 4.30, 3.70), rect(13.0, 14.06, 5.30, 4.70)):  # windows, hatches
    live[y0:y1, x0:x1] = True
os.makedirs(OUT, exist_ok=True)
for f in os.listdir(OUT):
    os.remove(f'{OUT}/{f}')
logo = Image.open(LOGO).convert('RGBA')
w = int(SIZE * 0.45)
logo = logo.resize((w, int(w * logo.height / logo.width)), Image.LANCZOS)
n, Q, pictures = 0, 4, []
floor = (TOP - 2.45) * P / Q  # what lies completely below this line is dust on the floor
while round(n * STEP) < LOOP:
    f = picture(FIRST + (START - FIRST + round(n * STEP)) % LOOP)
    m = Image.fromarray((np.abs(f - plate).max(2) > 26).astype(np.uint8) * 255).filter(ImageFilter.MedianFilter(3)).filter(ImageFilter.MaxFilter(7)).filter(ImageFilter.MinFilter(5))
    small = np.asarray(m.resize((SIZE // Q, SIZE // Q), Image.BOX)) > 60
    keep = np.zeros_like(small)
    parts = components(small)
    big = max(map(len, parts), default=0)
    for points in parts:
        if len(points) < 14 or (len(points) < big and min(y for y, _ in points) > floor):
            continue
        for y, x in points:
            keep[y, x] = True
    near = np.asarray(Image.fromarray(keep.astype(np.uint8) * 255).resize((SIZE, SIZE)).filter(ImageFilter.MaxFilter(9))) > 0
    m = Image.fromarray((np.asarray(m) * near).astype(np.uint8))
    flood = Image.new('L', (SIZE + 2, SIZE + 2), 0)  # closes holes inside the worker
    flood.paste(m, (1, 1))
    ImageDraw.floodfill(flood, (0, 0), 128)
    mask = (np.asarray(flood)[1:-1, 1:-1] != 128) | live
    soft = np.asarray(Image.fromarray(mask.astype(np.uint8) * 255).filter(ImageFilter.GaussianBlur(0.8 * SIZE / 480))).astype(np.float32)[..., None] / 255
    out = plate * (1 - soft) + f * soft
    pictures.append(out)
    n += 1
# Leaves out changes nobody sees. The second round goes on from the end of the first, so the loop closes without a jump.
still = pictures[0].copy()
limit = np.where(live, TOL * 0.6, TOL)
for turn in range(2):
    for i, out in enumerate(pictures):
        still = np.where((np.abs(out - still).max(2) < limit)[..., None], still, out)
        if turn:
            g = Image.fromarray(np.clip(still, 0, 255).astype(np.uint8))
            g.paste(logo, (int(SIZE * 0.03), int(SIZE * 0.045)), logo)
            g.save(f'{OUT}/{i:03d}.png')
print(n, 'pictures')
