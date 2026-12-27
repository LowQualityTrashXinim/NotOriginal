"""Breaks tooltip lines that are too wide for the screen, at a full stop, comma or bracket where it can. Run from the mod root:
python tools/wrap_tooltips.py. Safe to run again: lines that fit are left alone. A line that goes on in the middle of a sentence is
indented by 4 spaces, so it doesn't look like a new effect. Text that code puts something in front of is wrapped by TextWrap.cs instead."""
import os, re, sys
sys.path.insert(0, os.path.dirname(__file__))
import hjson
import loc_edit as L

TRIGGER, WIDTH, PAD = 76, 72, '    '
WEAK = set('a an the of to by in for at with from your its is are every and or per max than each you it that when while as if on up'.split())
KEEP = set('reduction damage tiles life defense enemies enemy chance speed strike weapon'.split())
# Shorter ways to say the same thing.
TRIM = [(', shared by everything that blocks)', ', shared by all blocks)'), (', shared by everything that does this)', ', shared by all last stands)')]


def cost(before, after, depth):
    """How bad it is to break here."""
    w = before.split(' ')[-1]
    if w[-1:] in '.;!?': return 0
    c = .04 if w[-1:] == ':' else .05 if w[-1:] == ',' else .06 if after.startswith('(') and not depth else .16 if after.split(' ')[0] in ('and', 'or', 'that', 'which', 'to', 'for', 'within', 'if', 'when', 'while', 'then', 'dealing') else .4
    if after.split(' ')[0].strip(',.;)') in KEEP: c += .4
    if w.lower() in WEAK or re.search(r'[\d%]$', w): c += .6
    return c + (.25 if depth else 0)


def wrap(line):
    if len(line) <= TRIGGER: return [line]
    mark = line.startswith(('[+]', '[-]'))
    words = line.split(' ')
    n = len(words)
    best, back = [0.] + [1e9] * n, [0] * (n + 1)
    depth, depths = 0, []
    for w in words:
        depth += w.count('(') - w.count(')')
        depths.append(depth)
    for j in range(1, n + 1):
        for i in range(j):
            text = ' '.join(words[i:j])
            size = len(text) + (len(PAD) if i else 0)
            if size > WIDTH and j - i > 1: continue
            c = best[i] + 1 + ((WIDTH - size) / WIDTH) ** 2 * (.5 if j == n else 1)
            if j < n: c += cost(text, ' '.join(words[j:j + 3]), depths[j - 1])
            if c < best[j]: best[j], back[j] = c, i
    cuts, j = [], n
    while j: cuts.append((back[j], j)); j = back[j]
    out = []
    for i, j in reversed(cuts):
        text = ' '.join(words[i:j])
        new = not out or out[-1][-1:] in '.!?' and not mark
        out.append(text if new else PAD + text)
    return out


def tooltip(section, key):
    """Whether a value is shown as hover text, as it is written."""
    last = key[-1]
    return (section == 'Items' and last in ('Tooltip', 'SetBonus', 'Stance') or section == 'Buffs' and last == 'Description' or section == 'Relic' and len(key) == 3 or section == 'Style' and (key[1] == 'Word' or last == 'Dose' or last.startswith('Word'))
            or section == 'Configs'
            or section == 'Elements' and key[1].startswith(('Basic', 'Style')) or last == 'ToggleTooltip' or section == 'Artifacts' and last.endswith('Hint'))


def main():
    text = L.load(); d = hjson.loads(text); src = text.split(L.NL)
    out, path, changed, lines, i = [], [], 0, 0, 0
    while i < len(src):
        line = src[i]; i += 1
        m = re.match(r'^(\t*)([^\s:{}][^:]*):(.*)$', line)
        if not m:
            if line.strip() == '}': path.pop()
            out.append(line); continue
        tabs, key, rest = m[1], m[2], m[3].strip()
        if rest == '{':
            path.append(key); out.append(line); continue
        end = i
        if not rest and src[i].strip() == "'''":
            end = i + 1
            while src[end].strip() != "'''": end += 1
            end += 1
        p = (*path, key); v = d
        for k in p: v = v[k]
        new = str(v)
        if len(p) > 1 and tooltip(p[0], p):
            for a, b in TRIM: new = new.replace(a, b)
            new = '\n'.join(l for part in new.split('\n') for l in wrap(part))
        if new == str(v): out += [line] + src[i:end]
        else:
            changed += 1; lines += new.count('\n') - str(v).count('\n')
            out += L.value(tabs, key, new).rstrip(L.NL).split(L.NL)
        i = end
    text = L.NL.join(out); hjson.loads(text); L.save(text); print(changed, 'values,', lines, 'more lines')


if __name__ == '__main__': main()
