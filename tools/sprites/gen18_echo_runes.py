"""Sigil sprites for the 150 runes in Content/Items/Runes/Echoes (v0.22), from tools/sprites/runes2.json.
Same tablets as gen16 (shape and colour by tier); the sigil and its tint come from what the rune does. Run from the mod root."""
import json, os, re, sys
from PIL import Image
sys.path.insert(0, os.path.dirname(__file__))
from gen16_runes import rune  # noqa: E402

KIND = {'attack': 'arrow', 'burst3': 'arrow', 'fan': 'spike', 'hit': 'bolt', 'burst': 'sun', 'sky': 'star', 'kill': 'skull',
        'hurt': 'shield', 'crit': 'eye', 'debuff': 'drop', 'heal': 'heart', 'gold': 'key', 'lowlife': 'heart', 'still': 'tower',
        'move': 'boot', 'firsthit': 'blade', 'healthy': 'blade', 'speed': 'clock', 'night': 'moon', 'hurtdef': 'shield',
        'mark': 'ring', 'markburst': 'ring', 'markkill': 'ring'}
# (words in the tooltip, icon or None, tint); first match wins.
WORDS = [
    (('bee', 'hornet', 'wasp', 'bat'), 'wing', 'brass'), (('leaf', 'seed', 'spore', 'thorn', 'pine', 'chlorophyte', 'pod', 'nettle'), 'leaf', 'leaf'),
    (('star', 'stardust'), 'star', 'star'), (('skull', 'bone', 'crossbone', 'soul'), 'skull', 'bone'),
    (('water', 'bubble', 'wave', 'jet', 'typhoon', 'shark'), 'drop', 'water'), (('laser', 'beam', 'ray', 'pulse'), 'line', 'light'),
    (('boomerang', 'disc', 'wheel', 'crescent'), 'ring', 'steel'), (('frost', 'ice', 'snow', 'icicle', 'frozen', 'cold'), 'snow', 'ice'),
    (('flame', 'fire', 'ember', 'inferno', 'flare', 'pumpkin', 'meteor', 'blaze', 'spark', 'phoenix', 'searing'), 'flame', 'fire'),
    (('crystal', 'amethyst', 'sapphire', 'ruby', 'diamond', 'onyx', 'shard', 'rainbow'), 'gem', 'petal'),
    (('tornado', 'cyclone'), 'swirl', 'sand'), (('lightning', 'static', 'electro', 'magnet', 'crackling'), 'bolt', 'electric'),
    (('venom', 'poison', 'toxic', 'cursed', 'ichor'), 'drop', 'spore'), (('blood', 'bleed', 'heal', 'life'), 'heart', 'blood'),
    (('shadow', 'gloom', 'night', 'dark', 'void', 'grave', 'haunted'), None, 'void'), (('holy', 'light', 'glint', 'enchanted'), None, 'holy'),
    (('sand',), None, 'sand'), (('rocket', 'grenade', 'mine', 'nail', 'firework', 'bullet', 'pellet', 'buckshot', 'round', 'ball'), None, 'brass'),
    (('lunar', 'moon', 'ufo'), 'moon', 'lunar'), (('cat', 'ornament', 'banana'), None, 'music'), (('coin',), 'key', 'brass'),
]
TIER_TINT = {1: 'steel', 2: 'earth', 3: 'ink', 4: 'leaf', 5: 'star'}

data = json.load(open('tools/sprites/runes2.json'))
D = 'Content/Items/Runes/Echoes/'
ims = []
for r in data:
    icon, tint = KIND.get(r['kind'], 'orb'), TIER_TINT[r['tier']]
    t = re.sub(r'\b(to )?fires? (a |an |three )?', ' ', r['tip'].lower())  # the verb, not the element
    for words, ic, ti in WORDS:
        if any(re.search(r'\b' + w, t) for w in words):
            icon, tint = ic or icon, ti
            break
    im = rune(r['tier'], icon, tint)
    im.save(D + r['cls'] + '.png')
    ims.append(im)
cols = 25
prev = Image.new('RGBA', (cols * 28, (len(ims) + cols - 1) // cols * 28), (34, 32, 44, 255))
for i, im in enumerate(ims):
    prev.alpha_composite(im, (i % cols * 28 + 1, i // cols * 28 + 1))
prev.resize((prev.width * 2, prev.height * 2), Image.NEAREST).save('/tmp/gen18.png')
