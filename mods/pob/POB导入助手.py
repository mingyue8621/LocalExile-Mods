# -*- coding: utf-8 -*-
"""
POB 导入助手（LocalExile 私服
================================
把 Path of Building 导入代码 / poe.ninja 角色，转换成服务器能直接导入的完整
build（装备、宝石、珠宝、天赋盘、升华、万神殿），写入服务器收件箱。

角色选择（新增）：
  · 按账号浏览：账号列表支持输入过滤，选中账号后右侧列出该账号的角色（角色名可再过滤）；
  · 搜索全部角色：一个搜索框跨账号同时匹配账号名或角色名；
  · 选中角色后自动显示它所属的账号，账号名可一键复制。
    密码在服务器里只存 PBKDF2 哈希（不可还原），所以这里不显示明文密码，
    而是提供「重置该账号密码」：按服务器同款算法写回 auth.db，重置后用新密码登录即可。
    重置前会先把原账号记录备份到 data\auth-backup\。

支持三种输入（粘贴到文本框即可，自动识别）：
  A) poe.ninja 角色页链接（推荐）——自动联网抓取最新角色数据，词条还原最完整；
  B) poe.ninja 角色 API 返回的 JSON（含 pathOfBuildingExport 字段）；
  C) POB 导入代码（eNrt… 开头的一长串；自动剔除粘贴时混入的网址、中文等多余内容）。

流程：选中目标角色 → 粘贴 → 点「转换并写入收件箱」→ 进游戏输入
      /pob file buildN.json → 预览后 5 分钟内输入 Y（或 /pob confirm）确认 → 完成。

前置（本机已配好）：LocalExile 服务器 + Tools/PobImport/PobImport.exe + pob mod。
"""

import base64
import hashlib
import json
import os
import queue
import re
import sqlite3
import subprocess
import threading
import time
import tkinter as tk
from tkinter import filedialog, messagebox, ttk
import urllib.request
import html as htmlmod

DEFAULT_ROOT = r"D:\Downloads\LocalExile"

CLASS_NAMES = {0: "贵族 Scion", 1: "野蛮人 Marauder", 2: "游侠 Ranger", 3: "女巫 Witch",
               4: "决斗者 Duelist", 5: "圣堂武僧 Templar", 6: "暗影 Shadow"}
ROW_NAMES = {1: "胸甲", 2: "主手武器", 3: "副手武器", 4: "头盔", 5: "项链", 6: "戒指1", 7: "戒指2",
             8: "手套", 9: "鞋子", 10: "腰带", 11: "药剂栏", 14: "切换武器1", 15: "切换武器2",
             23: "天赋盘珠宝", 102: "戒指3"}

BROWSER_HEADERS = {
    "User-Agent": "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
                  "(KHTML, like Gecko) Chrome/151.0.0.0 Safari/537.36",
    "Accept": "application/json, text/plain, */*",
    "Accept-Language": "zh-TW,zh;q=0.9,en;q=0.8",
}

# 与服务器 AccountService 相同的密码参数：PBKDF2-HMAC-SHA256，100000/2 = 50000 轮，32 字节。
PBKDF2_ITERATIONS = 50_000


# ---------- 服务器 / 账号 / 角色（只读 + 显式的密码重置） ----------

def server_paths(root):
    return {
        "data": os.path.join(root, "data"),
        "exe": os.path.join(root, "Tools", "PobImport", "PobImport.exe"),
        "inbox": os.path.join(root, "data", "pob-import", "inbox"),
        "authdb": os.path.join(root, "data", "auth.db"),
        "chardb": os.path.join(root, "data", "characters.db"),
    }


def _hash_b64(pw: str, salt_b64: str) -> str:
    """AccountService.Hash：PBKDF2-HMAC-SHA256(pw, salt, 50000, 32) 的 Base64。"""
    dk = hashlib.pbkdf2_hmac("sha256", pw.encode("utf-8"), base64.b64decode(salt_b64),
                             PBKDF2_ITERATIONS, dklen=32)
    return base64.b64encode(dk).decode()


def _client_digest_hex(password: str) -> str:
    """AccountService.ClientPasswordDigest：SHA-256 over UTF-16LE，十六进制大写。"""
    return hashlib.sha256(password.encode("utf-16-le")).hexdigest().upper()


def load_accounts(root):
    """auth.db 的账号：Id/Name/CreatedUtc。密码只有哈希，这里不读它。"""
    db = server_paths(root)["authdb"]
    if not os.path.exists(db):
        return []
    con = sqlite3.connect(f"file:{db}?mode=ro", uri=True)
    try:
        rows = con.execute("SELECT id, name, account FROM accounts").fetchall()
    finally:
        con.close()
    accounts = []
    for rid, name, blob in rows:
        try:
            doc = json.loads(blob)
            name = doc.get("Name") or name or ""
        except Exception:
            doc = {}
        accounts.append({"Id": rid, "Name": name, "CreatedUtc": doc.get("CreatedUtc", "")})
    accounts.sort(key=lambda a: a["Name"].lower())
    return accounts


def load_characters(root):
    db = server_paths(root)["chardb"]
    if not os.path.exists(db):
        return []
    con = sqlite3.connect(f"file:{db}?mode=ro", uri=True)
    try:
        rows = con.execute(
            "SELECT id, account_id, name, class, level, league, area_id, created_utc, last_played_utc, "
            "last_town, portrait, portrait_frame, hardcore_death_league, hardcore_death_utc, "
            "hardcore_death_permanent FROM account_characters ORDER BY created_utc").fetchall()
    finally:
        con.close()
    return [{
        "Id": r[0], "AccountId": r[1], "Name": r[2], "Class": r[3], "Level": r[4],
        "League": r[5], "AreaId": r[6], "CreatedUtc": r[7], "LastPlayedUtc": r[8],
        "LastTown": r[9], "Portrait": r[10], "PortraitFrame": r[11],
        "HardcoreDeath": None if r[12] is None else
        {"SourceLeague": r[12], "AtUtc": r[13], "PermanentlyDead": bool(r[14])},
    } for r in rows]


def load_world(root):
    """账号 + 角色，并给每个角色标上所属账号名。返回 (accounts, characters)。"""
    accounts = load_accounts(root)
    chars = load_characters(root)
    names = {a["Id"]: a["Name"] for a in accounts}
    for c in chars:
        c["AccountName"] = names.get(c["AccountId"], "（未知账号）")
    chars.sort(key=lambda c: (c["AccountName"].lower(), c["Name"].lower()))
    return accounts, chars


def server_running(root):
    """Gateway 是否正在运行：运行时改 auth.db 可能被服务器覆盖，需要重启才生效。"""
    root_norm = os.path.normcase(os.path.normpath(root))
    try:
        out = subprocess.run(["tasklist", "/FI", "IMAGENAME eq dotnet.exe", "/FO", "CSV", "/NH"],
                             capture_output=True, text=True, timeout=15).stdout
        for pid in re.findall(r'"dotnet\.exe","(\d+)"', out):
            try:
                cmd = subprocess.run(
                    ["wmic", "process", "where", f"ProcessId={pid}", "get", "CommandLine", "/VALUE"],
                    capture_output=True, text=True, timeout=15).stdout
                if "GameServer.Gateway" in cmd and root_norm in os.path.normcase(
                        os.path.normpath(cmd.split("CommandLine=")[-1].splitlines()[0] if "CommandLine=" in cmd else "")):
                    return True
            except Exception:
                continue
    except Exception:
        pass
    return False


def reset_password(root, account_id, new_password, original=None):
    """把账号密码重置为 new_password：新盐 + 服务器同款 PBKDF2，写回 auth.db。
    original 是该账号的原 JSON（字符串或已解析的 dict，调用方备份用）。返回错误或 None。"""
    if not new_password or len(new_password) < 4:
        return "密码至少 4 个字符（服务器的最低要求）。"
    paths = server_paths(root)
    if isinstance(original, str):
        try:
            original = json.loads(original)
        except json.JSONDecodeError:
            original = {}
    salt = base64.b64encode(os.urandom(16)).decode()
    doc = dict(original or {})
    doc["PasswordHash"] = _hash_b64(new_password, salt)
    doc["PasswordSalt"] = salt
    doc["ClientDigestHash"] = _hash_b64(_client_digest_hex(new_password), salt)
    try:
        con = sqlite3.connect(paths["authdb"], timeout=5)
        try:
            con.execute("UPDATE accounts SET account=? WHERE id=?",
                        (json.dumps(doc, ensure_ascii=False), account_id))
            con.commit()
        finally:
            con.close()
    except sqlite3.Error as e:
        return f"写入 auth.db 失败：{e}\n（服务器运行中会锁库——先停服务器再重置。）"
    return None


# ---------- 输入识别 / 清洗 ----------

def classify_input(text):
    t = (text or "").lstrip("\ufeff").strip()
    if t.startswith("http") and "poe.ninja" in t:
        return {"kind": "url", "text": t.split()[0] if " " in t else t}
    if t.startswith("{") or t.startswith("["):
        return {"kind": "json", "text": t}
    return {"kind": "code", "text": t}


def extract_code_blob(text):
    """去掉全部空白后，取最长的一段 base64 字样连续串，剔除粘贴混入的网址/中文/引号等。"""
    compact = "".join((text or "").split())
    if not compact:
        return ""
    runs = re.findall(r"[A-Za-z0-9+/=_-]{200,}", compact)
    return max(runs, key=len) if runs else compact


def resolve_input(item, root=DEFAULT_ROOT):
    """后台线程用：把 (kind,text) 解析成 (code, snapshot)。返回 (code, snapshot, 错误)。"""
    if item["kind"] == "url":
        try:
            doc, note = fetch_ninja_character(item["text"], cache_dir=os.path.join(root, "data", "pob-import", "cache"))
        except Exception as e:
            return None, None, f"poe.ninja 获取失败：{e}\n提示：也可以直接粘贴 POB 导入代码（方式 C）。"
        code = (doc.get("pathOfBuildingExport") or "").strip()
        return code, {"pob": code, "build": doc, "note": note}, None
    if item["kind"] == "json":
        try:
            doc = json.loads(item["text"])
            code = doc.get("pathOfBuildingExport") or doc.get("pob")
            if isinstance(code, str) and len(code) > 100:
                code = code.strip()
                return code, {"pob": code, "build": doc}, None
        except json.JSONDecodeError:
            pass  # 不是有效 JSON，按普通代码处理
        return extract_code_blob(item["text"]), None, None
    return extract_code_blob(item["text"]), None, None


# ---------- poe.ninja 在线抓取 ----------

def _http_get(url, referer=None, timeout=30):
    hdr = dict(BROWSER_HEADERS)
    if referer:
        hdr["Referer"] = referer
        hdr["Sec-Fetch-Dest"], hdr["Sec-Fetch-Mode"], hdr["Sec-Fetch-Site"] = "empty", "cors", "same-origin"
    req = urllib.request.Request(url, headers=hdr)
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return r.read().decode("utf-8", "replace")


def fetch_ninja_character(page_url, cache_dir=None):
    """poe.ninja 角色页 URL → 最新角色 API JSON（含 pathOfBuildingExport 与精确物品数据）。
    网络失败时回落到本地缓存（data/pob-import/cache）。返回 (doc, 提示文本)。"""
    m = re.search(r"/builds/([^/]+)/character/([^/]+)/([^/?#]+)", page_url)
    if not m:
        raise ValueError("链接里找不到 /builds/<联盟>/character/<账号>/<角色名>")
    overview, account, name = m.group(1), m.group(2), m.group(3)

    def try_api():
        last_err = None
        for attempt in range(2):  # Cloudflare 会间歇拦截，重试一次
            try:
                html = _http_get(page_url.split("#")[0])
                flat = htmlmod.unescape(html)
                hashes = re.findall(r'"version":\[0,"([0-9a-f]{64})"\]', flat)
                if not hashes:
                    hashes = re.findall(r'"version":\[0,"(\d{4}-\d{8}-\d{5})"\]', flat)
            except Exception as e:
                last_err, hashes = e, []
            for snap in dict.fromkeys(hashes or []):
                for typ in ("0", "exp"):
                    for api in (
                        f"https://poe.ninja/api/protected/characters/poe1/builds/{snap}/character"
                        f"?account={account}&name={name}&overview={overview}&type={typ}&timeMachine=",
                        f"https://poe.ninja/poe1/api/builds/{snap}/character"
                        f"?account={account}&name={name}&overview={overview}&type={typ}&timeMachine=",
                    ):
                        try:
                            doc = json.loads(_http_get(api, referer=page_url))
                            if isinstance(doc.get("pathOfBuildingExport"), str) and len(doc["pathOfBuildingExport"]) > 100:
                                return doc, None
                        except Exception as e:
                            last_err = e
            if not hashes:
                last_err = last_err or ValueError("角色页里没找到快照 ID（可能被 Cloudflare 拦截）")
                time.sleep(2)
        raise ValueError(f"角色 API 没取到数据（最后错误：{last_err}）")

    doc, note = None, None
    try:
        doc, note = try_api()
    except Exception as e:
        # 网络全部失败：回落本地缓存
        if cache_dir and os.path.isdir(cache_dir):
            cached = os.path.join(cache_dir, f"{account}__{name}.json")
            if os.path.exists(cached):
                try:
                    wrapper = json.load(open(cached, encoding="utf-8"))
                    if isinstance(wrapper.get("doc"), dict):
                        doc = wrapper["doc"]
                        note = f"⚠ 网络获取失败，使用了 {wrapper.get('fetchedAt', '未知时间')} 的本地缓存数据"
                except Exception:
                    pass
        if doc is None:
            raise ValueError(f"{e}\n（本地也没有可用缓存；可直接粘贴 POB 导入代码 — 方式 C）") from e
    if doc is not None and cache_dir:
        try:
            os.makedirs(cache_dir, exist_ok=True)
            with open(os.path.join(cache_dir, f"{account}__{name}.json"), "w", encoding="utf-8") as f:
                json.dump({"fetchedAt": time.strftime("%Y-%m-%d %H:%M"), "doc": doc}, f, ensure_ascii=False)
        except OSError:
            pass
    return doc, note


# ---------- POB 代码自检（与服务器同等严格） ----------

def self_test_code(code):
    """base64 + zlib 校验和 + XML 三重检查；返回错误说明或 None。"""
    import zlib
    import xml.etree.ElementTree as ET
    b = code.replace("-", "+").replace("_", "/")
    if len(b) % 4 == 1:
        return "Base64 长度不合法（代码可能被截断）"
    try:
        data = base64.b64decode(b + "=" * ((-len(b)) % 4))
    except Exception as e:
        return f"Base64 解码失败：{e}"
    if len(data) < 10:
        return "代码太短"
    try:
        xml_bytes = zlib.decompress(data)  # 自动校验 zlib 尾部校验和
    except zlib.error:
        return "zlib 校验失败：代码在复制/传输过程中损坏（换用 A 方式：直接贴 poe.ninja 链接）"
    try:
        ET.fromstring(xml_bytes.decode("utf-8"))
    except Exception as e:
        return f"XML 解析失败：代码已损坏（{e}）"
    return None


# ---------- 转换调用 ----------

def run_converter(root, code, record, snapshot):
    """调用 PobImport.exe。请求使用纯 ASCII（\\uXXXX 转义），任何控制台编码都不会坏。"""
    paths = server_paths(root)
    if not os.path.exists(paths["exe"]):
        return None, f"找不到转换器：{paths['exe']}"
    snap_file = None
    if snapshot is not None:
        snap_file = os.path.join(paths["inbox"], "_snapshot_tmp.json")
        os.makedirs(paths["inbox"], exist_ok=True)
        with open(snap_file, "w", encoding="utf-8") as f:
            json.dump(snapshot, f, ensure_ascii=True)  # 纯 ASCII，双保险
    req = {"Version": 1, "Code": code, "Name": record["Name"], "Data": paths["data"],
           "Record": record, "SourceFile": snap_file}
    payload = json.dumps(req, ensure_ascii=True).encode("ascii")
    try:
        p = subprocess.run([paths["exe"]], input=payload, capture_output=True,
                           cwd=root, timeout=180)
    except subprocess.TimeoutExpired:
        return None, "转换器超时（180 秒）"
    finally:
        if snap_file is not None and os.path.exists(snap_file):
            try:
                os.remove(snap_file)
            except OSError:
                pass
    if p.returncode != 0:
        return None, p.stderr.decode("utf-8", "replace").strip() or f"转换器退出码 {p.returncode}"
    out = p.stdout.decode("utf-8").strip()
    try:
        return json.loads(out), None
    except json.JSONDecodeError:
        return None, "转换器输出无法解析（非 JSON）"


def describe_result(doc):
    save = doc.get("Save") or {}
    inv = save.get("Inventories") or {}
    row_items, gems = {}, 0
    for row, items in inv.items():
        row_items[int(row)] = len(items)
        for it in items:
            for s in (it.get("Item", {}).get("Sockets") or []):
                if s.get("Gem"):
                    gems += 1
    passives = len(save.get("Passives") or [])
    asc = ((save.get("MainAscendancy") or {}).get("Selection") or {}).get("Id") or "无"
    rec = doc.get("Record") or {}
    lines = [f"职业/等级：{CLASS_NAMES.get(rec.get('Class'), rec.get('Class'))} Lv{rec.get('Level')}　升华：{asc}",
             f"天赋 {passives} 点　宝石 {gems} 颗　物品 {sum(row_items.values())} 件",
             "装备明细：" + "、".join(f"{ROW_NAMES.get(r, r)}×{n}" for r, n in sorted(row_items.items()))]
    return "\n".join(lines)


# ---------- GUI ----------

class App(tk.Tk):
    def __init__(self):
        super().__init__()
        self.title("POB 导入助手 · LocalExile 私服 v3")
        self.geometry("1080x940")
        self.minsize(940, 780)
        self.queue = queue.Queue()
        self.accounts = []
        self.chars = []            # 全部角色（含 AccountName）
        self.selected = None       # 当前选中的角色 dict
        self.account_chars = []    # 「按账号浏览」右侧当前账号的角色
        self._build_ui()
        self._reload_root(DEFAULT_ROOT)
        self.after(100, self._poll)

    # ----- 布局 -----

    def _build_ui(self):
        pad = {"padx": 8, "pady": 4}

        top = ttk.Frame(self)
        top.pack(fill="x", **pad)
        ttk.Label(top, text="服务器目录：").pack(side="left")
        self.root_var = tk.StringVar(value=DEFAULT_ROOT)
        ttk.Entry(top, textvariable=self.root_var, width=70).pack(side="left", fill="x", expand=True, padx=4)
        ttk.Button(top, text="浏览…", command=self._pick_root).pack(side="left", padx=2)
        ttk.Button(top, text="刷新数据", command=lambda: self._reload_root()).pack(side="left", padx=2)

        # ---- 角色选择区（两种模式） ----
        box = ttk.LabelFrame(self, text="① 选择目标角色（导入会替换它的 build；名字、仓库、任务进度保留）")
        box.pack(fill="x", **pad)

        mode = ttk.Frame(box)
        mode.pack(fill="x", padx=6, pady=(6, 0))
        self.mode_var = tk.StringVar(value="account")
        ttk.Radiobutton(mode, text="按账号浏览", variable=self.mode_var, value="account",
                        command=self._switch_mode).pack(side="left")
        ttk.Radiobutton(mode, text="搜索全部角色（跨账号）", variable=self.mode_var, value="global",
                        command=self._switch_mode).pack(side="left", padx=12)
        self.count_var = tk.StringVar(value="")
        ttk.Label(mode, textvariable=self.count_var, foreground="#666").pack(side="right")

        # 「按账号浏览」面板
        self.account_panel = ttk.Frame(box)
        cols = ttk.Frame(self.account_panel)
        cols.pack(fill="x", padx=6, pady=4)
        left = ttk.Frame(cols)
        left.pack(side="left", fill="both", expand=True)
        ttk.Label(left, text="账号（输入过滤）：").pack(anchor="w")
        self.account_filter = tk.StringVar()
        af = ttk.Frame(left)
        af.pack(fill="x")
        ttk.Entry(af, textvariable=self.account_filter).pack(side="left", fill="x", expand=True)
        ttk.Label(left, text="共 0 个账号").pack(anchor="w")
        self.account_list = tk.Listbox(left, height=10, exportselection=False)
        self.account_list.pack(fill="both", expand=True)
        self.account_list.bind("<<ListboxSelect>>", lambda e: self._on_account_selected())
        self.account_total = ttk.Label(left, text="")

        right = ttk.Frame(cols)
        right.pack(side="left", fill="both", expand=True, padx=(12, 0))
        ttk.Label(right, text="该账号的角色（输入过滤）：").pack(anchor="w")
        self.char_filter = tk.StringVar()
        cf = ttk.Frame(right)
        cf.pack(fill="x")
        ttk.Entry(cf, textvariable=self.char_filter).pack(side="left", fill="x", expand=True)
        self.char_list = tk.Listbox(right, height=10, exportselection=False)
        self.char_list.pack(fill="both", expand=True)
        self.char_list.bind("<<ListboxSelect>>", lambda e: self._on_char_selected(self.char_list))

        # 「搜索全部角色」面板
        self.global_panel = ttk.Frame(box)
        ttk.Label(self.global_panel, text="输入账号名或角色名的一部分（不区分大小写）：").pack(anchor="w", padx=6, pady=(6, 0))
        self.global_search = tk.StringVar()
        ttk.Entry(self.global_panel, textvariable=self.global_search).pack(fill="x", padx=6)
        self.global_list = tk.Listbox(self.global_panel, height=10, exportselection=False)
        self.global_list.pack(fill="both", expand=True, padx=6, pady=4)
        self.global_list.bind("<<ListboxSelect>>", lambda e: self._on_char_selected(self.global_list))

        # 实时过滤
        self.account_filter.trace_add("write", lambda *_: self._fill_accounts())
        self.char_filter.trace_add("write", lambda *_: self._fill_account_chars())
        self.global_search.trace_add("write", lambda *_: self._fill_global())

        # 按默认模式（按账号浏览）摆好面板：面板创建时都没有 pack，不摆的话打开是一片空白。
        self._switch_mode()

        # ---- 选中信息栏 ----
        info = ttk.LabelFrame(self, text="② 选中角色的账号信息")
        info.pack(fill="x", **pad)
        row1 = ttk.Frame(info)
        row1.pack(fill="x", padx=6, pady=2)
        ttk.Label(row1, text="角色：").pack(side="left")
        self.info_char = tk.StringVar(value="（未选择）")
        ttk.Entry(row1, textvariable=self.info_char, width=30, state="readonly").pack(side="left", padx=4)
        self.info_meta = tk.StringVar(value="")
        ttk.Label(row1, textvariable=self.info_meta, foreground="#333").pack(side="left", padx=8)
        row2 = ttk.Frame(info)
        row2.pack(fill="x", padx=6, pady=2)
        ttk.Label(row2, text="账号：").pack(side="left")
        self.info_account = tk.StringVar(value="")
        ttk.Entry(row2, textvariable=self.info_account, width=30, state="readonly").pack(side="left", padx=4)
        ttk.Button(row2, text="复制账号", command=self._copy_account).pack(side="left", padx=4)
        ttk.Label(row2, text="密码：哈希存储（不可还原）", foreground="#666").pack(side="left", padx=8)
        row3 = ttk.Frame(info)
        row3.pack(fill="x", padx=6, pady=(2, 4))
        ttk.Label(row3, text="忘记密码？设为新密码：").pack(side="left")
        self.new_password = tk.StringVar()
        e = ttk.Entry(row3, textvariable=self.new_password, width=20, show="•")
        e.pack(side="left", padx=4)
        ttk.Button(row3, text="重置该账号密码", command=self._reset_password).pack(side="left", padx=4)
        ttk.Label(row3, text="（写 auth.db；重置后用新密码登录，原记录自动备份）", foreground="#666").pack(side="left", padx=4)

        # ---- 转换区 ----
        ttk.Label(self, text="③ 粘贴下面任意一种（自动识别）：\n"
                             "   A. poe.ninja 角色页链接（推荐，自动联网取最新数据，稀有物品词条最完整）\n"
                             "   B. poe.ninja 角色 API 的 JSON\n"
                             "   C. POB 导入代码（eNrt… 开头）").pack(anchor="w", **pad)
        self.code_box = tk.Text(self, height=7, wrap="char", font=("Consolas", 9))
        self.code_box.pack(fill="both", expand=False, **pad)

        btns = ttk.Frame(self)
        btns.pack(fill="x", **pad)
        self.btn_convert = ttk.Button(btns, text="④ 转换并写入收件箱", command=self._on_convert)
        self.btn_convert.pack(side="left", padx=4)
        ttk.Button(btns, text="清空输入", command=lambda: self.code_box.delete("1.0", "end")).pack(side="left", padx=4)

        ttk.Label(self, text="转换结果：").pack(anchor="w", **pad)
        self.result_box = tk.Text(self, height=14, wrap="word", font=("Microsoft YaHei UI", 10))
        self.result_box.pack(fill="both", expand=True, **pad)

        tip = ("⑤ 进游戏聊天框输入：/pob file buildN.json（N 见上方结果提示）\n"
               "⑥ 5 分钟内输入 Y（任意频道、全半角都可以）或 /pob confirm 确认 → 服务器原子替换 build 并踢下线重连\n"
               "（N 或 /pob cancel 取消；游戏内 /pob 可看帮助）")
        ttk.Label(self, text=tip, foreground="#555").pack(anchor="w", **pad)

    # ----- 数据与列表 -----

    def _reload_root(self, root=None):
        root = root or self.root_var.get().strip()
        try:
            self.accounts, self.chars = load_world(root)
        except Exception as e:
            self.accounts, self.chars = [], []
            self._log(f"读取数据失败：{e}\n")
        self._fill_accounts()
        self._account_chars, self.selected = [], None
        self._fill_account_chars()
        self._fill_global()
        self._update_info()
        if not self.chars:
            self._log(f"目录 {root} 下没有读到角色（characters.db 为空或路径不对）。\n")

    def _switch_mode(self):
        if self.mode_var.get() == "account":
            self.global_panel.pack_forget()
            self.account_panel.pack(fill="x", padx=6, pady=4)
        else:
            self.account_panel.pack_forget()
            self.global_panel.pack(fill="x", padx=6, pady=4)
        self._update_count()

    def _update_count(self):
        n_accounts, n_chars = len(self.accounts), len(self.chars)
        if self.mode_var.get() == "account":
            shown_a = self.account_list.size()
            shown_c = self.char_list.size()
            self.count_var.set(f"账号 {shown_a}/{n_accounts}　角色 {shown_c}/{n_chars}")
        else:
            self.count_var.set(f"匹配角色 {self.global_list.size()}/{n_chars}（账号总数 {n_accounts}）")

    def _fill_accounts(self):
        needle = self.account_filter.get().strip().lower()
        self.account_list.delete(0, "end")
        for a in self.accounts:
            if not needle or needle in a["Name"].lower():
                self.account_list.insert("end", f"{a['Name']}　({(a['CreatedUtc'] or '')[:10]})")
        self._update_count()

    def _on_account_selected(self):
        sel = self.account_list.curselection()
        if not sel:
            return
        needle = self.account_filter.get().strip().lower()
        shown = [a for a in self.accounts if not needle or needle in a["Name"].lower()]
        if sel[0] >= len(shown):
            return
        account = shown[sel[0]]
        self._account_chars = [c for c in self.chars if c["AccountId"] == account["Id"]]
        self._fill_account_chars()

    def _fill_account_chars(self):
        needle = self.char_filter.get().strip().lower()
        self.char_list.delete(0, "end")
        for c in self._account_chars:
            if not needle or needle in c["Name"].lower():
                cls = CLASS_NAMES.get(c["Class"], c["Class"])
                self.char_list.insert("end", f"{c['Name']}　{cls} Lv{c['Level']}　[{c['League']}]")
        self._update_count()

    def _fill_global(self):
        needle = self.global_search.get().strip().lower()
        self.global_list.delete(0, "end")
        for c in self.chars:
            if not needle or needle in c["Name"].lower() or needle in c["AccountName"].lower():
                cls = CLASS_NAMES.get(c["Class"], c["Class"])
                self.global_list.insert("end", f"{c['Name']}　{cls} Lv{c['Level']}　[{c['League']}]　账号: {c['AccountName']}")
        self._update_count()

    def _on_char_selected(self, widget):
        sel = widget.curselection()
        if not sel:
            return
        label = widget.get(sel[0])
        name = label.split("　")[0]
        match = next((c for c in self.chars if c["Name"] == name and
                      (self.mode_var.get() == "global" or c["AccountName"] == self._current_account_name())), None)
        if match is None:
            match = next((c for c in self.chars if c["Name"] == name), None)
        if match:
            self.selected = match
            self._update_info()

    def _current_account_name(self):
        sel = self.account_list.curselection()
        if not sel:
            return None
        needle = self.account_filter.get().strip().lower()
        shown = [a for a in self.accounts if not needle or needle in a["Name"].lower()]
        return shown[sel[0]]["Name"] if sel[0] < len(shown) else None

    def _update_info(self):
        c = self.selected
        if c is None:
            self.info_char.set("（未选择）")
            self.info_meta.set("")
            self.info_account.set("")
            return
        cls = CLASS_NAMES.get(c["Class"], c["Class"])
        self.info_char.set(c["Name"])
        dead = "　已永久死亡" if (c.get("HardcoreDeath") or {}).get("PermanentlyDead") else ""
        self.info_meta.set(f"{cls} Lv{c['Level']}　[{c['League']}]{dead}")
        self.info_account.set(c["AccountName"])

    def _copy_account(self):
        if self.selected:
            self.clipboard_clear()
            self.clipboard_append(self.selected["AccountName"])
            self._flash("账号名已复制。")

    def _flash(self, text):
        old = self.info_meta.get()
        self.info_meta.set(text)
        self.after(1500, lambda: self.info_meta.set(old))

    def _reset_password(self):
        if not self.selected:
            messagebox.showwarning("未选择", "先在上方选择一个角色（它决定了要重置哪个账号）。")
            return
        account_id = self.selected["AccountId"]
        account = next((a for a in self.accounts if a["Id"] == account_id), None)
        new_password = self.new_password.get()
        if account is None:
            messagebox.showerror("找不到账号", "该角色的账号记录不在 auth.db 里。")
            return
        if not new_password or len(new_password) < 4:
            messagebox.showwarning("密码太短", "密码至少 4 个字符（服务器的最低要求）。")
            return
        warn = ""
        if server_running(self.root_var.get().strip()):
            warn = "\n\n注意：检测到 GameServer 正在运行——现在写库可能被锁或需要重启服务器后才生效。"
        if not messagebox.askyesno(
                "确认重置密码",
                f"把账号「{account['Name']}」的密码重置为刚输入的新密码？\n"
                f"原账号记录会先备份到 data\\auth-backup\\。{warn}"):
            return
        paths = server_paths(self.root_var.get().strip())
        try:
            con = sqlite3.connect(f"file:{paths['authdb']}?mode=ro", uri=True)
            original = con.execute("SELECT account FROM accounts WHERE id=?", (account_id,)).fetchone()
            con.close()
        except sqlite3.Error as e:
            messagebox.showerror("读取失败", f"读取原账号记录失败：{e}")
            return
        if not original:
            messagebox.showerror("找不到账号", "auth.db 里没有这个账号。")
            return
        backup_dir = os.path.join(paths["data"], "auth-backup")
        try:
            os.makedirs(backup_dir, exist_ok=True)
            stamp = time.strftime("%Y%m%d-%H%M%S")
            with open(os.path.join(backup_dir, f"{account['Name']}-{stamp}.json"), "w", encoding="utf-8") as f:
                f.write(original[0])
        except OSError:
            pass  # 备份失败不阻断重置
        err = reset_password(self.root_var.get().strip(), account_id, new_password, original=original[0])
        if err:
            messagebox.showerror("重置失败", err)
            return
        self.new_password.set("")
        messagebox.showinfo("已重置", f"账号「{account['Name']}」的密码已重置。\n"
                                     f"用新密码登录即可（若服务器正在运行，可能需要重启服务器后生效）。")

    # ----- 转换（原有流程） -----

    def _pick_root(self):
        d = filedialog.askdirectory(initialdir=self.root_var.get() or DEFAULT_ROOT)
        if d:
            self.root_var.set(d)
            self._reload_root()

    def _log(self, text):
        self.result_box.delete("1.0", "end")
        self.result_box.insert("1.0", text)

    def _on_convert(self):
        char = self.selected
        if not char:
            messagebox.showwarning("缺少角色", "先在上方选择目标角色（按账号浏览或搜索全部角色）。")
            return
        raw = self.code_box.get("1.0", "end")
        item = classify_input(raw)
        if not item["text"].strip():
            messagebox.showwarning("空的输入", "请先粘贴 poe.ninja 链接 / JSON / POB 代码。")
            return
        root = self.root_var.get().strip()
        self.btn_convert.config(state="disabled")
        self._log(f"处理中…（目标：{char['Name']} @ {char['AccountName']}；识别输入、自检代码、调用服务器转换器，约 5~30 秒）\n")
        threading.Thread(target=self._convert_async, args=(root, char, item), daemon=True).start()

    def _convert_async(self, root, char, item):
        try:
            code, snapshot, err = resolve_input(item, root=root)
            if err:
                self.queue.put(f"输入解析失败：\n{err}\n")
                return
            if not code or len(code) < 50:
                self.queue.put("没有解析出有效的 POB 代码，请检查粘贴内容。\n")
                return
            note = (snapshot or {}).get("note") or ""
            err = self_test_code(snapshot["pob"] if snapshot else code)
            if err:
                self.queue.put(f"代码体检失败：{err}\n")
                return
            doc, err = run_converter(root, code, char, snapshot)
            if err:
                self.queue.put(f"转换失败：\n{err}\n")
                return
            same = [c for c in self.chars if c["AccountId"] == char["AccountId"]]
            n = (same.index(char) + 1) if char in same else 1
            fname = f"build{n}.json"
            paths = server_paths(root)
            os.makedirs(paths["inbox"], exist_ok=True)
            target = os.path.join(paths["inbox"], fname)
            with open(target, "w", encoding="utf-8") as f:
                f.write(json.dumps(doc, ensure_ascii=False))
            ws = doc.get("Warnings") or []
            text = (f"✔ 转换成功，已写入：{target}\n\n{describe_result(doc)}\n")
            if note:
                text += f"\n{note}"
            if doc.get("Summary"):
                text += f"\n转换器摘要：{doc['Summary']}"
            if ws:
                text += "\n\n⚠ 警告（部分内容未完全还原，不影响整体导入）：\n"
                for w in ws[:10]:
                    text += f"  · {w[:200]}\n"
                if len(ws) > 10:
                    text += f"  · …共 {len(ws)} 条\n"
            text += (f"\n>>> 现在进游戏（账号 {char['AccountName']}）输入：/pob file {fname}\n"
                     f">>> 预览后输入 Y 或 /pob confirm 确认（5 分钟内有效）。\n")
            self.queue.put(text)
        except Exception as e:
            self.queue.put(f"转换时发生异常：\n{type(e).__name__}: {e}\n")

    def _poll(self):
        try:
            while True:
                text = self.queue.get_nowait()
                self._log(text)
                self.btn_convert.config(state="normal")
        except queue.Empty:
            pass
        self.after(100, self._poll)


def main():
    App().mainloop()


if __name__ == "__main__":
    main()