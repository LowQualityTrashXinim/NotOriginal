"""First set of rooms for the Mirage Hall, in the format of Common/Structures (see docs/STRUCTURES.md).
Rooms are meant to be replaced by ones built in game. Run from the mod root: this overwrites the files it made."""
import os
OUT = 'Assets/Structures/MirageHall'
BRICK, SLAB, SMOOTH, COLUMN, PLATFORM, TORCH = 151, 274, 479, 577, 19, 4
WALL, WALL2 = 34, 187
PACK, CHEST, GROUP, PEDESTAL, DOOR, ARRIVE = 'pack', 'chest', 'mirage', 'pedestal', 'door', 'arrive'
PLATFORM_ROW = 42 * 18
AIR = None


class Room:
    def __init__(self, w, h, floor, wall=WALL):
        self.w, self.h, self.floor = w, h, floor
        self.marks = []
        self.t = [[(BRICK, 0, 0) for _ in range(h)] for _ in range(w)]
        self.b = [[wall] * h for _ in range(w)]

    def fill(self, x, y, w, h, tile=BRICK, fx=0, fy=0):
        if tile == GROUP:
            self.marks.append(f'mirage:{x},{y},{w},{h}')
            tile = BRICK
        for i in range(x, x + w):
            for j in range(y, y + h):
                self.t[i][j] = AIR if tile is AIR else (tile, fx, fy)

    def dig(self, x, y, w, h):
        self.fill(x, y, w, h, AIR)

    def platform(self, x, y, w):
        self.fill(x, y, w, 1, PLATFORM, 0, PLATFORM_ROW)

    def mark(self, kind, x, y):
        self.marks.append(f'{kind}:{x},{y}')

    def torch(self, x, y):
        self.fill(x, y, 1, 1, TORCH, 0, 0)

    def backdrop(self, x, y, w, h, wall=WALL2):
        for i in range(x, x + w):
            for j in range(y, y + h):
                self.b[i][j] = wall

    def openings(self, left=True, right=True):
        if left: self.dig(0, self.floor - 5, 4, 5)
        if right: self.dig(self.w - 4, self.floor - 5, 4, 5)

    def pillar(self, x, top, bottom):
        """Background decoration: a smooth cap and foot, wall between."""
        self.backdrop(x, top, 2, bottom - top, 235)

    def save(self, name):
        kinds, runs, out = {}, [], ''
        letters = iter('abcdefghijklmnopqstuvwxyzABCDEFGHIJKLMNOPQSTUVWXYZ')
        for x in range(self.w):
            for y in range(self.h):
                t, b = self.t[x][y], self.b[x][y]
                s = '{N' + f'W{b}' + '}' if t is AIR else '{' + f'T{t[0]}X{t[1]}Y{t[2]}W{b}' + '}'
                if s not in kinds:
                    kinds[s] = next(letters)
                if runs and runs[-1][0] == kinds[s]:
                    runs[-1][1] += 1
                else:
                    runs.append([kinds[s], 1])
        head = ''.join(c + s for s, c in kinds.items())
        with open(f'{OUT}/{name}.txt', 'w') as f:
            f.write(f'2({self.w}x{self.h}){head}>' + ''.join(f'{c}{n}' for c, n in runs) + ''.join('|' + m for m in self.marks))


W, H, F = 72, 36, 30   # a hall: 72x36, floor at row 30, openings in rows 25 to 29 on both sides


def hall(top=5):
    r = Room(W, H, F)
    r.dig(4, top, W - 8, F - top)
    r.openings()
    for x in (14, 34, 54):
        r.pillar(x, top, F)
    return r


# ---------------------------------------------------------------- doors: three ledges, one door each. Not mirrored.
r = hall()
r.fill(50, 21, 18, 2); r.fill(50, 12, 18, 2); r.fill(66, 23, 2, 2)
r.platform(42, 25, 5); r.platform(36, 21, 6); r.platform(44, 21, 6)
r.platform(36, 16, 6); r.platform(43, 12, 7)
for x, y in ((58, 30), (58, 21), (58, 12)): r.mark(DOOR, x, y)
for x, y in ((8, 24), (28, 20), (54, 26), (54, 17), (54, 8)): r.torch(x, y)
r.save('Doors1')

r = hall()
r.fill(26, 20, 20, 2); r.fill(4, 13, 12, 2); r.fill(56, 13, 12, 2)
r.platform(18, 25, 6); r.platform(48, 25, 6); r.platform(20, 20, 6); r.platform(46, 20, 6)
r.platform(16, 16, 5); r.platform(51, 16, 5)
for x, y in ((36, 20), (9, 13), (62, 13)): r.mark(DOOR, x, y)
for x, y in ((8, 24), (36, 26), (62, 24), (36, 10), (13, 8), (58, 8)): r.torch(x, y)
r.save('Doors2')

# ---------------------------------------------------------------- floor: stretches of floor over a cellar, some of them not there
r = hall(4)
r.dig(4, 22, W - 8, 10); r.dig(0, 25 - 9, 0, 0)
r.fill(4, 32, W - 8, 4)
r.fill(0, 21, 12, 15); r.dig(0, 16, 12, 5); r.dig(0, 25, 4, 5); r.dig(4, 16, 8, 14); r.fill(4, 30, 8, 6)
r.platform(4, 25, 8); r.platform(4, 21, 8)
r.fill(0, 16, 4, 9); r.dig(0, 25, 4, 5)
r.fill(60, 21, 12, 15); r.dig(60, 16, 8, 14); r.fill(60, 30, 12, 6); r.dig(60, 25, 12, 5); r.fill(68, 4, 4, 21)
r.platform(60, 25, 8); r.platform(60, 21, 8)
r.fill(12, 21, 2, 15); r.fill(58, 21, 2, 15)
for i in range(6): r.fill(14 + i * 8, 21, 6 if i < 5 else 2, 1, GROUP); r.fill(20 + i * 8 if i < 5 else 56, 21, 2, 1)
r.platform(14, 26, 4); r.platform(54, 26, 4)
r.fill(12, 21, 2, 1, PLATFORM, 0, PLATFORM_ROW); r.fill(58, 21, 2, 1, PLATFORM, 0, PLATFORM_ROW)
r.dig(12, 22, 2, 4); r.dig(58, 22, 2, 4)
r.mark(PACK, 28, 32); r.mark(PACK, 46, 32)
for x, y in ((8, 11), (24, 12), (36, 10), (48, 12), (64, 11), (24, 28), (48, 28)): r.torch(x, y)
r.save('Floor1')

# ---------------------------------------------------------------- treasury: four chests, one of them is there
r = hall(8)
r.fill(12, 27, 12, 3); r.fill(48, 27, 12, 3); r.fill(28, 22, 16, 2)
r.platform(24, 26, 4); r.platform(44, 26, 4)
r.platform(23, 22, 5); r.platform(44, 22, 5)
for x, y in ((17, 27), (54, 27), (32, 22), (39, 22)): r.mark(CHEST, x, y)
for x, y in ((8, 24), (18, 20), (36, 16), (54, 20), (64, 24), (36, 26)): r.torch(x, y)
r.save('Treasury1')

r = hall(5)
r.platform(12, 25, 8); r.fill(20, 20, 8, 2); r.fill(44, 20, 8, 2); r.platform(52, 25, 8); r.fill(32, 15, 8, 2)
r.platform(28, 18, 4); r.platform(40, 18, 4)
for x, y in ((24, 20), (47, 20), (35, 15), (35, 30)): r.mark(CHEST, x, y)
for x, y in ((8, 24), (24, 14), (36, 9), (48, 14), (64, 24), (36, 23)): r.torch(x, y)
r.save('Treasury2')

# ---------------------------------------------------------------- pack: a fight
r = hall(7)
r.platform(12, 25, 12); r.platform(48, 25, 12); r.platform(28, 21, 16)
r.mark(PACK, 26, 30); r.mark(PACK, 46, 30)
for x, y in ((8, 24), (20, 16), (36, 13), (52, 16), (64, 24)): r.torch(x, y)
r.save('Pack1')

r = hall(7)
r.fill(22, 27, 6, 3); r.fill(44, 27, 6, 3); r.fill(33, 24, 6, 6)
r.platform(12, 23, 8); r.platform(52, 23, 8); r.platform(30, 18, 12)
r.mark(PACK, 16, 30); r.mark(PACK, 41, 30); r.mark(PACK, 60, 30)
for x, y in ((8, 24), (24, 18), (36, 13), (48, 18), (64, 24)): r.torch(x, y)
r.save('Pack2')

# ---------------------------------------------------------------- wall: three plugged tunnels to a shaft, one plug isn't there
r = hall()
r.fill(46, 5, 12, 25)
for y in (25, 16, 7): r.dig(46, y, 12, 5); r.fill(48, y, 3, 5, GROUP)
r.fill(58, 5, 2, 1); r.platform(58, 12, 4); r.platform(62, 17, 6); r.platform(58, 21, 4); r.platform(62, 25, 6)
r.platform(36, 25, 6); r.fill(40, 21, 6, 1); r.platform(32, 21, 8); r.platform(28, 17, 6); r.platform(32, 12, 8); r.fill(40, 12, 6, 1)
r.platform(36, 16, 4)
for x, y in ((8, 24), (24, 14), (43, 8), (43, 17), (43, 26), (65, 9), (65, 21)): r.torch(x, y)
r.save('Wall1')

r = hall()
r.fill(48, 5, 10, 25)
for y in (25, 16, 7): r.dig(48, y, 10, 5); r.fill(50, y, 3, 5, GROUP)
r.platform(58, 12, 5); r.platform(62, 17, 6); r.platform(58, 21, 5); r.platform(62, 25, 6)
r.fill(42, 21, 6, 1); r.fill(42, 12, 6, 1)
r.fill(12, 25, 8, 2); r.platform(20, 21, 8); r.fill(28, 17, 8, 2); r.platform(36, 21, 6); r.platform(36, 13, 6); r.platform(30, 25, 6)
for x, y in ((8, 24), (24, 12), (45, 8), (45, 17), (45, 26), (65, 9), (65, 21)): r.torch(x, y)
r.save('Wall2')

# ---------------------------------------------------------------- where you arrive: two doors out, one of them isn't
r = Room(44, H, F)
r.dig(4, 12, 36, F - 12); r.openings(left=False)
r.backdrop(20, 14, 4, F - 14, 235)
r.mark(ARRIVE, 21, 30); r.mark(DOOR, 11, 30); r.mark(DOOR, 32, 30)
for x, y in ((7, 24), (16, 19), (26, 19), (36, 24)): r.torch(x, y)
r.save('Entrance')

# ---------------------------------------------------------------- the Matriarch's
AW, AH, AF = 128, 62, 54
r = Room(AW, AH, AF)
r.dig(4, 6, AW - 8, AF - 6)
r.openings(right=False)
for x in range(14, AW - 8, 16): r.pillar(x, 6, AF)
for y, xs in ((48, (22, 46, 72, 96)), (41, (34, 58, 84)), (34, (22, 46, 72, 96)), (27, (34, 58, 84))):
    for x in xs: r.fill(x, y, 10, 1, GROUP)
r.mark(PEDESTAL, 54, AF); r.mark(PEDESTAL, 64, AF); r.mark(PEDESTAL, 74, AF); r.mark(DOOR, 112, AF)
for x in range(10, AW - 6, 12):
    for y in (12, 30, 46): r.torch(x, y)
r.save('Arena')
print(sorted(os.listdir(OUT)))
