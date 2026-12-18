"""
Small helpers for editing Localization/en-US_Mods.NotOriginal.hjson in tModLoader's own format
(CRLF, tabs, a blank line between item blocks, ''' blocks for multi-line text), so a build doesn't
reformat what we wrote.

    import loc_edit as L
    t = L.load()
    t = L.set_tooltip(t, 'Items', 'Clawpick', 'Line one\\nLine two')
    t = L.set_dotted(t, 'Projectiles', 'ClawPebble.DisplayName', 'Pebble')
    L.save(t)
"""
import os
import re

PATH = os.path.join(os.path.dirname(__file__), '..', 'Localization', 'en-US_Mods.NotOriginal.hjson')
NL = '\r\n'


def load(path=PATH):
    with open(path, encoding='utf-8', newline='') as f:
        return f.read()


def save(text, path=PATH):
    with open(path, 'w', encoding='utf-8', newline='') as f:
        f.write(text)


def _section(text, name):
    """(start, end) of a top-level section's body: from after 'Name: {' to its closing '}' line."""
    m = re.search(r'(?m)^' + re.escape(name) + r': \{\r?\n', text)
    if not m:
        raise KeyError(name)
    close = re.search(r'(?m)^\}', text[m.end():])
    return m.end(), m.end() + close.start()


def value(key_indent, key, val):
    """A 'key: value' entry in tML style. Multi-line values become a ''' block."""
    lines = val.split('\n')
    if len(lines) == 1:
        return f'{key_indent}{key}: {val}{NL}'
    inner = key_indent + '\t'
    body = ''.join(f'{inner}{l}{NL}' for l in lines)
    return f"{key_indent}{key}:{NL}{inner}'''{NL}{body}{inner}'''{NL}"


_VALUE = r"(?:[ \t]*\r?\n\t*'''\r?\n.*?\r?\n\t*'''|[^\r\n]*)\r?\n"


def set_tooltip(text, section, block, tip, field='Tooltip'):
    """Replace (or add) a field inside a '\\tBlock: {' entry of a section."""
    s, e = _section(text, section)
    body = text[s:e]
    m = re.search(r'(?m)^\t' + re.escape(block) + r': \{\r?\n(.*?)^\t\}', body, re.S)
    if not m:
        raise KeyError(f'{section}.{block}')
    inner = m.group(1)
    fm = re.search(r'(?m)^\t\t' + re.escape(field) + r':' + _VALUE, inner, re.S)
    entry = value('\t\t', field, tip)
    inner = inner[:fm.start()] + entry + inner[fm.end():] if fm else inner + entry
    body = body[:m.start(1)] + inner + body[m.end(1):]
    return text[:s] + body + text[e:]


def add_block(text, section, block, fields):
    """Append a '\\tBlock: { ... }' entry (fields: list of (key, value)) at the end of a section, if missing."""
    s, e = _section(text, section)
    if re.search(r'(?m)^\t' + re.escape(block) + r': \{', text[s:e]):
        return text
    entry = f'{NL}\t{block}: {{{NL}' + ''.join(value('\t\t', k, v) for k, v in fields) + f'\t}}{NL}'
    return text[:e].rstrip('\r\n') + NL + entry + text[e:]


def set_dotted(text, section, key, val):
    """Set a one-line 'Key.Sub: value' entry in a section (replacing an existing one)."""
    s, e = _section(text, section)
    body = text[s:e]
    m = re.search(r'(?m)^\t' + re.escape(key) + r':' + _VALUE, body, re.S)
    entry = value('\t', key, val)
    if m:
        body = body[:m.start()] + entry + body[m.end():]
        return text[:s] + body + text[e:]
    return text[:e].rstrip('\r\n') + NL + entry + text[e:]


def remove_dotted(text, section, key):
    s, e = _section(text, section)
    body = re.sub(r'(?m)^\t' + re.escape(key) + r':' + _VALUE, '', text[s:e], flags=re.S)
    return text[:s] + body + text[e:]
