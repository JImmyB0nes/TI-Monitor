"""Vorschaubilder der App (Design „Leitstand“) mit Demodaten, gerendert per Chromium.

Nachbildung von ConnectorWindow.xaml und SettingsWindow.xaml. Farben kommen direkt aus
ThemeService.cs, Linien-Symbole aus AppIcon.cs, Abstaende und Radien aus der XAML. Alle Namen,
Kartennummern und Zeiten sind erfunden.

Aufruf (im Repo-Hauptordner):
    pip install playwright
    python -m playwright install chromium
    python docs/tools/render-screenshots.py docs/assets
Optional CHROME_PATH setzen, sonst wird das Chromium von Playwright genutzt.
"""
import os
import re
import sys
from pathlib import Path

from playwright.sync_api import sync_playwright

ROOT = Path(__file__).resolve().parents[2]


# ---------------------------------------------------------------- Quellen aus dem Code

def load_palettes():
    text = (ROOT / "ThemeService.cs").read_text(encoding="utf-8")
    palettes = {}
    for name in ("Dark", "Light"):
        block = re.search(rf"{name} =\s*\[(.*?)\];", text, re.S).group(1)
        palettes[name.lower()] = dict(re.findall(r'\("(\w+)", "(#[0-9A-Fa-f]{6})"\)', block))
    return palettes


def load_icons():
    text = (ROOT / "AppIcon.cs").read_text(encoding="utf-8")
    consts = {}
    for m in re.finditer(r'private const string (\w+) =\s*((?:"[^"]*"\s*\+?\s*)+);', text):
        consts[m.group(1)] = "".join(re.findall(r'"([^"]*)"', m.group(2)))
    icons = {}
    for key, const in re.findall(r'\["(\\u[0-9A-Fa-f]{4}|\w+)"\]\s*=\s*(\w+)', text):
        icons[key.lower()] = consts.get(const, "")
    return icons


PALETTES = load_palettes()
ICONS = load_icons()


def icon(code, size=16, color="var(--muted)", width=None):
    # Codes kommen als Zeichen (U+E968) oder als Text "\\uE968" – beides auf den Schluessel aus AppIcon.cs abbilden.
    key = "\\u%04x" % ord(code) if len(code) == 1 else code.lower()
    d = ICONS.get(key, "")
    if not d:
        raise KeyError(f"Symbol fehlt in AppIcon.cs: {code!r}")
    sw = width or max(1.25, min(2.25, size / 11))
    # AppIcon zeichnet auf 24er-Raster und skaliert die Geometrie; die Strichstaerke bleibt in Pixeln.
    sw24 = sw * 24 / size
    return (f'<svg class="ic" width="{size}" height="{size}" viewBox="0 0 24 24" fill="none" stroke="{color}" '
            f'stroke-width="{sw24:.2f}" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="{d}"/></svg>')


# Fluent-Codes, wie sie in XAML/Code stehen
CONNECTOR, CARD, TERMINAL, CERT, OVERVIEW, BELL, HISTORY, PULSE, SLIDERS = (
    r"", r"", r"", r"", r"", r"", r"", r"", r"")
CHECK, CROSS, WARN, INFO, REFRESH, COPY, CLOCK, CAL, MOON, SUN = (
    r"", r"", r"", r"", r"", r"", r"", r"", r"", r"")
GLOBE, POWER, DOWNLOAD, EXIT, LISTCHECK, KEY = (r"", r"", r"", r"", r"", r"")


# ---------------------------------------------------------------- Grundgeruest

def css(theme):
    p = PALETTES[theme]
    vars_ = "".join(f"--{k}:{v};" for k, v in {
        "win": p["WindowBackground"], "card": p["CardBackground"], "text": p["TextMain"], "muted": p["TextMuted"],
        "border": p["BorderSubtle"], "chip": p["ChipBackground"], "accent": p["AccentButtonBackground"],
        "accentFg": p["AccentButtonForeground"], "btn": p["ButtonBackground"], "btnFg": p["ButtonForeground"],
        "btnBorder": p["ButtonBorder"], "header": p["HeaderBackground"], "ok": p["StatusOk"],
        "partial": p["StatusPartial"], "outage": p["StatusOutage"], "maint": p["StatusMaintenance"],
        "okS": p["StatusOkSurface"], "okB": p["StatusOkBorder"], "partS": p["StatusPartialSurface"],
        "partB": p["StatusPartialBorder"], "outS": p["StatusOutageSurface"], "outB": p["StatusOutageBorder"],
        "maintS": p["StatusMaintenanceSurface"], "maintB": p["StatusMaintenanceBorder"], "empty": p["StatusEmpty"],
        "iconBg": p["AppIconCircleBackground"], "iconFg": p["AppIconForeground"],
        "titlebar": "#1f1f1f" if theme == "dark" else "#f3f3f3", "titleFg": "#ffffff" if theme == "dark" else "#1f1f1f",
    }.items())
    return f"""
:root{{{vars_}}}
*{{box-sizing:border-box}}
html,body{{margin:0;background:transparent}}
body{{font-family:Inter,'Segoe UI',sans-serif;font-size:13px;color:var(--text);-webkit-font-smoothing:antialiased}}
.mono{{font-family:'JetBrains Mono','Cascadia Mono',Consolas,monospace}}
.ic{{display:block;flex:none}}
.frame{{background:var(--win);border:1px solid rgba(0,0,0,.35);border-radius:8px;overflow:hidden;display:flex;flex-direction:column}}
.titlebar{{height:32px;background:var(--titlebar);color:var(--titleFg);display:flex;align-items:center;padding-left:12px;font-size:12px;flex:none}}
.titlebar .ctl{{margin-left:auto;display:flex}}
.titlebar .ctl span{{width:46px;height:32px;display:flex;align-items:center;justify-content:center;opacity:.8;font-size:13px}}
.btn{{height:32px;padding:0 13px;border-radius:6px;border:1px solid var(--btnBorder);background:var(--btn);color:var(--btnFg);display:inline-flex;align-items:center;gap:8px;font-size:13px;white-space:nowrap}}
.btn.accent{{background:var(--accent);color:var(--accentFg);border-color:var(--accent);font-weight:600}}
.panel{{background:var(--card);border:1px solid var(--border);border-radius:10px;padding:16px 18px}}
.tile{{width:32px;height:32px;border-radius:8px;background:var(--iconBg);display:flex;align-items:center;justify-content:center;flex:none}}
.h-title{{font-size:19px;font-weight:600}}
.h-hint{{color:var(--muted);margin:4px 0 14px}}
.sec{{font-size:14px;font-weight:600}}
.small{{font-size:12px;color:var(--muted)}}
.badge{{border-radius:4px;padding:2px 7px;font-size:11px;background:var(--chip);color:var(--muted);white-space:nowrap}}
.x{{width:28px;height:28px;border-radius:8px;display:flex;align-items:center;justify-content:center;flex:none}}
"""


def page(theme, body, width, height):
    return f"""<!doctype html><html lang="de"><head><meta charset="utf-8"><style>{css(theme)}</style></head>
<body><div class="frame" style="width:{width}px;height:{height}px">{body}</div></body></html>"""


def titlebar(title):
    return f"""<div class="titlebar">{icon(CONNECTOR, 14, 'var(--iconFg)')}<span style="margin-left:10px">{title}</span>
<div class="ctl"><span>&#8211;</span><span>&#9633;</span><span>&#10005;</span></div></div>"""


# ---------------------------------------------------------------- Konnektor-Fenster

NAV = [("Übersicht", OVERVIEW, None), ("Karten", CARD, 4), ("Terminals", TERMINAL, 2), ("Zertifikate", CERT, None),
       ("Ereignisse", BELL, None), ("Verlauf", HISTORY, None), ("Diagnose", PULSE, None), ("Verbindung", SLIDERS, None)]


def header(active, theme):
    tabs = ""
    for name, code, count in NAV:
        sel = name == active
        color = "var(--iconFg)" if sel else "var(--muted)"
        badge = (f'<span style="margin-left:8px;min-width:20px;height:18px;border-radius:9px;background:var(--iconBg);'
                 f'color:var(--iconFg);font-size:11px;font-weight:600;display:inline-flex;align-items:center;justify-content:center;padding:0 6px">{count}</span>') if count else ""
        tabs += (f'<div style="position:relative;padding:8px 11px;margin-right:2px;border-radius:6px;display:flex;align-items:center;'
                 f'background:{"var(--chip)" if sel else "transparent"};color:{"var(--text)" if sel else "var(--muted)"};'
                 f'font-weight:{600 if sel else 400}">{icon(code, 15, color)}<span style="margin-left:8px">{name}</span>{badge}'
                 + (f'<span style="position:absolute;left:10px;right:10px;bottom:-10px;height:2px;border-radius:1px;background:var(--accent)"></span>' if sel else "")
                 + "</div>")
    toggle = SUN if theme == "dark" else MOON
    return f"""<div style="background:var(--header);border-bottom:1px solid var(--border);padding:9px 20px;display:flex;align-items:center;flex:none">
  <div style="display:flex;align-items:center;margin-right:22px">
    <div class="tile" style="width:28px;height:28px;border-radius:7px">{icon(CONNECTOR, 16, 'var(--iconFg)')}</div>
    <span style="font-weight:600;font-size:13.5px;margin-left:10px">TI-MONITOR</span>
    <span class="mono small" style="margin-left:8px;font-size:11.5px">v1.1.0</span>
  </div>
  <div style="display:flex;align-items:center;flex:1;min-width:0;overflow:hidden">{tabs}</div>
  <div class="x" style="width:34px;height:34px;margin-left:12px">{icon(toggle, 16)}</div>
</div>"""


def kpi(label, value, led=None):
    dot = ""
    if led:
        dot = (f'<span style="width:8px;height:8px;border-radius:4px;background:var(--{led});margin-right:9px;'
               f'box-shadow:0 0 8px var(--{led})"></span>')
    return f"""<div style="background:var(--card);padding:12px 16px">
  <div style="font-size:10.5px;font-weight:600;color:var(--muted);letter-spacing:.02em">{label.upper()}</div>
  <div style="display:flex;align-items:center;margin-top:6px">{dot}<span class="mono" style="font-size:17px">{value}</span></div>
</div>"""


def status_banner(title, detail, state="ok"):
    glyph = CHECK if state == "ok" else WARN
    cells = "".join([kpi("Erreichbar", "ja", "ok"), kpi("VPN TI", "online", "ok"), kpi("VPN SIS", "offline", "partial"),
                     kpi("Live-Ereignisse", "aktiv", "ok"), kpi("Karten", "4"), kpi("Terminals", "2")])
    return f"""<div style="margin:16px 20px 0;background:var(--{state}S);border:1px solid var(--{state}B);border-radius:10px;overflow:hidden;flex:none">
  <div style="display:flex;align-items:center;padding:12px 16px">
    <div style="width:34px;height:34px;border-radius:8px;background:var(--card);border:1px solid var(--{state}B);display:flex;align-items:center;justify-content:center;margin-right:14px">{icon(glyph, 18, f'var(--{state})', 2.2)}</div>
    <div style="flex:1;min-width:0"><div style="font-size:16px;font-weight:600">{title}</div><div class="small" style="font-size:12.5px;margin-top:2px">{detail}</div></div>
    <div style="display:flex;align-items:center;gap:8px;margin-left:16px">
      <span class="mono small" style="font-size:11.5px;margin-right:6px">Abruf 14:02:18 · nächster 14:07:18</span>
      <span class="btn">{icon(COPY, 14, 'var(--btnFg)')}Bericht</span>
      <span class="btn">{icon(SLIDERS, 14, 'var(--btnFg)')}Einstellungen</span>
      <span class="btn accent">{icon(REFRESH, 14, 'var(--accentFg)')}Jetzt abfragen</span>
    </div>
  </div>
  <div style="display:grid;grid-template-columns:repeat(6,1fr);gap:1px;background:var(--border);border-top:1px solid var(--border)">{cells}</div>
</div>"""


def footer(left, right):
    return f"""<div style="margin-top:auto;border-top:1px solid var(--border);background:var(--header);padding:8px 20px;display:flex;align-items:center;flex:none">
  {icon(CLOCK, 12)}<span class="small" style="margin-left:8px">{left}</span><span class="small" style="margin-left:18px">{right}</span>
  <span class="btn" style="margin-left:auto;height:30px;min-width:96px;justify-content:center">Schließen</span>
</div>"""


def connector_window(theme, active, content, title="Konnektor: alles in Ordnung", detail="RISE Konnektor · Praxis Dr. Muster · Stand 14:02:18 Uhr"):
    body = (titlebar("Konnektor") + header(active, theme) + status_banner(title, detail)
            + f'<div style="flex:1;min-height:0;overflow:hidden;padding:16px 20px 0">{content}</div>'
            + footer("Letzter Abruf: 25.11.2026 14:02:18", "MQTT: 32 Sensoren · 14:02   ·   RISE Konnektor · Firmware 5.1.2"))
    return page(theme, body, 1180, 860)


LANES = [("Erreichbar", "o" * 24), ("VPN TI", "o" * 24), ("VPN SIS", "o" * 18 + "w" * 6),
         ("SMC-B", "o" * 24), ("HBA", "-" * 7 + "o" * 11 + "-" * 6)]


def overview(theme):
    lanes = ""
    for name, pattern in LANES:
        bars = "".join(
            f'<span style="height:20px;border-radius:3px;background:var(--{ {"o": "ok", "w": "partial", "x": "outage"}.get(c, "chip") })"></span>'
            for c in pattern)
        lanes += (f'<div style="display:grid;grid-template-columns:96px 1fr;gap:12px;align-items:center;margin-bottom:8px">'
                  f'<span class="small">{name}</span><div style="display:grid;grid-template-columns:repeat(24,1fr);gap:3px">{bars}</div></div>')
    hours = '<div style="display:grid;grid-template-columns:96px 1fr;gap:12px"><span></span><div class="small mono" style="display:flex;justify-content:space-between;font-size:10.5px"><span>15:00</span><span>21:00</span><span>03:00</span><span>09:00</span><span>14:00</span></div></div>'

    def alert(title, body, key, glyph):
        surf, brd = (f"var(--{key}S)", f"var(--{key}B)") if key else ("var(--chip)", "var(--border)")
        col = f"var(--{key})" if key else "var(--muted)"
        return (f'<div style="background:{surf};border:1px solid {brd};border-radius:12px;padding:12px 14px;margin-bottom:8px;display:flex;gap:12px">'
                f'{icon(glyph, 16, col)}<div style="flex:1;min-width:0"><div style="font-weight:600">{title}</div>'
                f'<div class="small" style="margin-top:3px">{body}</div></div><div class="x" style="margin:-4px -6px 0 0">{icon(CROSS, 12)}</div></div>')

    info = "".join(
        f'<div style="background:var(--chip);border-radius:8px;padding:9px 12px"><div class="small" style="font-size:11px">{k}</div>'
        f'<div style="margin-top:2px;font-weight:500">{v}</div></div>'
        for k, v in [("Hersteller", "RISE"), ("Produkt", "RISE Konnektor"), ("Firmware", "5.1.2"), ("Hardware", "2.0.0"),
                     ("TLS-Pflicht", "ja"), ("Zeitabweichung", "+2 s"), ("Laufzeit gSMC-K", "bis 20.10.2028"), ("Dienste", "12")])
    return f"""
<div class="h-title">Übersicht</div><div class="h-hint">Zustand, gesteckte Karte und Eckdaten des Konnektors auf einen Blick.</div>
<div style="display:grid;grid-template-columns:2fr 1fr;gap:14px;align-items:start;margin-bottom:24px">
  <div class="panel">
    <div style="display:flex;align-items:center;margin-bottom:16px">
      <div class="tile" style="margin-right:14px">{icon(HISTORY, 16, 'var(--iconFg)')}</div>
      <div style="flex:1"><div class="sec">Letzte 24 Stunden</div><div class="small">Je Balken eine Stunde – grün in Ordnung, gelb zeitweise, rot gestört.</div></div>
      <div style="text-align:right"><div class="mono" style="font-size:18px;font-weight:600">100 %</div><div class="small" style="font-size:11px">erreichbar</div></div>
    </div>
    {lanes}{hours}
  </div>
  <div class="panel">
    <div style="display:flex;align-items:center;margin-bottom:14px"><div class="tile" style="margin-right:14px;background:var(--partS)">{icon(WARN, 16, 'var(--partial)')}</div><div class="sec">Hinweise</div></div>
    {alert("VPN SIS offline", "Seit 08:12 Uhr. Betrifft nur den Internetzugang über den Konnektor.", "partial", WARN)}
    {alert("gSMC-KT läuft in 41 Tagen ab", "Terminal Empfang · gültig bis 05.01.2027.", "partial", WARN)}
    {alert("Teilabfrage fehlgeschlagen", "Zertifikat HBA: 4003 – keine User-ID angegeben.", None, INFO)}
  </div>
</div>
<div class="panel" style="display:flex;align-items:center;padding:14px 20px;margin-bottom:14px">
  <div style="width:44px;height:44px;border-radius:12px;border:1px solid var(--okB);background:var(--okS);display:flex;align-items:center;justify-content:center;margin-right:16px">{icon(CARD, 22, 'var(--ok)')}</div>
  <div style="flex:1"><div class="small" style="font-size:11px;font-weight:600">Gesteckte Karte</div><div style="font-size:16px;font-weight:600;margin-top:2px">SMC-B gesteckt</div><div class="small" style="margin-top:2px">im Kartenterminal Empfang · Slot 1</div></div>
  <div style="text-align:right"><div style="font-size:12px">seit 6 Tagen</div><div class="small" style="font-size:11px;margin-top:2px">laut Abruf</div></div>
</div>
<div class="panel">
  <div style="display:flex;align-items:center;margin-bottom:14px"><div class="tile" style="margin-right:14px">{icon(CONNECTOR, 16, 'var(--iconFg)')}</div><div><div class="sec">Konnektor</div><div class="small">Aus connector.sds und GetResourceInformation</div></div></div>
  <div style="display:grid;grid-template-columns:repeat(4,1fr);gap:10px">{info}</div>
</div>"""


CERTS = [
    ("gSMC-KT", "Terminal Empfang", "C.SMKT.AUT · Kartenterminal Empfang", 41, "05.01.2027", CARD, False),
    ("Clientsystem", "Arbeitsplatz Empfang", "Hinterlegt · CN=Arbeitsplatz Empfang", 156, "30.04.2027", CERT, True),
    ("Clientsystem", "TI-Monitor", "TLS-Zertifikat der App (P12)", 212, "25.06.2027", CERT, False),
    ("Konnektor", "RISE Konnektor", "TLS-Zertifikat der gSMC-K · Laufzeitende des Konnektors", 694, "20.10.2028", CONNECTOR, False),
    ("SMC-B", "Praxis Dr. Muster", "C.HCI.AUT · Empfang, Slot 1", 1047, "07.10.2029", CARD, False),
    ("HBA", "Dr. med. Erika Muster", "C.HP.QES · Sprechzimmer 1, Slot 1", 1460, "24.11.2030", CARD, False),
]


def certificates(theme):
    rows = ""
    for i, (kind, title, sub, days, until, glyph, removable) in enumerate(CERTS):
        key = "outage" if days <= 7 else "partial" if days <= 30 else "maint" if days <= 90 else "ok"
        pct = max(1.5, min(100, days / (5 * 365.25) * 100))
        color = f"var(--{key})" if days <= 30 else "var(--text)"
        remove = f'<div class="x" style="margin-left:12px">{icon(CROSS, 12)}</div>' if removable else '<div style="width:40px"></div>'
        rows += f"""<div style="display:flex;align-items:center;padding:12px 16px;{'border-top:1px solid var(--border);' if i else ''}">
  <div style="width:34px;height:34px;border-radius:9px;border:1px solid var(--{key}B);background:var(--{key}S);display:flex;align-items:center;justify-content:center;margin-right:12px">{icon(glyph, 16, f'var(--{key})')}</div>
  <div style="flex:1;min-width:0"><div style="font-weight:600;font-size:13.5px">{title}</div><div class="small" style="white-space:nowrap;overflow:hidden;text-overflow:ellipsis">{sub}</div></div>
  <span class="badge" style="margin:0 16px 0 12px">{kind}</span>
  <div style="width:190px"><div style="display:flex;align-items:flex-end"><span style="font-weight:600;font-size:13.5px;color:{color}">{days} Tage</span><span class="small" style="margin-left:auto">bis {until}</span></div>
  <div style="height:5px;border-radius:3px;background:var(--chip);margin-top:6px"><div style="height:5px;border-radius:3px;width:{pct:.1f}%;background:var(--{key})"></div></div></div>
  {remove}
</div>"""
    return f"""
<div style="display:flex;align-items:flex-start">
  <div style="flex:1"><div class="h-title">Zertifikate</div><div class="h-hint">Ablauf von Konnektor (gSMC-K), SMC-B, HBA, gSMC-KT und Clientsystem-Zertifikaten. Warnstufen: 90, 30 und 7 Tage vor Ablauf.</div></div>
  <span class="btn" style="margin:2px 0 0 16px;height:36px">{icon(CAL, 14, 'var(--btnFg)')}Ablaufkalender (.ics)</span>
  <span class="btn" style="margin:2px 0 0 10px;height:36px">{icon(CERT, 14, 'var(--btnFg)')}Zertifikat hinzufügen</span>
</div>
<div style="background:var(--card);border:1px solid var(--border);border-radius:12px">{rows}</div>"""


def cards(theme):
    items = [("Praxis Dr. Muster", "SMC-B", "Empfang · Slot 1", "ok", "verifiziert", 0.57, True),
             ("Dr. med. Erika Muster", "HBA", "Sprechzimmer 1 · Slot 1", "partial", "nicht verifiziert", 0.80, False),
             ("Terminal Empfang", "gSMC-KT", "Empfang · Slot 3", "ok", "", 0.02, False),
             ("eGK", "eGK", "Empfang · Slot 2", None, "", 0, False)]
    rows = ""
    for name, kind, where, state, pin, frac, sel in items:
        dot = f'<span style="position:absolute;right:-3px;bottom:-3px;width:12px;height:12px;border-radius:6px;background:var(--{state});border:2px solid var(--card)"></span>' if state else ""
        tone = f"var(--{state})" if state else "var(--muted)"
        pinb = f'<span class="badge" style="background:var(--{state}S);color:var(--{state});margin-left:6px">{pin}</span>' if pin else ""
        bar = f'<div style="height:4px;border-radius:2px;background:var(--chip);margin-top:8px"><div style="height:4px;border-radius:2px;width:{frac*100:.0f}%;background:var(--ok)"></div></div>' if frac else ""
        rows += f"""<div style="display:flex;gap:12px;padding:12px;border-radius:10px;margin-bottom:6px;border:1px solid {'var(--accent)' if sel else 'transparent'};background:{'var(--chip)' if sel else 'transparent'}">
  <div style="position:relative;width:40px;height:40px;border-radius:12px;background:var(--chip);border:1px solid var(--border);display:flex;align-items:center;justify-content:center;flex:none">{icon(CARD, 17, tone)}{dot}</div>
  <div style="flex:1;min-width:0"><div style="font-weight:600">{name}</div><div style="margin-top:4px;display:flex;align-items:center"><span class="badge">{kind}</span><span class="small" style="margin-left:6px">{where}</span></div>
  <div style="margin-top:6px">{pinb.replace('margin-left:6px', '') if pin else ''}</div>{bar}</div></div>"""

    def prop(k, v, mono=False):
        return f'<div style="background:var(--chip);border-radius:8px;padding:10px 12px"><div class="small" style="font-size:11px">{k}</div><div class="{"mono" if mono else ""}" style="margin-top:3px">{v}</div></div>'

    pins = "".join(f"""<div style="display:flex;align-items:center;padding:12px 16px;{'border-top:1px solid var(--border);' if i else ''}">
  <div style="display:flex;align-items:center;width:110px">{icon(KEY, 13)}<span style="margin-left:8px;font-weight:600">{p}</span></div>
  <span class="badge" style="background:var(--{k}S);color:var(--{k})">{s}</span></div>"""
                   for i, (p, s, k) in enumerate([("PIN.SMC", "verifiziert ✓", "ok")]))
    return f"""
<div class="h-title">Karten</div><div class="h-hint">SMC-B, HBA, gSMC-KT und eGK – PIN-Status und Zertifikate (nur lesend).</div>
<div style="display:grid;grid-template-columns:300px 1fr;gap:16px;align-items:start">
  <div class="panel" style="padding:12px 10px"><div class="small" style="font-size:11px;font-weight:600;margin:0 0 8px 12px;display:flex">Gesteckte Karten<span style="margin-left:auto;margin-right:8px">4 gesteckt</span></div>{rows}</div>
  <div class="panel" style="padding:22px 24px">
    <div style="display:flex;align-items:center;margin-bottom:18px">
      <div style="position:relative;width:56px;height:56px;border-radius:16px;background:var(--okS);border:1px solid var(--okB);display:flex;align-items:center;justify-content:center;margin-right:16px">{icon(CARD, 24, 'var(--ok)')}</div>
      <div style="flex:1"><span class="badge">SMC-B</span><div style="font-size:19px;font-weight:600;margin-top:4px">Praxis Dr. Muster</div><div class="small">Empfang · Slot 1</div></div>
      <span class="badge" style="background:var(--okS);color:var(--ok);font-size:12px;padding:4px 10px">verifiziert</span>
    </div>
    <div class="sec" style="font-size:12px;color:var(--muted);margin-bottom:8px">Eigenschaften</div>
    <div style="display:grid;grid-template-columns:1fr 1fr;gap:10px;margin-bottom:18px">
      {prop("ICCSN", "80276002711611083818", True)}{prop("Telematik-ID", "5-2-123456789", True)}
      {prop("Gesteckt seit", "19.11.2026 07:31")}{prop("COS", "4.5.0")}
      {prop("Rolle", "Betriebsstätte Arzt")}{prop("Schlüssel", "C.HCI.AUT · ECC")}
    </div>
    <div class="sec" style="font-size:12px;color:var(--muted);margin-bottom:8px">PIN-Status</div>
    <div style="background:var(--card);border:1px solid var(--border);border-radius:12px;margin-bottom:18px">{pins}</div>
    <div class="sec" style="font-size:12px;color:var(--muted);margin-bottom:8px">Aktionen</div>
    <div style="display:flex;gap:8px"><span class="btn">{icon(LISTCHECK, 14, 'var(--btnFg)')}Zertifikat online prüfen (OCSP)</span><span class="btn">{icon(CERT, 14, 'var(--btnFg)')}Alle Zertifikate lesen</span><span class="btn">{icon(REFRESH, 14, 'var(--btnFg)')}PIN-Status neu lesen</span></div>
  </div>
</div>"""


# ---------------------------------------------------------------- Einstellungen und Tray-Menue

def settings(theme):
    tabs = "".join(
        f'<div style="position:relative;padding:10px 14px;margin-right:6px;display:flex;align-items:center;gap:8px;'
        f'color:{"var(--text)" if i == 0 else "var(--muted)"};font-weight:{600 if i == 0 else 400};font-size:13.5px">'
        f'{icon(code, 15, "var(--text)" if i == 0 else "var(--muted)")}{name}'
        + ('<span style="position:absolute;left:10px;right:10px;bottom:-1px;height:3px;border-radius:2px;background:var(--accent)"></span>' if i == 0 else "")
        + "</div>"
        for i, (name, code) in enumerate([("Allgemein", SLIDERS), ("Benachrichtigungen", BELL), ("Konnektor", CONNECTOR), ("Updates", DOWNLOAD)]))

    def card(code, title, hint, body):
        return f"""<div class="panel" style="margin-bottom:14px;padding:16px 18px">
  <div style="display:flex;align-items:center;margin-bottom:12px">{icon(code, 20, 'var(--text)')}<div style="margin-left:12px"><div style="font-size:15px;font-weight:600">{title}</div><div class="small">{hint}</div></div></div>{body}</div>"""

    def radio(label, on):
        return (f'<div style="display:flex;align-items:center;gap:10px;margin:8px 0"><span style="width:18px;height:18px;border-radius:9px;'
                f'border:{"5px solid var(--accent)" if on else "1.5px solid var(--btnBorder)"}"></span>{label}</div>')

    def check(label, on):
        tick = icon(CHECK, 12, "var(--accentFg)", 2.2) if on else ""
        return (f'<div style="display:flex;align-items:center;gap:10px;margin:8px 0"><span style="width:18px;height:18px;border-radius:4px;display:flex;align-items:center;justify-content:center;'
                f'background:{"var(--accent)" if on else "transparent"};border:{"none" if on else "1.5px solid var(--btnBorder)"}">{tick}</span>{label}</div>')

    body = (titlebar("Einstellungen") + f"""<div style="padding:24px;display:flex;flex-direction:column;flex:1;min-height:0">
  <div style="font-size:24px;font-weight:600">Einstellungen</div><div class="small" style="margin:4px 0 18px;font-size:13px">Allgemein, Benachrichtigungen, Konnektor und Updates</div>
  <div style="display:flex;border-bottom:1px solid var(--border)">{tabs}</div>
  <div style="padding-top:16px">
    {card(GLOBE, "Sprache", "Sprache der Oberfläche auswählen", radio("Automatisch (Windows-Systemsprache)", True) + radio("Deutsch", False) + radio("English", False))}
    {card(MOON, "Darstellung", "Oberfläche der Anwendung", check("Dunkelmodus", theme == "dark"))}
    {card(POWER, "Start", "Beim Anmelden automatisch starten (mit --tray)", check("Mit Windows starten", True))}
  </div>
  <div style="margin-top:auto;display:flex"><span class="btn" style="margin-left:auto;height:38px;min-width:110px;justify-content:center">Schließen</span></div>
</div>""")
    return page(theme, body, 643, 720)


def tray_menu():
    p = PALETTES["light"]
    items = [(CONNECTOR, "Konnektor anzeigen", True), (REFRESH, "Jetzt abfragen", False), None,
             (DOWNLOAD, "Update 1.2.0 installieren", False), (LISTCHECK, "Updates prüfen", False),
             (SLIDERS, "Einstellungen…", False), (INFO, "Über TI-Monitor…", False), None,
             (POWER, "Autostart: an", False), (BELL, "Benachrichtigungen: an", False), None, (EXIT, "Beenden", False)]
    rows = ""
    for it in items:
        if it is None:
            rows += '<div style="height:1px;background:#e5e5e5;margin:4px 8px"></div>'
            continue
        code, label, bold = it
        rows += (f'<div style="display:flex;align-items:center;gap:12px;padding:7px 14px 7px 10px;border-radius:4px;{"background:#eef4fb;" if bold else ""}'
                 f'font-weight:{600 if bold else 400}">{icon(code, 16, "#334155")}<span>{label}</span></div>')
    body = f"""<div style="padding:28px 28px 70px 28px;background:linear-gradient(160deg,#1e3a5f,#0f766e)">
  <div style="width:290px;background:#f9f9f9;border:1px solid #d4d4d4;border-radius:8px;padding:5px;box-shadow:0 8px 28px rgba(0,0,0,.28);font-size:13px;color:#1f1f1f">{rows}</div>
</div>"""
    return f"""<!doctype html><html lang="de"><head><meta charset="utf-8"><style>{css('light')}</style></head><body style="width:346px">{body}</body></html>"""


# ---------------------------------------------------------------- Rendern

SHOTS = {
    "uebersicht-dunkel.png": lambda: connector_window("dark", "Übersicht", overview("dark")),
    "uebersicht-hell.png": lambda: connector_window("light", "Übersicht", overview("light")),
    "zertifikate-dunkel.png": lambda: connector_window("dark", "Zertifikate", certificates("dark")),
    "karten-hell.png": lambda: connector_window("light", "Karten", cards("light")),
    "einstellungen-dunkel.png": lambda: settings("dark"),
    "tray-menue.png": tray_menu,
}


def main():
    out = Path(sys.argv[1] if len(sys.argv) > 1 else "docs/assets")
    out.mkdir(parents=True, exist_ok=True)
    launch = {"executable_path": os.environ["CHROME_PATH"]} if os.environ.get("CHROME_PATH") else {}
    with sync_playwright() as pw:
        browser = pw.chromium.launch(**launch)
        page_ = browser.new_page(device_scale_factor=2, viewport={"width": 1400, "height": 1000})
        for name, build in SHOTS.items():
            page_.set_content(build(), wait_until="load")
            page_.evaluate("document.fonts.ready")
            target = page_.locator(".frame") if page_.locator(".frame").count() else page_.locator("body > div")
            target.first.screenshot(path=str(out / name), omit_background=True)
            print("geschrieben:", out / name)
        browser.close()


if __name__ == "__main__":
    main()
