"""从《渡夜》战斗资源配置工作簿导入开局角色、武器动作与资源规则。仅需 Python 3。"""
import argparse
import json
import math
import os
import posixpath
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path
from zipfile import ZipFile

NS = "{http://schemas.openxmlformats.org/spreadsheetml/2006/main}"
REL = "{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id"
STATS = ["生命力", "集中力", "耐力", "力气", "敏捷", "智力", "信仰", "感应"]
WEIGHTS = ["力量 %", "灵巧 %", "智力 %", "信仰 %", "感应 %"]
MOVES = ["普攻一", "普攻二", "普攻三", "重击", "冲刺追击"]
ROLE_IDS = ["Hunter", "Rogue", "SmokeMage", "Knight", "Bard"]
WEAPON_IDS = ["Greatsword", "Dagger", "SmokeStaff", "Blade", "Instrument", "PlainStaff"]
DEST = Path(__file__).resolve().parents[1] / "Assets/Resources/NightCombatBalance.json"
ATTRIBUTE_KEYS = ("vitality", "focus", "endurance", "strength", "dexterity", "intelligence", "faith", "arcane")
RULES = ("hpBase hpPerVitality fpBase fpPerFocus stBase stPerEndurance stPerSecond "
         "regenDelay dashSt skillFp neutralScore damagePerPoint savingPerPoint costLimit").split()


def records(book, name, key, fields):
    relationships = {e.get("Id"): e.get("Target") for e in ET.fromstring(book.read("xl/_rels/workbook.xml.rels"))}
    sheets = ET.fromstring(book.read("xl/workbook.xml")).find(NS + "sheets")
    target = relationships[next(s for s in sheets if s.get("name") == name).get(REL)]
    path = target.lstrip("/") if target.startswith("/") else posixpath.normpath(posixpath.join("xl", target))
    strings = []
    if "xl/sharedStrings.xml" in book.namelist():
        strings = ["".join(t.text or "" for t in si.iter(NS + "t"))
                   for si in ET.fromstring(book.read("xl/sharedStrings.xml"))]
    table = {}
    headers = {}
    for row in ET.fromstring(book.read(path)).iter(NS + "row"):
        index = int(row.get("r"))
        if index < 5:
            continue
        values = {}
        for cell in row.findall(NS + "c"):
            col = cell.get("r").rstrip("0123456789")
            value = cell.findtext(NS + "v", "")
            if cell.get("t") == "s":
                value = strings[int(value)]
            elif cell.get("t") == "inlineStr":
                value = "".join(t.text or "" for t in cell.iter(NS + "t"))
            if index > 5 and headers.get(col) in fields and cell.find(NS + "f") is not None:
                raise ValueError(f"{name} {cell.get('r')} 请输入数值常量")
            values[col] = value
        if index == 5:
            headers = values
            if not set([key, *fields]).issubset(headers.values()):
                raise ValueError(f"{name} 缺少必要列")
            continue
        data = {headers[c]: v for c, v in values.items() if c in headers}
        ident = data.get(key)
        if not ident:
            continue
        if ident in table:
            raise ValueError(f"{name} 重复 ID {ident}")
        table[ident] = [float(data[field]) for field in fields]
    return table


def integer(n):
    if not math.isfinite(n) or not n.is_integer() or not 0 <= n <= 10000:
        raise ValueError(f"整数配置越界 {n}")
    return int(n)


def convert(path):
    with ZipFile(path) as book:
        roles = records(book, "开局角色", "角色 ID", STATS)
        weapons = records(book, "武器动作", "武器 ID", WEIGHTS + [f"{m} {p}" for p in ("ST", "FP") for m in MOVES])
        rules = records(book, "资源规则", "参数 ID", ["数值"])
    if set(roles) == set(ROLE_IDS[:3]) or set(weapons) == set(WEAPON_IDS[:3]):
        # 支持旧工作簿。旧 Hunter 表行是追踪者，保留为骑士行。
        defaults = json.loads(DEST.read_text(encoding="utf-8"))
        if set(roles) == set(ROLE_IDS[:3]):
            roles["Knight"] = roles["Hunter"]
            for key in ("Hunter", "Bard"):
                row = defaults["roles"][ROLE_IDS.index(key)]
                roles[key] = [float(row[column]) for column in ATTRIBUTE_KEYS]
        if set(weapons) == set(WEAPON_IDS[:3]):
            for key in WEAPON_IDS[3:]:
                row = defaults["weapons"][WEAPON_IDS.index(key)]
                weapons[key] = [float(value) for value in row["weights"] + row["stamina"] + row["fp"]]
    for data, expected in [(roles, ROLE_IDS), (weapons, WEAPON_IDS), (rules, RULES)]:
        if set(data) != set(expected):
            raise ValueError(f"缺少或多余的 ID {set(data).symmetric_difference(expected)}")
    result = {}
    for key in RULES:
        value = rules[key][0]
        if not math.isfinite(value) or not 0 <= value <= 10000:
            raise ValueError(f"配置越界 {key}")
        result[key] = integer(value) if key in RULES[:10] else value
    if result["costLimit"] >= 1 or result["stPerSecond"] <= 0 or result["dashSt"] <= 0:
        raise ValueError("耗精浮动必须小于 1，回精速度和冲刺耗精必须为正")
    result["roles"] = []
    for key in ROLE_IDS:
        values = list(map(integer, roles[key]))
        for i, (base, per) in enumerate([("hpBase","hpPerVitality"), ("fpBase","fpPerFocus"), ("stBase","stPerEndurance")]):
            if result[base] + values[i] * result[per] <= 0:
                raise ValueError(f"{key} 资源上限必须为正")
        result["roles"].append(dict(zip(ATTRIBUTE_KEYS, values)))
    result["weapons"] = []
    for key in WEAPON_IDS:
        row = list(map(integer, weapons[key]))
        if sum(row[:5]) != 100 or min(row[5:10]) <= 0:
            raise ValueError(f"{key} 武器权重总和必须为 100，动作耗精必须为正")
        result["weapons"].append(dict(weights=row[:5], stamina=row[5:10], fp=row[10:]))
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("workbook", type=Path)
    args = parser.parse_args()
    config = convert(args.workbook)
    dest = DEST
    dest.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.NamedTemporaryFile("w", encoding="utf-8", dir=dest.parent, delete=False) as out:
        json.dump(config, out, indent=2, allow_nan=False)
        out.write("\n")
    os.replace(out.name, dest)
    print(dest)
