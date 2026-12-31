"""Build the offline purchase planner from this checkout. No external packages."""
import argparse
import base64
import json
from pathlib import Path
import re

HERE = Path(__file__).resolve().parent
GAME = HERE.parents[1]
RES = GAME / 'Assets' / 'Resources'
SCRIPTS = GAME / 'Assets' / 'Scripts'
DEFAULT = GAME / 'Builds' / 'Tools' / '渡夜4.2.2-三人配装簿.html'


def read(path):
    return path.read_text(encoding='utf-8-sig')


def extract(group):
    name = 'DawnStudy' if group in ('Styles', 'Sets', 'Lessons') else 'DawnPlan'
    src = read(SCRIPTS / (name + '.cs'))
    block = re.search(r'\bDawn' + group + r'\s*=\s*\{(.*?)\}\s*;', src, re.S)
    if not block:
        raise ValueError(f'Missing Dawn{group} in {name}.cs')
    lines = re.findall(r'"(?:[^"\\]|\\.)*"', block.group(1))
    if len(lines) != 12:
        raise ValueError(f'Expected 12 entries in Dawn{group}, got {len(lines)}')
    return [json.loads(line) for line in lines]


def generate():
    version = re.search(r'^\s*bundleVersion:\s*([\d.]+)\s*$',
                        read(GAME / 'ProjectSettings' / 'ProjectSettings.asset'), re.M)
    if not version:
        raise ValueError('Unity bundleVersion is missing')
    config = json.loads(read(RES / 'DawnMarket.json'))
    if (len(config['courtSolo']), len(config['courtTeam']), len(config['slots'])) != (4, 6, 3):
        raise ValueError('Check waves and maximum sockets in DawnMarket.json')
    # Preserve old voyage records in Unity but do not sell the retired starters.
    archived = {'q3', 'd1'}
    config['items'] = [e for e in config['items']
                       if e['id'] not in archived and e['parent'] not in archived]
    items = {entry['id']: entry for entry in config['items']}
    if len(items) != len(config['items']):
        raise ValueError('Duplicate market item ID')
    plans = list(zip(*(extract(part) for part in ('Sets', 'Opening', 'Middle', 'Styles', 'Lessons'))))
    for index, plan in enumerate(plans):
        for tier in plan[1:4]:
            rows = tier.split('/')
            if len(rows) != 4:
                raise ValueError(f'Four actions required for {plan[0]}')
            for slot, row in enumerate(rows):
                ids = row.split()
                if not 1 <= len(ids) <= 5:
                    raise ValueError(f'Unexpected socket count in {row}')
                core = items[ids[0]]
                if (core['hero'], core['slot'], core['kind']) != (index // 4, slot, 1):
                    raise ValueError(f'Incompatible core in {row}')
                for piece in ids[1:]:
                    if piece not in core['valid'] and items[piece].get('parent') != core['id']:
                        raise ValueError(f'Incompatible recommendation in {row}')
    raw = json.dumps({'c': config, 'p': plans}, ensure_ascii=False, separators=(',', ':'))
    # Inline JSON must never terminate its surrounding script tag.
    data = raw.replace('<', r'\u003c')
    atlas = base64.b64encode((RES / 'DawnSigils.png').read_bytes()).decode('ascii')
    parts = {'ATLAS': atlas, 'CSS': read(HERE / 'party.css'), 'APP': read(HERE / 'party.js')}
    for art in (5, 9):
        icon = GAME / 'Assets' / 'StreamingAssets' / 'ForgeUI' / f'art{art}.png'
        parts[f'ART{art}'] = base64.b64encode(icon.read_bytes()).decode('ascii')
    template = read(HERE / 'party.html')
    for key, value in parts.items():
        template = template.replace(f'@{key}@', value)
    return template.replace('@VERSION@', version.group(1)).replace('@DATA@', data)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--out', type=Path, default=DEFAULT)
    output = parser.parse_args().out.resolve()
    if output.suffix.lower() != '.html' or output == HERE / 'party.html':
        parser.error('Select a separate HTML output file')
    html = generate()
    output.parent.mkdir(exist_ok=True, parents=True)
    output.write_bytes(html.encode('utf-8'))
    print(output)


if __name__ == '__main__':
    main()
