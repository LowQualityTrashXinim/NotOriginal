"""First set of rooms for the six dimensions after the Mirage Hall, in the format of Common/Structures (see docs/STRUCTURES.md).
Rooms are meant to be replaced by ones built in game. Run from the mod root: this overwrites the files it made."""
import os
AIR = None
PACK, PEDESTAL, DOOR, ARRIVE = 'pack', 'pedestal', 'door', 'arrive'
SPOT, FLOAT, GROUP = 0, 1, 2   # on the ground, in the air, a stretch of blocks: their names are in MARKS
PLATFORM, TORCH = 19, 4
# name: block, wall, second wall, platform style, torch style
THEME = {
    'Undercap': (120, 74, 80, 18, 22),
    'Belfry': (75, 20, 177, 13, 7),
    'DrownedChoir': (315, 90, 101, 45, 1),
    'EndlessArchive': (41, 17, 100, 6, 13),
    'Totality': (369, 181, 184, 28, 3),
    'BlankPage': (357, 179, 183, 29, 9),
}

MARKS = {
    'Undercap': ('', 'pod', 'cap', 190),
    'Belfry': ('brazier', 'bell', 'slab', 76),
    'DrownedChoir': ('shell', '', '', 0),
    'EndlessArchive': ('plate', 'page', 'gate', 385),
    'Totality': ('lamp', 'light', '', 0),
    'BlankPage': ('', 'seal', '', 0),
}


class Room:
    theme = 'Undercap'

    def __init__(self, w=72, h=36, floor=30, top=5):
        self.brick, self.wall, self.wall2, style, self.flame = THEME[Room.theme]
        self.step = style * 18
        self.w, self.h, self.floor, self.top = w, h, floor, top
        self.marks = []
        self.t = [[(self.brick, 0, 0) for _ in range(h)] for _ in range(w)]
        self.b = [[self.wall] * h for _ in range(w)]
        self.fill(4, top, w - 8, floor - top, AIR)
        for x in range(13, w - 8, 14):
            for i in (x, x + 1):
                for j in range(top, floor): self.b[i][j] = self.wall2

    def fill(self, x, y, w, h, tile=0, fx=0, fy=0):
        for i in range(x, x + w):
            for j in range(y, y + h):
                self.t[i][j] = AIR if tile is AIR else (tile or self.brick, fx, fy)

    def dig(self, *a): self.fill(*a, AIR)
    def steps(self, *all):
        for x, y, w in all: self.fill(x, y, w, 1, PLATFORM, 0, self.step)
    def solid(self, *all):
        for a in all: self.fill(*a)
    def group(self, *all):
        *_, name, block = MARKS[Room.theme]
        for x, y, w, h in all:
            self.fill(x, y, w, h, block)
            self.marks.append(f'{name}:{x},{y},{w},{h}')
    def mark(self, kind, *at):
        name = kind if isinstance(kind, str) else MARKS[Room.theme][kind]
        for i, (x, y) in enumerate(at):
            # The order of the lights is the way to go.
            self.marks.append(f"{name}{f' {i + 1}' if name == 'light' else ''}:{x},{y}")
    def torches(self, *at):
        if Room.theme == 'Totality': return
        for x, y in at: self.fill(x, y, 1, 1, TORCH, 0, self.flame * 22)

    def save(self, name):
        kinds, runs = {}, []
        letters = iter('abcdefghijklmnopqstuvwxyzABCDEFGHIJKLMNOPQSTUVWXYZ')
        for x in range(self.w):
            for y in range(self.h):
                t, b = self.t[x][y], self.b[x][y]
                s = '{N' + f'W{b}' + '}' if t is AIR else '{' + f'T{t[0]}X{t[1]}Y{t[2]}W{b}' + '}'
                if s not in kinds: kinds[s] = next(letters)
                if runs and runs[-1][0] == kinds[s]: runs[-1][1] += 1
                else: runs.append([kinds[s], 1])
        out = f'Assets/Structures/{Room.theme}'
        os.makedirs(out, exist_ok=True)
        with open(f'{out}/{name}.txt', 'w') as f:
            f.write(f'2({self.w}x{self.h})' + ''.join(c + s for s, c in kinds.items()) + '>' + ''.join(f'{c}{n}' for c, n in runs) + ''.join('|' + m for m in self.marks))


def entrance():
    r = Room(44, 36, 30, 12)
    r.mark(ARRIVE, (21, 30)); r.mark(DOOR, (10, 30), (33, 30))
    r.torches((7, 24), (16, 19), (27, 19), (36, 24))
    r.save('Entrance')


def arena(ledges=(), groups=(), spots=(), solid=()):
    r = Room(128, 62, 54, 6)
    r.mark(ARRIVE, (9, 54))
    r.steps(*ledges); r.solid(*solid); r.group(*groups); r.mark(SPOT, *spots)
    r.mark(PEDESTAL, (54, 54), (64, 54), (74, 54)); r.mark(DOOR, (112, 54))
    r.torches(*[(x, y) for x in range(10, 122, 12) for y in (12, 30, 45) if r.t[x][y] is AIR])
    r.save('Arena')


def cap(r, *all):
    """A mushroom cap, 5 wide."""
    r.group(*[(x, y, 5, 1) for x, y in all])


LEDGES = [(x, 48, 9) for x in (22, 47, 72, 97)] + [(x, 42, 9) for x in (34, 60, 85)] + [(x, 36, 9) for x in (22, 47, 72, 97)] + [(x, 30, 9) for x in (34, 60, 85)]

# ================================================================ Undercap: caps throw you
Room.theme = 'Undercap'
entrance()
r = Room(44, 54, 48, 5); r.mark(ARRIVE, (6, 48)); cap(r, (14, 45), (33, 25))
r.solid((22, 28, 18, 2), (4, 11, 16, 2)); r.mark(DOOR, (9, 11)); r.torches((6, 42), (30, 38), (12, 26), (30, 12), (15, 6)); r.save('Climb1')
r = Room(44, 54, 48, 5); r.mark(ARRIVE, (6, 48)); cap(r, (30, 45), (6, 29), (30, 16))
r.solid((4, 32, 14, 2), (28, 19, 12, 2), (4, 9, 14, 2)); r.mark(DOOR, (8, 9)); r.torches((6, 42), (22, 38), (36, 30), (22, 14), (36, 9)); r.save('Climb2')


def gulf(name, caps, bank):
    r = Room(84, 40, 34, 5); r.solid((4, 28, 9, 6), (71, bank, 9, 34 - bank)); r.mark(ARRIVE, (6, 28)); cap(r, *caps); r.mark(DOOR, (75, bank))
    r.torches((8, 22), (24, 14), (42, 10), (60, 14)); r.save(name)


gulf('Gulf1', ((16, 30), (28, 30), (40, 30), (52, 30), (63, 30)), 18)
gulf('Gulf2', ((16, 30), (30, 26), (44, 30), (60, 25)), 12)
r = Room(); r.mark(ARRIVE, (6, 30)); cap(r, (14, 27), (33, 27), (52, 27)); r.mark(FLOAT, (16, 9), (35, 7), (54, 11)); r.mark(DOOR, (65, 30))
r.torches((8, 22), (26, 20), (45, 20), (62, 22)); r.save('Pods1')
r = Room(72, 44, 38, 5); r.mark(ARRIVE, (6, 38)); r.solid((26, 24, 18, 2)); cap(r, (14, 35), (32, 21), (54, 35))
r.mark(FLOAT, (8, 17), (34, 7), (62, 17), (35, 32)); r.mark(DOOR, (66, 38)); r.torches((8, 30), (24, 14), (46, 14), (62, 30)); r.save('Pods2')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); cap(r, (18, 27), (47, 27)); r.steps((28, 21, 14)); r.mark(PACK, (30, 30), (42, 30), (58, 30)); r.mark(DOOR, (65, 30))
r.torches((8, 22), (24, 14), (45, 14), (62, 22)); r.save('Pack1')
arena(groups=[(x, 51, 5, 1) for x in (18, 42, 82, 104)] + [(x, 40, 5, 1) for x in (30, 62, 94)])

# ================================================================ Belfry: out of the bell's sight at every toll
Room.theme = 'Belfry'
entrance()
r = Room(100, 36, 30, 5); r.mark(ARRIVE, (6, 30)); r.mark(FLOAT, (50, 8)); r.mark(DOOR, (93, 30))
r.solid((14, 25, 7, 1), (30, 24, 7, 1), (45, 23, 11, 1), (64, 24, 7, 1), (80, 25, 7, 1)); r.torches((8, 24), (24, 18), (40, 16), (60, 16), (76, 18), (92, 24)); r.save('March1')
r = Room(100, 36, 30, 5); r.mark(ARRIVE, (6, 30)); r.mark(FLOAT, (50, 9)); r.mark(DOOR, (93, 30))
r.solid((18, 27, 3, 3), (33, 26, 3, 4), (47, 24, 8, 1), (64, 26, 3, 4), (79, 27, 3, 3)); r.torches((8, 24), (26, 18), (40, 16), (60, 16), (74, 18), (92, 24)); r.save('March2')
r = Room(44, 60, 54, 5); r.mark(ARRIVE, (6, 54)); r.mark(FLOAT, (22, 8)); r.solid((26, 48, 14, 1), (4, 42, 14, 1), (26, 36, 14, 1), (4, 30, 14, 1), (26, 24, 14, 1), (4, 18, 10, 1), (10, 13, 4, 1))
r.steps(*[(18, y, 8) for y in (48, 42, 36, 30, 24)]); r.steps((14, 18, 5)); r.mark(DOOR, (8, 18)); r.torches((6, 50), (38, 44), (6, 38), (38, 32), (6, 26), (38, 18)); r.save('Tower1')
r = Room(); r.mark(ARRIVE, (6, 30)); r.mark(FLOAT, (36, 8)); r.solid((14, 25, 6, 1), (52, 25, 6, 1), (33, 24, 7, 1), (24, 20, 3, 1), (45, 20, 3, 1))
r.mark(SPOT, (22, 30), (29, 30), (43, 30), (49, 30)); r.mark(DOOR, (65, 30)); r.torches((8, 22), (22, 14), (50, 14), (62, 22)); r.save('Hush1')
r = Room(); r.mark(ARRIVE, (6, 30)); r.mark(FLOAT, (36, 8)); r.solid((10, 21, 12, 1), (50, 21, 12, 1), (14, 17, 4, 1), (54, 17, 4, 1), (30, 26, 3, 4), (39, 26, 3, 4)); r.steps((22, 25, 5), (45, 25, 5), (22, 21, 3), (47, 21, 3))
r.mark(SPOT, (18, 21), (53, 21), (36, 30), (26, 30)); r.mark(DOOR, (65, 30)); r.torches((8, 16), (22, 14), (50, 14), (63, 16)); r.save('Hush2')
r = Room(); r.mark(ARRIVE, (6, 30)); r.mark(FLOAT, (36, 8)); r.solid((14, 25, 8, 1), (50, 25, 8, 1), (32, 24, 8, 1)); r.mark(PACK, (26, 30), (46, 30)); r.mark(DOOR, (65, 30))
r.torches((8, 22), (22, 14), (50, 14), (62, 22)); r.save('Pack1')
arena(groups=[(x, 49, 7, 1) for x in (14, 34, 54, 74, 94, 112)] + [(x, 38, 7, 1) for x in (24, 44, 64, 84, 104)], ledges=[(x, 43, 7) for x in (24, 44, 64, 84, 104)])

# ================================================================ Drowned Choir: sing it back
Room.theme = 'DrownedChoir'
entrance()
r = Room(top=9); r.mark(ARRIVE, (6, 30)); r.mark(SPOT, (16, 30), (28, 30), (41, 30), (54, 30)); r.mark(DOOR, (64, 30)); r.torches((9, 22), (22, 17), (35, 15), (48, 17), (61, 22)); r.save('Verse1')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.solid((22, 24, 9, 2), (41, 24, 9, 2)); r.steps((17, 26, 5), (50, 26, 5)); r.mark(SPOT, (14, 30), (26, 24), (45, 24), (57, 30)); r.mark(DOOR, (65, 30))
r.torches((9, 22), (26, 15), (45, 15), (62, 22)); r.save('Verse2')
r = Room(top=6); r.mark(ARRIVE, (6, 30)); r.solid((30, 21, 12, 2)); r.steps((22, 25, 8), (42, 25, 8)); r.mark(SPOT, (18, 30), (32, 21), (39, 21), (54, 30)); r.mark(DOOR, (65, 30)); r.torches((9, 22), (22, 15), (36, 12), (50, 15), (62, 22)); r.save('Round1')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.steps((14, 25, 10), (48, 25, 10), (30, 21, 12)); r.mark(SPOT, (12, 30), (24, 30), (36, 30), (48, 30), (60, 30)); r.mark(PACK, (30, 30), (54, 30)); r.mark(DOOR, (66, 30))
r.torches((9, 22), (22, 15), (36, 12), (50, 15), (62, 22)); r.save('Undertow1')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.steps((12, 25, 12), (48, 25, 12), (28, 21, 16)); r.mark(PACK, (28, 30), (44, 30), (58, 30)); r.mark(DOOR, (65, 30)); r.torches((9, 20), (26, 14), (45, 14), (62, 20)); r.save('Pack1')
arena(ledges=LEDGES, spots=((20, 54), (40, 54), (69, 54), (88, 54), (106, 54)))

# ================================================================ Endless Archive: your echo, 3 seconds behind
Room.theme = 'EndlessArchive'
entrance()
r = Room(top=9); r.mark(ARRIVE, (6, 30)); r.mark(SPOT, (24, 30), (46, 30)); r.steps((28, 25, 15)); r.mark(DOOR, (65, 30)); r.torches((9, 22), (24, 16), (46, 16), (62, 22)); r.save('Plates1')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.solid((14, 23, 10, 2), (46, 23, 10, 2)); r.steps((24, 26, 6), (40, 26, 6)); r.mark(SPOT, (18, 23), (51, 23)); r.mark(DOOR, (65, 30)); r.torches((9, 20), (30, 15), (40, 15), (62, 20)); r.save('Plates2')
r = Room(76, 36, 30, 21); r.mark(ARRIVE, (6, 30)); r.mark(SPOT, (14, 30)); r.group((34, 21, 2, 9)); r.mark(DOOR, (68, 30)); r.mark(PACK, (52, 30)); r.torches((9, 24), (24, 24), (44, 24), (60, 24)); r.save('Gate1')
r = Room(100, 36, 30, 21); r.mark(ARRIVE, (6, 30)); r.mark(SPOT, (12, 30), (48, 30)); r.group((32, 21, 2, 9), (68, 21, 2, 9)); r.mark(DOOR, (92, 30)); r.torches((9, 24), (22, 24), (40, 24), (58, 24), (80, 24)); r.save('Gate2')
# pages: three storeys of dead ends off one shaft
r = Room(72, 40, 34, 5); r.solid((4, 13, 28, 2), (40, 13, 28, 2), (4, 24, 28, 2), (40, 24, 28, 2)); r.steps((32, 24, 8), (32, 13, 8), (33, 29, 6), (33, 18, 6))
r.mark(ARRIVE, (35, 34)); r.mark(FLOAT, (8, 10), (63, 10), (8, 21), (63, 21), (8, 31)); r.mark(DOOR, (62, 34)); r.torches((20, 8), (52, 8), (20, 18), (52, 18), (20, 29), (52, 29)); r.save('Pages1')
r = Room(72, 40, 34, 5); r.solid((12, 24, 56, 2), (4, 14, 56, 2)); r.steps((4, 24, 8), (60, 14, 8), (5, 29, 6), (61, 19, 6))
r.mark(ARRIVE, (36, 34)); r.mark(FLOAT, (64, 31), (36, 21), (7, 11), (62, 10), (12, 21), (20, 31)); r.mark(DOOR, (54, 34)); r.torches((24, 9), (48, 9), (24, 18), (48, 18), (24, 29), (48, 29)); r.save('Pages2')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.steps((12, 25, 12), (48, 25, 12), (28, 21, 16)); r.mark(PACK, (28, 30), (44, 30), (58, 30)); r.mark(DOOR, (65, 30)); r.torches((9, 20), (26, 14), (45, 14), (62, 20)); r.save('Pack1')
arena(ledges=LEDGES)

# ================================================================ Totality: only light is safe
Room.theme = 'Totality'
entrance()
r = Room(96, 36, 30, 5); r.mark(ARRIVE, (6, 30)); r.solid((24, 26, 8, 4), (38, 22, 10, 8), (54, 26, 8, 4)); r.steps((32, 25, 6), (48, 25, 6)); r.mark(DOOR, (89, 30))
r.mark(FLOAT, (8, 27), (20, 27), (28, 22), (43, 18), (58, 22), (68, 27), (88, 27)); r.save('Procession1')
r = Room(100, 42, 36, 5); r.mark(ARRIVE, (6, 36)); r.solid((16, 31, 10, 5), (28, 26, 10, 1), (42, 21, 16, 1), (62, 26, 10, 1), (74, 31, 10, 5)); r.steps((38, 23, 4), (58, 23, 4)); r.mark(DOOR, (93, 36))
r.mark(FLOAT, (8, 33), (14, 32), (21, 27), (32, 22), (42, 18), (57, 18), (67, 22), (79, 27), (86, 32), (92, 33)); r.save('Procession2')
r = Room(top=6); r.mark(ARRIVE, (6, 30)); r.steps((22, 25, 8), (42, 25, 8)); r.solid((30, 21, 12, 2)); r.mark(SPOT, (16, 30), (36, 21), (36, 30), (56, 30)); r.mark(DOOR, (65, 30)); r.save('Lamps1')
r = Room(92, 40, 34, 6); r.mark(ARRIVE, (45, 34)); r.solid((10, 24, 12, 2), (70, 24, 12, 2)); r.steps((22, 28, 8), (62, 28, 8)); r.mark(SPOT, (14, 24), (18, 34), (32, 34), (59, 34), (74, 34), (78, 24)); r.mark(DOOR, (50, 34)); r.save('Lamps2')
r = Room(100, 36, 30, 8); r.mark(ARRIVE, (6, 30)); r.mark(FLOAT, *[(x, 27) for x in range(20, 92, 12)]); r.mark(DOOR, (93, 30)); r.solid((36, 27, 4, 3), (60, 27, 4, 3)); r.save('Crossing1')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.steps((14, 25, 10), (48, 25, 10)); r.mark(PACK, (28, 30), (48, 30)); r.mark(DOOR, (65, 30)); r.save('Pack1')
arena(ledges=LEDGES, spots=((16, 54), (40, 54), (69, 54), (88, 54), (108, 54)))

# ================================================================ Blank Page: three pins make a map
Room.theme = 'BlankPage'
entrance()
r = Room(); r.mark(ARRIVE, (6, 30)); r.solid((14, 23, 10, 1), (48, 23, 10, 1), (30, 16, 12, 1)); r.steps((24, 26, 6), (42, 26, 6), (24, 20, 6), (42, 20, 6))
r.mark(DOOR, (22, 30), (52, 30), (66, 30), (19, 23), (53, 23), (36, 16)); r.torches((9, 16), (62, 16)); r.save('Survey1')
r = Room(); r.mark(ARRIVE, (36, 30)); r.solid((4, 24, 14, 1), (54, 24, 14, 1), (28, 20, 16, 1)); r.steps((18, 26, 6), (48, 26, 6), (22, 22, 6), (44, 22, 6))
r.mark(DOOR, (10, 30), (60, 30), (9, 24), (62, 24), (32, 20), (40, 20)); r.torches((9, 14), (62, 14)); r.save('Survey2')
r = Room(80, 38, 32, 5); r.mark(ARRIVE, (6, 32)); r.steps((14, 27, 14), (50, 27, 14), (32, 22, 16), (14, 17, 14), (50, 17, 14)); r.mark(FLOAT, (20, 23), (57, 23), (40, 17), (18, 13), (60, 13), (40, 28), (68, 28)); r.mark(DOOR, (73, 32)); r.torches((9, 10), (70, 10)); r.save('Seals1')
r = Room(80, 38, 32, 5); r.mark(ARRIVE, (6, 32)); r.steps((14, 27, 12), (54, 27, 12), (30, 23, 20), (14, 18, 12), (54, 18, 12)); r.mark(DOOR, (73, 32)); r.torches((9, 10), (40, 9), (70, 10)); r.save('Drift1')
r = Room(top=7); r.mark(ARRIVE, (6, 30)); r.steps((12, 25, 12), (48, 25, 12), (28, 21, 16)); r.mark(PACK, (30, 30), (52, 30)); r.mark(DOOR, (65, 30)); r.torches((9, 16), (62, 16)); r.save('Pack1')
arena(ledges=LEDGES)
print(sum(len(os.listdir(f'Assets/Structures/{t}')) for t in THEME), 'rooms')
