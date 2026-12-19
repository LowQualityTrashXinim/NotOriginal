"""Lists every texture path the C# code expects (autoloaded by class path) and reports missing ones."""
import re, glob, os, sys
root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
os.chdir(root)
need = []
# First pass: classes that set Texture themselves, so subclasses that inherit it are known too (e.g. SwordSlash).
texture_owner = set()
for f in glob.glob('**/*.cs', recursive=True):
    s = open(f).read()
    for m in re.finditer(r'public (?:abstract )?class (\w+)', s):
        nxt = re.search(r'\n\t(?:public|internal) (?:abstract )?class ', s[m.end():])
        body = s[m.end(): m.end() + nxt.start()] if nxt else s[m.end():]
        if 'override string Texture' in body:
            texture_owner.add(m.group(1))
for f in glob.glob('**/*.cs', recursive=True):
    s = open(f).read()
    # split into namespace blocks
    for nsm in re.finditer(r'namespace ([\w.]+)\s*\{', s):
        ns = nsm.group(1)
        start = nsm.end()
        nxt = re.search(r'\nnamespace ', s[start:])
        block = s[start: start + nxt.start()] if nxt else s[start:]
        classes = list(re.finditer(r'(\[AutoloadEquip\(EquipType\.(\w+)\)\]\s*)?(\[AutoloadBossHead\]\s*)?public (abstract )?class (\w+) : (\w+)', block))
        for i, m in enumerate(classes):
            equip, head, abstract, cls, base = m.group(2), m.group(3), m.group(4), m.group(5), m.group(6)
            if abstract or base in ('ModSystem', 'ModPlayer', 'Mod', 'GlobalNPC', 'GlobalItem', 'GlobalProjectile', 'ModConfig', 'ModMapLayer'):
                continue
            end = classes[i + 1].start() if i + 1 < len(classes) else len(block)
            body = block[m.end():end]
            tex = re.search(r'override string Texture\s*=>\s*"NotOriginal/([^"]+)"', body)
            if tex:
                need.append(tex.group(1))  # borrowed texture: check that path instead
                continue
            if 'override string Texture' in body or base in texture_owner:
                continue
            path = ns.replace('NotOriginal', '', 1).lstrip('.').replace('.', '/') + '/' + cls
            need.append(path)
            if equip:
                need.append(path + '_' + equip)
            if head:
                need.append(path + '_Head_Boss')
# Paths requested directly in code (ModContent.Request etc.)
for f in glob.glob('**/*.cs', recursive=True):
    need += re.findall(r'Request<\w+>\("NotOriginal/([^"]+)"', open(f).read())
need = sorted(set(need))
missing = [n for n in need if not os.path.exists(n + '.png')]
print(len(need), 'textures needed;', len(missing), 'missing')
for m in missing:
    print('  ' + m)
