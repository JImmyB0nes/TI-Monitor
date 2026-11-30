/**
 * TI-Monitor-Karte für Home Assistant.
 * Eine Datei, kein Build. Erscheint im Dialog „Karte hinzufügen“.
 * Copyright (c) 2026 Randy Carter, MIT License.
 */

const CARD_VERSION = "1.4.0";

const TONES = new Set(["ok", "soon", "warn", "bad", "muted", "accent"]);
const GROUPS = ["state", "cards", "terminals", "certs", "system", "other"];

// Ein Kartenterminal fuehrt zwei Entitaeten: die eine nennt Hersteller, Produkt und
// Firmware mit, die andere sagt nur, ob es gerade antwortet. Beides gehoert zu
// derselben Zeile – die Karte fuehrt sie zusammen, damit nicht zweimal dasselbe Geraet steht.
const TERMINAL_KEY = /^terminal_(.+?)(?:_verbunden)?$/;

const GROUP_KEYS = {
  state: ["status", "erreichbar", "vpn_ti", "vpn_sis", "betriebsfehler", "live_ereignisse"],
  cards: ["karten", "terminals", "smcb_gesteckt", "smcb_pin"],
  system: ["firmware", "letzter_abruf", "app_lebenszeichen"],
};

const TILES = ["erreichbar", "vpn_ti", "vpn_sis", "betriebsfehler"];
const STATS = ["karten", "terminals", "smcb_gesteckt", "smcb_pin"];
const SYSTEM = ["live_ereignisse", "firmware", "letzter_abruf", "app_lebenszeichen"];
const COLUMN_ORDER = ["status", "vpn_ti", "vpn_sis", "smcb", "pin", "faults", "cert"];
const DEFAULT_COLUMNS = ["status", "vpn_ti", "vpn_sis", "smcb", "cert"];

const ICONS = {
  status: "mdi:shield-check",
  erreichbar: "mdi:server-network",
  vpn_ti: "mdi:vpn",
  vpn_sis: "mdi:web",
  betriebsfehler: "mdi:alert-circle-outline",
  karten: "mdi:card-account-details",
  terminals: "mdi:credit-card-wireless",
  smcb_gesteckt: "mdi:card-account-details-outline",
  smcb_pin: "mdi:form-textbox-password",
  live_ereignisse: "mdi:bell-ring",
  firmware: "mdi:chip",
  letzter_abruf: "mdi:clock-check-outline",
  app_lebenszeichen: "mdi:heart-pulse",
};

const STR = {
  de: {
    tagline: "Telematikinfrastruktur",
    pick: "Wähle in den Karteneinstellungen die Praxis.",
    missing: "Diese Praxis ist nicht vorhanden.",
    none: "Keine Entität ausgewählt. Setze in den Karteneinstellungen die Haken.",
    unavailable: "Nicht verfügbar",
    unknown: "Unbekannt",
    offlineTitle: "Nicht verfügbar",
    offlineBody: "Der Praxisrechner meldet sich nicht. Die App ist beendet oder der PC ist aus.",
    connected: "Verbunden",
    disconnected: "Getrennt",
    inserted: "Eingesteckt",
    removed: "Gezogen",
    validUntil: "gültig bis",
    tries: (n) => `${n} Versuche übrig`,
    separated: (n) => (n === 1 ? "1 getrennt" : `${n} getrennt`),
    overdue: (n) => `${n} d überfällig`,
    certs: "Zertifikate",
    terminals: "Kartenterminals",
    system: "System",
    more: "Weitere",
    practice: "Praxis",
    choose: "Praxis wählen",
    hooks: "Haken ein, dann erscheint die Entität auf der Karte.",
    hint: "Alle zeigt auch Sensoren, die später dazukommen. Änderst du einen einzelnen Haken, bleibt es bei genau dieser Liste.",
    all: "Alle",
    noneBtn: "Keine",
    noDevice: "Kein TI-Monitor-Gerät gefunden. In der App unter Verbindung → Home Assistant senden, dann neu laden.",
    gone: "Die gewählte Praxis ist nicht mehr da.",
    count: (on, total) => `${on} von ${total}`,
    practiceCount: (n) => (n === 1 ? "1 Praxis" : `${n} Praxen`),
    allOk: "Alles in Ordnung",
    issues: (n) => (n === 1 ? "1 Hinweis" : `${n} Hinweise`),
    nonePractices: "Keine Praxis ausgewählt. Setze in den Karteneinstellungen die Haken.",
    columnsTitle: "Anzeigen",
    hooksPractices: "Haken ein, dann erscheint die Praxis in der Liste.",
    hintPractices: "Alle zeigt auch Praxen, die später dazukommen. Änderst du einen einzelnen Haken, bleibt es bei genau dieser Liste.",
    columns: {
      status: "Status",
      vpn_ti: "VPN TI",
      vpn_sis: "VPN SIS",
      smcb: "SMC-B",
      pin: "SMC-B-PIN",
      faults: "Betriebsfehler",
      cert: "Nächstes Zertifikat",
    },
    groups: {
      state: "Zustand",
      cards: "Karten und PIN",
      terminals: "Kartenterminals",
      certs: "Zertifikate",
      system: "System",
      other: "Weitere",
    },
    labels: {
      status: "Status",
      erreichbar: "Konnektor",
      vpn_ti: "VPN TI",
      vpn_sis: "VPN SIS",
      betriebsfehler: "Betriebsfehler",
      karten: "Karten",
      terminals: "Terminals",
      smcb_gesteckt: "SMC-B",
      smcb_pin: "SMC-B-PIN",
      live_ereignisse: "Live-Ereignisse",
      firmware: "Firmware",
      letzter_abruf: "Letzter Abruf",
      app_lebenszeichen: "App-Lebenszeichen",
    },
    status: {
      ok: "OK",
      warnung: "Warnung",
      stoerung: "Störung",
      nicht_erreichbar: "Nicht erreichbar",
      abfrage_abgelehnt: "Abgelehnt",
    },
    pin: {
      verified: "Verifiziert",
      verifiable: "Nicht verifiziert",
      transport_pin: "Transport-PIN",
      empty_pin: "Leer-PIN",
      blocked: "Gesperrt",
      disabled: "Deaktiviert",
      unbekannt: "Unbekannt",
    },
  },
  en: {
    tagline: "Telematics infrastructure",
    pick: "Choose the practice in the card settings.",
    missing: "This practice is not available.",
    none: "No entity selected. Tick the boxes in the card settings.",
    unavailable: "Unavailable",
    unknown: "Unknown",
    offlineTitle: "Unavailable",
    offlineBody: "The practice PC is not reporting. The app is closed or the PC is off.",
    connected: "Connected",
    disconnected: "Down",
    inserted: "Inserted",
    removed: "Removed",
    validUntil: "valid until",
    tries: (n) => (n === 1 ? "1 try left" : `${n} tries left`),
    separated: (n) => (n === 1 ? "1 disconnected" : `${n} disconnected`),
    overdue: (n) => `${n} d overdue`,
    certs: "Certificates",
    terminals: "Card terminals",
    system: "System",
    more: "Other",
    practice: "Practice",
    choose: "Choose a practice",
    hooks: "A tick shows the entity on the card.",
    hint: "All includes sensors that show up later. Changing a single tick keeps exactly that list.",
    all: "All",
    noneBtn: "None",
    noDevice: "No TI-Monitor device found. Send data from the app under Connection → Home Assistant, then reload.",
    gone: "The selected practice is gone.",
    count: (on, total) => `${on} of ${total}`,
    practiceCount: (n) => (n === 1 ? "1 practice" : `${n} practices`),
    allOk: "All clear",
    issues: (n) => (n === 1 ? "1 notice" : `${n} notices`),
    nonePractices: "No practice selected. Tick the boxes in the card settings.",
    columnsTitle: "Show",
    hooksPractices: "A tick shows the practice in the list.",
    hintPractices: "All includes practices that show up later. Changing a single tick keeps exactly that list.",
    columns: {
      status: "Status",
      vpn_ti: "VPN TI",
      vpn_sis: "VPN SIS",
      smcb: "SMC-B",
      pin: "SMC-B PIN",
      faults: "Faults",
      cert: "Next certificate",
    },
    groups: {
      state: "State",
      cards: "Cards and PIN",
      terminals: "Card terminals",
      certs: "Certificates",
      system: "System",
      other: "Other",
    },
    labels: {
      status: "Status",
      erreichbar: "Connector",
      vpn_ti: "VPN TI",
      vpn_sis: "VPN SIS",
      betriebsfehler: "Faults",
      karten: "Cards",
      terminals: "Terminals",
      smcb_gesteckt: "SMC-B",
      smcb_pin: "SMC-B PIN",
      live_ereignisse: "Live events",
      firmware: "Firmware",
      letzter_abruf: "Last poll",
      app_lebenszeichen: "App heartbeat",
    },
    status: {
      ok: "OK",
      warnung: "Warning",
      stoerung: "Fault",
      nicht_erreichbar: "Unreachable",
      abfrage_abgelehnt: "Rejected",
    },
    pin: {
      verified: "Verified",
      verifiable: "Not verified",
      transport_pin: "Transport PIN",
      empty_pin: "Empty PIN",
      blocked: "Blocked",
      disabled: "Disabled",
      unbekannt: "Unknown",
    },
  },
};

export function language(hass) {
  const code = hass?.language || hass?.locale?.language || "de";
  return String(code).toLowerCase().startsWith("en") ? "en" : "de";
}

export function esc(value) {
  return String(value ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;");
}

export function safeIcon(icon, fallback) {
  return typeof icon === "string" && /^mdi:[a-z0-9-]+$/i.test(icon) ? icon : fallback;
}

function toneName(tone) {
  return TONES.has(tone) ? tone : "muted";
}

function text(value) {
  return typeof value === "string" && value.trim() ? value.trim() : "";
}

function textList(value) {
  if (!Array.isArray(value)) return [];
  return value.map(text).filter(Boolean);
}

export function objectId(entityId) {
  const i = String(entityId).indexOf(".");
  return i < 0 ? String(entityId) : String(entityId).slice(i + 1);
}

export function slugFromStatus(entityId) {
  if (typeof entityId !== "string" || !entityId.startsWith("sensor.")) return null;
  const obj = entityId.slice("sensor.".length);
  if (!obj.startsWith("timonitor_") || !obj.endsWith("_status")) return null;
  const slug = obj.slice("timonitor_".length, -"_status".length);
  return slug.length ? slug : null;
}

/** Eine Entität gehört zum kürzesten passenden Praxis-Kürzel, längere Kürzel gewinnen. */
export function belongs(obj, slug, slugs) {
  if (!obj.startsWith(`timonitor_${slug}_`)) return false;
  for (const other of slugs) {
    if (other !== slug && other.startsWith(`${slug}_`) && obj.startsWith(`timonitor_${other}_`))
      return false;
  }
  return true;
}

export function entityKey(entityId, slug) {
  const obj = objectId(entityId);
  const prefix = `timonitor_${slug}_`;
  return obj.startsWith(prefix) ? obj.slice(prefix.length) : "";
}

export function groupOf(key) {
  if (key.endsWith("_ablauf")) return "certs";
  if (TERMINAL_KEY.test(key)) return "terminals";
  for (const [group, keys] of Object.entries(GROUP_KEYS)) {
    if (keys.includes(key)) return group;
  }
  return "other";
}

export function findPractices(hass) {
  const states = hass?.states ? Object.values(hass.states) : [];
  const list = [];
  for (const state of states) {
    const slug = slugFromStatus(state?.entity_id);
    if (!slug) continue;
    list.push({
      slug,
      entityId: state.entity_id,
      name: text(state.attributes?.praxis) || slug.replaceAll("_", " "),
    });
  }
  list.sort((a, b) => a.name.localeCompare(b.name, "de"));
  return list;
}

export function practiceOf(hass, entityId) {
  const practices = findPractices(hass);
  if (!entityId) return null;
  const direct = practices.find((p) => p.entityId === entityId);
  if (direct) return direct;
  const obj = objectId(entityId);
  const slugs = practices.map((p) => p.slug);
  const sorted = [...practices].sort((a, b) => b.slug.length - a.slug.length);
  return sorted.find((p) => belongs(obj, p.slug, slugs)) ?? null;
}

export function siblings(hass, slug) {
  const slugs = findPractices(hass).map((p) => p.slug);
  return Object.values(hass?.states || {}).filter(
    (state) => state?.entity_id && belongs(objectId(state.entity_id), slug, slugs)
  );
}

/** Ohne show: alles. Mit Liste: nur die angehakten Entitäten. */
export function isShown(config, entityId) {
  if (!Array.isArray(config?.show)) return true;
  return config.show.includes(entityId);
}

export function applyConfig(config, { entity, show, practices, columns } = {}) {
  const next = { ...config };
  if (entity !== undefined) next.entity = entity;
  if (show === null) delete next.show;
  else if (show !== undefined) next.show = show;
  if (practices === null) delete next.practices;
  else if (practices !== undefined) next.practices = practices;
  if (columns === null) delete next.columns;
  else if (columns !== undefined) next.columns = columns;
  return next;
}

/** Spalten der Praxen-Karte. Ohne columns gelten die Standardspalten. */
export function columnOn(config, key) {
  if (!Array.isArray(config?.columns)) return DEFAULT_COLUMNS.includes(key);
  return config.columns.includes(key);
}

/** Praxen der Kompaktkarte. Ohne practices sind alle sichtbar, auch spätere. */
export function practiceSelected(config, entityId) {
  if (!Array.isArray(config?.practices)) return true;
  return config.practices.includes(entityId);
}

export function daysTone(days) {
  if (!Number.isFinite(days)) return "muted";
  if (days <= 7) return "bad";
  if (days <= 30) return "warn";
  if (days <= 90) return "soon";
  return "ok";
}

export function barWidth(days) {
  if (!Number.isFinite(days)) return 0;
  if (days < 0 || days >= 90) return 100;
  return Math.max(8, Math.round((days / 90) * 100));
}

export function statusTone(state) {
  switch (state) {
    case "ok":
      return "ok";
    case "warnung":
      return "soon";
    case "abfrage_abgelehnt":
      return "warn";
    case "stoerung":
    case "nicht_erreichbar":
      return "bad";
    default:
      return "muted";
  }
}

export function shortName(state, praxis) {
  const friendly = text(state?.attributes?.friendly_name);
  if (friendly) {
    if (praxis && friendly.startsWith(`${praxis} `)) return friendly.slice(praxis.length + 1);
    return friendly;
  }
  return state?.entity_id || "";
}

export function editorEntries(hass, practice) {
  const lang = language(hass);
  const entries = siblings(hass, practice.slug).map((state) => {
    const key = entityKey(state.entity_id, practice.slug);
    return {
      entityId: state.entity_id,
      key,
      group: groupOf(key),
      label: shortName(state, practice.name),
    };
  });
  const counts = new Map();
  for (const entry of entries) counts.set(entry.label, (counts.get(entry.label) || 0) + 1);
  for (const entry of entries) {
    if (counts.get(entry.label) > 1) entry.label = `${entry.label} (${entry.key})`;
  }
  entries.sort((a, b) => {
    const group = GROUPS.indexOf(a.group) - GROUPS.indexOf(b.group);
    if (group) return group;
    return a.label.localeCompare(b.label, lang === "de" ? "de" : "en");
  });
  return entries;
}

function blank(state) {
  const value = state?.state;
  return value == null || value === "" || value === "unknown" || value === "unavailable" || value === "None";
}

function blankText(state, t) {
  return state?.state === "unavailable" ? t.unavailable : t.unknown;
}

function daysNumber(state) {
  const n = Number(state?.state);
  return Number.isFinite(n) ? n : null;
}

function formatDays(days, lang, t) {
  if (days == null) return t.unknown;
  const body = Math.abs(days).toLocaleString(lang === "de" ? "de-DE" : "en-US");
  return days < 0 ? t.overdue(body) : `${body} d`;
}

function formatDay(iso, lang) {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(text(iso));
  if (!match) return "";
  const date = new Date(Number(match[1]), Number(match[2]) - 1, Number(match[3]));
  return new Intl.DateTimeFormat(lang === "de" ? "de-DE" : "en-GB", {
    day: "numeric",
    month: "short",
    year: "numeric",
  }).format(date);
}

function relativeTime(iso, lang) {
  const time = Date.parse(iso);
  if (Number.isNaN(time)) return "";
  const seconds = Math.round((time - Date.now()) / 1000);
  const abs = Math.abs(seconds);
  const locale = lang === "de" ? "de" : "en";
  const format = new Intl.RelativeTimeFormat(locale, { numeric: "auto" });
  if (abs < 45) return format.format(seconds, "second");
  if (abs < 45 * 60) return format.format(Math.round(seconds / 60), "minute");
  if (abs < 36 * 3600) return format.format(Math.round(seconds / 3600), "hour");
  if (abs < 25 * 86400) return format.format(Math.round(seconds / 86400), "day");
  return new Intl.DateTimeFormat(locale === "de" ? "de-DE" : "en-GB", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(time));
}

function pinTone(value) {
  switch (value) {
    case "verified":
      return "ok";
    case "blocked":
    case "disabled":
      return "bad";
    case "verifiable":
    case "transport_pin":
    case "empty_pin":
      return "warn";
    default:
      return "muted";
  }
}

//// Zerlegt eine Entitaetskennung eines Kartenterminals in Grundkennung und Art.
function terminalParts(key) {
  const match = TERMINAL_KEY.exec(key || "");
  if (!match) return null;
  return { id: match[1], kind: key.endsWith("_verbunden") ? "link" : "info" };
}

//// Ein Terminal fuehrt zwei Entitaeten: eine mit den Geratedaten, eine als Wacht fuer
//// die Verbindung. Beide gehoeren in eine Zeile – sonst stuende dasselbe Geraet zweimal da.
//// Die Wacht fuehrt den Ausfall besser, die Daten-Entitaet bleibt dabei stehen.
function terminalPairs(visible, practice, lang) {
  const byId = new Map();
  for (const state of visible) {
    const key = entityKey(state.entity_id, practice.slug);
    const parts = terminalParts(key);
    if (!parts) continue;
    const pair = byId.get(parts.id) || { info: null, link: null };
    pair[parts.kind] = state;
    byId.set(parts.id, pair);
  }
  const t = STR[lang];
  const rows = [];
  for (const [id, pair] of byId) {
    const carrier = pair.info || pair.link;
    if (!carrier) continue;
    const known = !blank(carrier);
    const link = pair.link;
    const connected = link
      ? link.state === "on" ? true : link.state === "off" ? false : null
      : carrier.attributes?.verbunden !== false;
    // Firmware ist die eigentliche Auskunft des Geraets – sie steht rechts, nicht irgendwo
    // dazwischen. Bleibt sie schuldig, steht dort 'Unbekannt' und nicht noch einmal der Name.
    const firmware = text(carrier.attributes?.firmware);
    const value = !known ? blankText(carrier, t) : firmware || t.unknown;
    const sub = [text(carrier.attributes?.hersteller), text(carrier.attributes?.produkt), text(carrier.attributes?.ip)]
      .filter(Boolean).join(" · ");
    rows.push({
      id,
      state: carrier,
      model: {
        icon: connected === false ? "mdi:credit-card-off-outline" : "mdi:credit-card-clock-outline",
        label: shortName(carrier, text(carrier.attributes?.praxis) || practice.name),
        value,
        sub,
        tone: known && connected === false ? "bad" : !known ? "muted" : "accent",
      },
    });
  }
  return rows.sort((a, b) => a.model.label.localeCompare(b.model.label, lang === "de" ? "de" : "en"));
}

function viewOf(key, state, lang) {
  const t = STR[lang];
  const icon = safeIcon(state.attributes?.icon, ICONS[key] || "mdi:information-outline");
  const label = t.labels[key] || shortName(state, text(state.attributes?.praxis));
  if (blank(state) && key !== "betriebsfehler") {
    return { icon, label, value: blankText(state, t), sub: "", tone: "muted" };
  }

  if (key === "erreichbar" || key === "vpn_ti" || key === "vpn_sis" || key === "live_ereignisse") {
    const on = state.state === "on";
    const off = state.state === "off";
    const tone = on ? "ok" : off ? (key === "live_ereignisse" ? "soon" : "bad") : "muted";
    let sub = "";
    if ((key === "vpn_ti" || key === "vpn_sis") && on) sub = relativeTime(state.attributes?.seit, lang);
    if (key === "erreichbar" && off) sub = text(state.attributes?.fehler);
    const value = on ? t.connected : off ? t.disconnected : t.unknown;
    return { icon, label, value, sub, tone };
  }

  if (key === "betriebsfehler") {
    if (blank(state)) return { icon, label, value: blankText(state, t), sub: "", tone: "muted" };
    const count = Number(state.state);
    const faults = textList(state.attributes?.fehler);
    return {
      icon,
      label,
      value: state.state,
      sub: faults.slice(0, 2).join(", "),
      tone: Number.isFinite(count) && count > 0 ? "bad" : "ok",
    };
  }

  if (key === "karten") return { icon, label, value: state.state, sub: "", tone: "accent" };

  if (key === "terminals") {
    const down = textList(state.attributes?.getrennt);
    return {
      icon,
      label,
      value: state.state,
      sub: down.length ? t.separated(down.length) : "",
      tone: down.length ? "warn" : "ok",
    };
  }

  if (key === "smcb_gesteckt") {
    const on = state.state === "on";
    return {
      icon,
      label,
      value: on ? t.inserted : state.state === "off" ? t.removed : t.unknown,
      sub: "",
      tone: on ? "ok" : state.state === "off" ? "bad" : "muted",
    };
  }

  if (key === "smcb_pin") {
    const raw = String(state.state || "").toLowerCase();
    const tries = state.attributes?.versuche_uebrig;
    const verified = state.attributes?.verifiziert === true || raw === "verified";
    return {
      icon,
      label,
      value: t.pin[raw] || state.state,
      sub: typeof tries === "number" && !verified ? t.tries(tries) : "",
      tone: pinTone(raw),
    };
  }

  if (key === "firmware") return { icon, label, value: state.state, sub: "", tone: "accent" };

  if (key === "letzter_abruf" || key === "app_lebenszeichen") {
    const sub = key === "app_lebenszeichen"
      ? [text(state.attributes?.rechner), text(state.attributes?.version)].filter(Boolean).join(" · ")
      : "";
    return { icon, label, value: relativeTime(state.state, lang) || state.state, sub, tone: "accent" };
  }

  return { icon, label, value: state.state, sub: "", tone: "accent" };
}

function certLabel(state, praxis) {
  const kind = text(state.attributes?.kartentyp);
  const who = text(state.attributes?.inhaber) || text(state.attributes?.terminal);
  if (kind && who) return `${kind} · ${who}`;
  if (kind) return kind;
  return shortName(state, praxis);
}

function certIcon(key, state) {
  const fallback = key.startsWith("konnektor")
    ? "mdi:server-security"
    : key.startsWith("clientsystem")
      ? "mdi:certificate"
      : "mdi:card-bulleted-outline";
  return safeIcon(state.attributes?.icon, fallback);
}

function styleOf(tone, width) {
  const name = toneName(tone);
  const w = width == null ? "" : `;--w:${Math.max(0, Math.min(100, Math.round(width)))}%`;
  return `--tone:var(--ti-${name})${w}`;
}

function alertClass(tone) {
  return tone === "soon" || tone === "warn" || tone === "bad" ? " alert" : "";
}

function tileHtml(model) {
  return `<button type="button" class="tile${alertClass(model.tone)}" data-entity="${esc(model.entityId)}" style="${styleOf(model.tone)}">
    <span class="bubble"><ha-icon icon="${esc(model.icon)}"></ha-icon></span>
    <span class="v">${esc(model.value)}</span>
    <span class="k">${esc(model.label)}</span>
    <span class="sub">${esc(model.sub || "")}</span>
  </button>`;
}

function statHtml(model) {
  const kind = /^-?\d+$/.test(String(model.value).trim()) ? "num" : "word";
  return `<button type="button" class="stat ${kind}${alertClass(model.tone)}" data-entity="${esc(model.entityId)}" style="${styleOf(model.tone)}">
    <span class="top"><ha-icon icon="${esc(model.icon)}"></ha-icon><span class="k">${esc(model.label)}</span></span>
    <span class="v">${esc(model.value)}</span>
    <span class="sub">${esc(model.sub || "")}</span>
  </button>`;
}

function rowHtml(model) {
  return `<button type="button" class="row${alertClass(model.tone)}" data-entity="${esc(model.entityId)}" style="${styleOf(model.tone)}">
    <ha-icon icon="${esc(model.icon)}"></ha-icon>
    <span class="txt"><span class="name">${esc(model.label)}</span>${model.sub ? `<span class="sub">${esc(model.sub)}</span>` : ""}</span>
    <span class="val">${esc(model.value)}</span>
  </button>`;
}

function certHtml(state, key, praxis, lang) {
  const t = STR[lang];
  const days = daysNumber(state);
  const tone = daysTone(days);
  const until = formatDay(state.attributes?.gueltig_bis, lang);
  const sub = until ? `${t.validUntil} ${until}` : "";
  return `<button type="button" class="cert t-${tone}" data-entity="${esc(state.entity_id)}" style="${styleOf(tone, barWidth(days))}">
    <ha-icon icon="${esc(certIcon(key, state))}"></ha-icon>
    <span class="txt">
      <span class="name">${esc(certLabel(state, praxis))}</span>
      ${sub ? `<span class="sub">${esc(sub)}</span>` : ""}
      <span class="meter"><i></i></span>
    </span>
    <span class="days">${esc(formatDays(days, lang, t))}</span>
  </button>`;
}

function headerHtml(name, subtitle, tone, pill) {
  const icon = tone === "bad" ? "mdi:shield-off" : tone === "soon" || tone === "warn" ? "mdi:shield-alert" : tone === "ok" ? "mdi:shield-check" : "mdi:shield-outline";
  return `<header class="head">
    <div class="badge" style="${styleOf(tone)}"><ha-icon icon="${icon}"></ha-icon></div>
    <div class="titles"><h2>${esc(name)}</h2><p>${esc(subtitle)}</p></div>
    ${pill ? `<div class="pill" style="${styleOf(tone)}">${esc(pill)}</div>` : ""}
  </header>`;
}

function notesHtml(state, tone) {
  const notes = textList(state?.attributes?.hinweise).slice(0, 3);
  if (!notes.length) return "";
  return `<ul class="notes" style="${styleOf(tone)}">${notes.map((note) => `<li>${esc(note)}</li>`).join("")}</ul>`;
}

function subtitleOf(firmware, lang) {
  if (firmware && !blank(firmware)) {
    const line = [text(firmware.attributes?.hersteller), text(firmware.attributes?.produkt)].filter(Boolean).join(" · ");
    if (line) return line;
  }
  return STR[language({ language: lang })].tagline;
}

export function cardHtml(hass, config) {
  const lang = language(hass);
  const t = STR[lang];
  if (!config?.entity) {
    return `<ha-card><div class="pad">${headerHtml("TI-Monitor", t.tagline, "accent", "")}<p class="empty">${esc(t.pick)}</p></div></ha-card>`;
  }
  const practice = practiceOf(hass, config.entity);
  if (!practice) {
    return `<ha-card><div class="pad">${headerHtml("TI-Monitor", t.tagline, "muted", "")}<p class="empty">${esc(t.missing)}</p><p class="fine">${esc(config.entity)}</p></div></ha-card>`;
  }

  const all = siblings(hass, practice.slug);
  const visible = all.filter((state) => isShown(config, state.entity_id));
  const byKey = (list, key) => list.find((state) => entityKey(state.entity_id, practice.slug) === key);
  const status = byKey(all, "status");
  const offline = status?.state === "unavailable";
  const tone = offline ? "bad" : status && isShown(config, status.entity_id) ? statusTone(status.state) : "accent";
  const pill = !offline && status && isShown(config, status.entity_id)
    ? (t.status[status.state] || (blank(status) ? blankText(status, t) : status.state))
    : "";
  const firmware = byKey(visible, "firmware");
  const subtitle = subtitleOf(firmware, lang);

  if (offline) {
    const target = status?.entity_id || practice.entityId;
    return `<ha-card><div class="pad">${headerHtml(practice.name, subtitle, "bad", "")}<button type="button" class="offline" data-entity="${esc(target)}"><ha-icon icon="mdi:server-network-off"></ha-icon><span><strong>${esc(t.offlineTitle)}</strong><small>${esc(t.offlineBody)}</small></span></button></div></ha-card>`;
  }

  const tiles = TILES.map((key) => byKey(visible, key)).filter(Boolean);
  const stats = STATS.map((key) => byKey(visible, key)).filter(Boolean);
  const certs = visible
    .map((state) => ({ state, key: entityKey(state.entity_id, practice.slug) }))
    .filter((item) => item.key.endsWith("_ablauf"))
    .sort((a, b) => (daysNumber(a.state) ?? 999999) - (daysNumber(b.state) ?? 999999));
  const used = new Set(["status", ...TILES, ...STATS, ...certs.map((item) => item.key)]);
  const system = SYSTEM.map((key) => byKey(visible, key)).filter(Boolean);
  for (const state of system) used.add(entityKey(state.entity_id, practice.slug));
  // Terminals gehen als Paar in die eigene Gruppe ein – beide Entitaeten desselben
  // Geraets, damit nicht zweimal dieselbe Karte steht.
  const terminals = terminalPairs(visible, practice, lang);
  for (const state of visible) {
    if (terminalParts(entityKey(state.entity_id, practice.slug))) used.add(entityKey(state.entity_id, practice.slug));
  }
  const other = visible
    .filter((state) => !used.has(entityKey(state.entity_id, practice.slug)))
    .sort((a, b) => shortName(a, practice.name).localeCompare(shortName(b, practice.name), lang === "de" ? "de" : "en"));

  const blocks = [];
  if (tiles.length) blocks.push(`<div class="tiles">${tiles.map((state) => tileHtml({ ...viewOf(entityKey(state.entity_id, practice.slug), state, lang), entityId: state.entity_id })).join("")}</div>`);
  if (stats.length) blocks.push(`<div class="stats">${stats.map((state) => statHtml({ ...viewOf(entityKey(state.entity_id, practice.slug), state, lang), entityId: state.entity_id })).join("")}</div>`);
  if (terminals.length) {
    blocks.push(`<section class="panel"><h3>${esc(t.terminals)}</h3><div class="rows">${terminals.map((item) => rowHtml({ ...item.model, entityId: item.state.entity_id })).join("")}</div></section>`);
  }
  if (certs.length) {
    blocks.push(`<section class="panel"><h3>${esc(t.certs)}</h3><div class="rows">${certs.map((item) => certHtml(item.state, item.key, practice.name, lang)).join("")}</div></section>`);
  }
  if (system.length) {
    blocks.push(`<section class="panel"><h3>${esc(t.system)}</h3><div class="rows">${system.map((state) => rowHtml({ ...viewOf(entityKey(state.entity_id, practice.slug), state, lang), entityId: state.entity_id })).join("")}</div></section>`);
  }
  if (other.length) {
    blocks.push(`<section class="panel"><h3>${esc(t.more)}</h3><div class="rows">${other.map((state) => {
      const key = entityKey(state.entity_id, practice.slug);
      return rowHtml({ ...viewOf(key, state, lang), label: shortName(state, practice.name), entityId: state.entity_id });
    }).join("")}</div></section>`);
  }

  const body = blocks.length
    ? `<div class="stack">${blocks.join("")}</div>`
    : `<p class="empty">${esc(t.none)}</p>`;
  const noteTone = tone === "bad" || tone === "warn" ? tone : "soon";
  const notes = status && isShown(config, status.entity_id) ? notesHtml(status, noteTone) : "";
  return `<ha-card><div class="pad">${headerHtml(practice.name, subtitle, tone, pill)}${notes}${body}</div></ha-card>`;
}

function shell(_tone, inner) {
  return `<ha-card><div class="pad">${inner}</div></ha-card>`;
}

function linkTone(state) {
  if (!state || blank(state)) return "muted";
  if (state.state === "on") return "ok";
  if (state.state === "off") return "bad";
  return "muted";
}

function chip(label, tone, title) {
  const alert = tone === "bad" || tone === "warn" || tone === "soon";
  return `<span class="chip${alert ? " alert" : ""}" style="${styleOf(tone)}" title="${esc(title || label)}"><i></i>${esc(label)}</span>`;
}

function summarizePractice(hass, practice) {
  const all = siblings(hass, practice.slug);
  const byKey = (key) => all.find((state) => entityKey(state.entity_id, practice.slug) === key);
  const status = byKey("status");
  const offline = status?.state === "unavailable";
  const certs = all
    .map((state) => ({ state, key: entityKey(state.entity_id, practice.slug) }))
    .filter((item) => item.key.endsWith("_ablauf"))
    .sort((a, b) => (daysNumber(a.state) ?? 999999) - (daysNumber(b.state) ?? 999999));
  return {
    practice,
    status,
    offline,
    tone: offline ? "bad" : status ? statusTone(status.state) : "muted",
    vpnTi: byKey("vpn_ti"),
    vpnSis: byKey("vpn_sis"),
    smcb: byKey("smcb_gesteckt"),
    pin: byKey("smcb_pin"),
    faults: byKey("betriebsfehler"),
    next: certs[0] || null,
  };
}

function practiceRowHtml(row, config, lang) {
  const t = STR[lang];
  const cols = [];
  if (!row.offline && columnOn(config, "vpn_ti") && row.vpnTi) {
    const tone = linkTone(row.vpnTi);
    cols.push(chip("TI", tone, tone === "ok" ? t.connected : t.disconnected));
  }
  if (!row.offline && columnOn(config, "vpn_sis") && row.vpnSis) {
    const tone = linkTone(row.vpnSis);
    cols.push(chip("SIS", tone, tone === "ok" ? t.connected : t.disconnected));
  }
  if (!row.offline && columnOn(config, "smcb") && row.smcb) {
    const tone = linkTone(row.smcb);
    cols.push(chip("SMC-B", tone, tone === "ok" ? t.inserted : t.removed));
  }
  if (!row.offline && columnOn(config, "pin") && row.pin && !blank(row.pin)) {
    const raw = String(row.pin.state || "").toLowerCase();
    const tone = pinTone(raw);
    cols.push(chip(t.pin[raw] || row.pin.state, tone));
  }
  if (!row.offline && columnOn(config, "faults") && row.faults && !blank(row.faults)) {
    const count = Number(row.faults.state);
    const tone = Number.isFinite(count) && count > 0 ? "bad" : "ok";
    cols.push(chip(`${t.columns.faults} ${row.faults.state}`, tone));
  }
  if (!row.offline && columnOn(config, "cert") && row.next) {
    const days = daysNumber(row.next.state);
    const tone = daysTone(days);
    const kind = text(row.next.state.attributes?.kartentyp) || t.columns.cert;
    cols.push(chip(`${kind} ${formatDays(days, lang, t)}`, tone));
  }
  const showStatus = row.offline || (columnOn(config, "status") && row.tone !== "ok");
  const statusText = !showStatus
    ? ""
    : row.offline
      ? t.unavailable
      : (t.status[row.status?.state] || (row.status && blank(row.status) ? blankText(row.status, t) : row.status?.state || ""));
  const rowTone = row.offline || columnOn(config, "status") ? row.tone : "accent";
  const alert = rowTone === "bad" || rowTone === "warn" || rowTone === "soon";
  return `<button type="button" class="prow${alert ? " alert" : ""}" data-entity="${esc(row.status?.entity_id || row.practice.entityId)}" style="${styleOf(rowTone)}">
    <span class="dot"></span>
    <span class="pname"><strong>${esc(row.practice.name)}</strong>${statusText ? `<small>${esc(statusText)}</small>` : ""}</span>
    <span class="pcols">${cols.join("")}</span>
  </button>`;
}

export function practicesCardHtml(hass, config) {
  const lang = language(hass);
  const t = STR[lang];
  const all = findPractices(hass);
  if (!all.length) {
    return shell("accent", `${headerHtml("TI-Monitor", t.tagline, "accent", "")}<p class="empty">${esc(t.noDevice)}</p>`);
  }
  const rows = all.filter((practice) => practiceSelected(config, practice.entityId)).map((practice) => summarizePractice(hass, practice));
  if (!rows.length) {
    return shell("muted", `${headerHtml("TI-Monitor", t.tagline, "muted", "")}<p class="empty">${esc(t.nonePractices)}</p>`);
  }
  const rank = { bad: 0, warn: 1, soon: 2, muted: 3, accent: 4, ok: 5 };
  rows.sort((a, b) => (rank[a.tone] ?? 9) - (rank[b.tone] ?? 9) || a.practice.name.localeCompare(b.practice.name, lang === "de" ? "de" : "en"));
  const open = rows.filter((row) => row.tone !== "ok").length;
  const tone = rows.some((row) => row.tone === "bad") ? "bad" : rows.some((row) => row.tone === "warn") ? "warn" : rows.some((row) => row.tone === "soon") ? "soon" : "ok";
  const pill = open === 0 ? t.allOk : t.issues(open);
  return shell(tone, `${headerHtml("TI-Monitor", t.practiceCount(rows.length), tone, pill)}<div class="plist">${rows.map((row) => practiceRowHtml(row, config, lang)).join("")}</div>`);
}

export function practicesEditorHtml(hass, config) {
  const lang = language(hass);
  const t = STR[lang];
  const practices = findPractices(hass);
  const names = new Map();
  for (const item of practices) names.set(item.name, (names.get(item.name) || 0) + 1);
  const columns = `<div class="cols">${COLUMN_ORDER.map((key) => {
    const mark = columnOn(config, key) ? " checked" : "";
    return `<label class="entity col"><input type="checkbox" data-column="${key}"${mark}><span>${esc(t.columns[key])}</span></label>`;
  }).join("")}</div>`;
  let list = `<p class="hint">${esc(t.noDevice)}</p>`;
  if (practices.length) {
    const on = practices.filter((item) => practiceSelected(config, item.entityId)).length;
    const rows = practices.map((item) => {
      const label = names.get(item.name) > 1 ? `${item.name} (${item.slug})` : item.name;
      const mark = practiceSelected(config, item.entityId) ? " checked" : "";
      return `<label class="entity"><input type="checkbox" data-practice="${esc(item.entityId)}"${mark}><span>${esc(label)}</span></label>`;
    }).join("");
    list = `<div class="tools"><button type="button" data-action="all">${esc(t.all)}</button><button type="button" data-action="none">${esc(t.noneBtn)}</button><span class="count">${esc(t.count(on, practices.length))}</span></div>
      <p class="hint">${esc(t.hooksPractices)} ${esc(t.hintPractices)}</p>
      <div class="entities">${rows}</div>`;
  }
  return `<div class="field"><span>${esc(t.columnsTitle)}</span>${columns}</div><div class="field"><span>${esc(t.practiceCount(practices.length))}</span></div>${list}<p class="ver">TI-Monitor-Praxen ${CARD_VERSION}</p>`;
}

export function editorHtml(hass, config) {
  const lang = language(hass);
  const t = STR[lang];
  const practices = findPractices(hass);
  const practice = practiceOf(hass, config?.entity);
  const options = [];
  if (!practice) options.push(`<option value="">${esc(t.choose)}</option>`);
  const names = new Map();
  for (const item of practices) names.set(item.name, (names.get(item.name) || 0) + 1);
  for (const item of practices) {
    const label = names.get(item.name) > 1 ? `${item.name} (${item.slug})` : item.name;
    const selected = practice?.entityId === item.entityId ? " selected" : "";
    options.push(`<option value="${esc(item.entityId)}"${selected}>${esc(label)}</option>`);
  }

  let list = "";
  if (!practices.length) {
    list = `<p class="hint">${esc(t.noDevice)}</p>`;
  } else if (!practice) {
    list = `<p class="hint">${esc(t.gone)}</p>`;
  } else {
    const entries = editorEntries(hass, practice);
    const on = entries.filter((entry) => isShown(config, entry.entityId)).length;
    const groups = GROUPS.map((group) => {
      const items = entries.filter((entry) => entry.group === group);
      if (!items.length) return "";
      const checked = items.filter((entry) => isShown(config, entry.entityId)).length;
      const flag = checked === 0 ? "" : checked === items.length ? " checked" : ' data-mixed="1"';
      const rows = items.map((entry) => {
        const mark = isShown(config, entry.entityId) ? " checked" : "";
        return `<label class="entity"><input type="checkbox" data-group-member="${group}" data-entity="${esc(entry.entityId)}"${mark}><span>${esc(entry.label)}</span></label>`;
      }).join("");
      return `<div class="group"><label class="group-h"><input type="checkbox" data-group="${group}"${flag}><span>${esc(t.groups[group])}</span><em>${checked}/${items.length}</em></label>${rows}</div>`;
    }).join("");
    list = `<div class="tools"><button type="button" data-action="all">${esc(t.all)}</button><button type="button" data-action="none">${esc(t.noneBtn)}</button><span class="count">${esc(t.count(on, entries.length))}</span></div>
      <p class="hint">${esc(t.hooks)} ${esc(t.hint)}</p>
      <div class="entities">${groups}</div>`;
  }

  return `<label class="field"><span>${esc(t.practice)}</span><select data-role="practice">${options.join("")}</select></label>${list}<p class="ver">TI-Monitor-Karte ${CARD_VERSION}</p>`;
}

const CARD_CSS = `
:host { display: block; height: 100%; }
ha-card {
  height: 100%;
  box-sizing: border-box;
  padding: 0;
  overflow: hidden;
  position: relative;
  background: var(--ha-card-background, var(--card-background-color, #fff));
  border-radius: var(--ha-card-border-radius, 12px);
  color: var(--primary-text-color);
}
.pad {
  padding: 16px 16px 12px;
  container-type: inline-size;
  --ti-ok: var(--success-color, #2f9e6b);
  --ti-soon: #d4a017;
  --ti-warn: #ef8a3a;
  --ti-bad: var(--error-color, #d64545);
  --ti-muted: var(--secondary-text-color, #8a8a8a);
  --ti-accent: var(--primary-color, #3b82c4);
  --line: color-mix(in srgb, var(--primary-text-color) 12%, transparent);
  --paper: var(--ha-card-background, var(--card-background-color, #fff));
  --hover: color-mix(in srgb, var(--primary-text-color) 5%, var(--paper));
}
.head { display: flex; align-items: center; gap: 10px; }
.badge {
  width: 32px; height: 32px; border-radius: 8px; flex: none;
  display: grid; place-items: center;
  background: color-mix(in srgb, var(--tone) 14%, transparent);
  color: var(--tone);
}
.badge ha-icon { --mdc-icon-size: 18px; }
.titles { min-width: 0; flex: 1; }
h2 {
  margin: 0; font-size: 16px; font-weight: 650; letter-spacing: -0.015em; line-height: 1.2;
  overflow: hidden; text-overflow: ellipsis; white-space: nowrap;
}
.titles p { margin: 2px 0 0; color: var(--secondary-text-color); font-size: 12px; line-height: 1.35; }
.pill {
  flex: none; align-self: center; white-space: nowrap;
  font-size: 12px; font-weight: 650; letter-spacing: 0.01em;
  padding: 3px 8px; border-radius: 999px;
  color: var(--tone);
  background: transparent;
  border: 1px solid color-mix(in srgb, var(--tone) 55%, transparent);
}
.notes { list-style: none; margin: 12px 0 0; padding: 0; display: flex; flex-direction: column; gap: 6px; }
.notes li {
  font-size: 13px; line-height: 1.35;
  border-left: 2px solid var(--tone);
  padding: 1px 0 1px 10px;
}
.stack { display: flex; flex-direction: column; gap: 14px; margin-top: 14px; }
.tiles, .stats {
  display: grid; gap: 1px; overflow: hidden;
  background: var(--line); border: 1px solid var(--line); border-radius: 10px;
}
.tiles { grid-template-columns: 1fr 1fr; }
.tile:last-child:nth-child(odd) { grid-column: 1 / -1; }
.tile, .stat, .row, .cert, .offline, .prow {
  font: inherit; color: inherit; text-align: left; cursor: pointer;
}
.tile, .stat { background: var(--paper); border: 0; border-radius: 0; }
.tile:hover, .stat:hover, .row:hover, .cert:hover, .prow:hover, .offline:hover { background: var(--hover); }
.tile {
  display: flex; flex-direction: column; align-items: flex-start; gap: 3px;
  padding: 10px 12px 9px; min-width: 0;
}
.bubble { display: none; }
.tile .k, .stat .k, h3 {
  font-size: 10.5px; font-weight: 650; letter-spacing: 0.08em; text-transform: uppercase;
  color: var(--secondary-text-color);
}
.tile .v {
  font-size: 14px; font-weight: 650; letter-spacing: -0.01em; line-height: 1.2;
  display: inline-flex; align-items: center; gap: 7px;
}
.tile .v::before {
  content: ""; width: 7px; height: 7px; border-radius: 99px; flex: none; background: var(--tone);
}
.tile.alert .v, .stat.alert .v, .row.alert .val { color: var(--tone); }
.tile .sub, .stat .sub, .sub {
  color: var(--secondary-text-color); font-size: 11.5px; line-height: 1.3;
  overflow: hidden; text-overflow: ellipsis; white-space: nowrap; max-width: 100%;
}
.tile .sub:empty, .stat .sub:empty { display: none; }
.stats { grid-template-columns: repeat(2, minmax(0, 1fr)); }
@container (min-width: 520px) {
  .stats { grid-template-columns: repeat(4, minmax(0, 1fr)); }
}
.stat {
  min-width: 0; padding: 10px 12px 9px;
  display: flex; flex-direction: column; align-items: flex-start; gap: 3px;
}
.stat .top { display: flex; align-items: center; min-width: 0; max-width: 100%; }
.stat .top .k { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.stat ha-icon { display: none; }
.stat .v { font-weight: 650; letter-spacing: -0.02em; line-height: 1.15; }
.stat.num .v { font-size: 18px; font-variant-numeric: tabular-nums; }
.stat.word .v { font-size: 14px; }
h3 { margin: 2px 2px 0; }
.rows { display: flex; flex-direction: column; }
.row, .cert {
  width: 100%; background: transparent; border: 0;
  border-bottom: 1px solid var(--line);
  border-radius: 0; padding: 9px 2px;
  display: grid; grid-template-columns: 18px minmax(0, 1fr) auto; gap: 10px; align-items: center;
}
.rows .row:last-child, .rows .cert:last-child { border-bottom: 0; }
.row ha-icon, .cert ha-icon { color: var(--tone); --mdc-icon-size: 16px; width: 16px; height: 16px; }
.txt { min-width: 0; display: flex; flex-direction: column; gap: 1px; }
.name { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; font-size: 13.5px; }
.val, .days { font-weight: 650; font-variant-numeric: tabular-nums; font-size: 13px; }
.days { color: var(--tone); }
.cert.t-ok .days { color: var(--secondary-text-color); font-weight: 600; }
.cert.t-ok .meter { display: none; }
.meter {
  display: block; height: 3px; margin-top: 6px; border-radius: 99px; overflow: hidden;
  background: color-mix(in srgb, var(--primary-text-color) 10%, transparent);
}
.meter i { display: block; height: 100%; width: var(--w); background: var(--tone); border-radius: inherit; }
.plist { display: flex; flex-direction: column; margin-top: 4px; }
.prow {
  width: 100%; border: 0; border-radius: 0; background: transparent;
  border-bottom: 1px solid var(--line);
  padding: 11px 2px 11px 10px;
  display: grid; grid-template-columns: 8px minmax(0, 1fr) minmax(0, 1.45fr);
  gap: 12px; align-items: center;
  box-shadow: inset 2px 0 0 transparent;
}
.plist .prow:last-child { border-bottom: 0; }
.prow.alert { box-shadow: inset 2px 0 0 var(--tone); }
.dot {
  width: 7px; height: 7px; border-radius: 99px; justify-self: center; background: var(--tone);
}
.pname { min-width: 0; }
.pname strong {
  display: block; font-size: 14px; font-weight: 650; letter-spacing: -0.01em;
  overflow: hidden; text-overflow: ellipsis; white-space: nowrap;
}
.pname small { display: block; margin-top: 1px; color: var(--tone); font-size: 12px; font-weight: 600; }
.pcols { display: flex; flex-wrap: wrap; gap: 10px 12px; justify-content: flex-end; }
.chip {
  display: inline-flex; align-items: center; gap: 6px; max-width: 100%;
  padding: 0; border-radius: 0; background: none;
  color: var(--secondary-text-color);
  font-size: 12.5px; font-weight: 600; line-height: 1.2;
}
.chip i { width: 6px; height: 6px; border-radius: 99px; background: var(--tone); flex: none; }
.chip.alert { color: var(--tone); background: none; }
@container (max-width: 520px) {
  .prow { grid-template-columns: 8px minmax(0, 1fr); padding-left: 10px; }
  .pcols { grid-column: 2; justify-content: flex-start; }
}
.empty, .fine { color: var(--secondary-text-color); }
.empty { margin: 14px 0 4px; line-height: 1.45; }
.fine { margin: 0; font-size: 12px; word-break: break-all; }
.offline {
  margin-top: 14px; width: 100%;
  display: flex; gap: 10px; align-items: flex-start;
  border: 1px solid color-mix(in srgb, var(--error-color, #d64545) 45%, transparent);
  background: transparent; border-radius: 10px; padding: 12px;
}
.offline ha-icon { color: var(--error-color, #d64545); flex: none; --mdc-icon-size: 20px; }
.offline strong, .offline small { display: block; }
.offline small { margin-top: 2px; color: var(--secondary-text-color); line-height: 1.35; }
button:focus-visible { outline: 2px solid var(--primary-color); outline-offset: 2px; }
`;

const EDITOR_CSS = `
:host { display: block; color: var(--primary-text-color); }
.field { display: flex; flex-direction: column; gap: 6px; margin-bottom: 14px; font-weight: 600; }
select {
  width: 100%; box-sizing: border-box; font: inherit; font-weight: 400;
  color: var(--primary-text-color);
  background: var(--card-background-color, var(--primary-background-color));
  border: 1px solid var(--divider-color);
  border-radius: 8px; padding: 10px 12px;
}
.tools { display: flex; align-items: center; gap: 12px; margin-bottom: 6px; }
.tools button {
  font: inherit; background: none; border: 0; padding: 0; cursor: pointer;
  color: var(--primary-color); font-weight: 600;
}
.count { margin-left: auto; color: var(--secondary-text-color); font-size: 12px; }
.hint, .ver { color: var(--secondary-text-color); font-size: 12.5px; line-height: 1.4; margin: 0 0 10px; }
.ver { margin-top: 14px; }
.entities { max-height: 420px; overflow: auto; }
.group { margin-bottom: 8px; }
.group-h, .entity {
  display: flex; align-items: center; gap: 10px; cursor: pointer;
}
.group-h {
  position: sticky; top: 0; z-index: 1;
  padding: 8px 2px 4px;
  background: var(--card-background-color, var(--primary-background-color));
  font-weight: 700;
}
.group-h em { margin-left: auto; font-style: normal; color: var(--secondary-text-color); font-weight: 500; font-size: 12px; }
.entity { padding: 6px 2px 6px 22px; }
.entity.col { padding-left: 0; }
.cols { display: flex; flex-wrap: wrap; gap: 8px 16px; }
.entity span { line-height: 1.3; }
input[type="checkbox"] { width: 18px; height: 18px; margin: 0; accent-color: var(--primary-color); flex: none; }
`;

function cardSignature(hass, config) {
  if (!hass || !config) return "";
  const practice = practiceOf(hass, config.entity);
  if (!practice) return `missing|${config.entity}|${language(hass)}`;
  const parts = siblings(hass, practice.slug).map((state) => {
    const a = state.attributes || {};
    return [
      state.entity_id, state.state, a.praxis, a.friendly_name, a.icon, a.gueltig_bis,
      a.inhaber, a.terminal, a.kartentyp, a.verifiziert, a.versuche_uebrig,
      a.hersteller, a.produkt, a.rechner, a.version, a.seit, a.fehler, a.hinweise, a.getrennt,
    ].map((part) => JSON.stringify(part ?? null)).join("~");
  });
  return [language(hass), config.entity, JSON.stringify(config.show ?? null), parts.join("\n")].join("|");
}

function editorSignature(hass, config) {
  const practice = practiceOf(hass, config?.entity);
  const entries = practice
    ? siblings(hass, practice.slug).map((state) => `${state.entity_id}:${state.attributes?.friendly_name}:${state.attributes?.praxis}`)
    : [];
  return JSON.stringify({
    lang: language(hass),
    entity: config?.entity || "",
    show: config?.show ?? null,
    practices: findPractices(hass).map((item) => `${item.entityId}:${item.name}`),
    entries,
  });
}

function practicesSignature(hass, config) {
  const parts = findPractices(hass).flatMap((practice) => siblings(hass, practice.slug).map((state) => {
    const a = state.attributes || {};
    return [state.entity_id, state.state, a.praxis, a.kartentyp, a.inhaber, a.gueltig_bis, a.verifiziert].map((part) => JSON.stringify(part ?? null)).join("~");
  }));
  return [language(hass), JSON.stringify(config?.practices ?? null), JSON.stringify(config?.columns ?? null), parts.join("\n")].join("|");
}

function practicesEditorSignature(hass, config) {
  return JSON.stringify({
    lang: language(hass),
    practices: findPractices(hass).map((item) => `${item.entityId}:${item.name}`),
    selected: config?.practices ?? null,
    columns: config?.columns ?? null,
  });
}

function fire(node, type, detail) {
  node.dispatchEvent(new CustomEvent(type, { bubbles: true, composed: true, detail }));
}

if (typeof HTMLElement !== "undefined") {
  class TiMonitorCard extends HTMLElement {
    static getConfigElement() {
      return document.createElement("ti-monitor-card-editor");
    }

    static getStubConfig(hass) {
      const first = findPractices(hass)[0];
      return first ? { entity: first.entityId } : { entity: "" };
    }

    constructor() {
      super();
      this.attachShadow({ mode: "open" });
      this.shadowRoot.addEventListener("click", (event) => {
        const node = event.target instanceof Element ? event.target.closest("[data-entity]") : null;
        if (!node) return;
        fire(this, "hass-more-info", { entityId: node.dataset.entity });
      });
    }

    setConfig(config) {
      if (!config || typeof config !== "object" || Array.isArray(config))
        throw new Error("TI-Monitor: Konfiguration fehlt");
      this._config = config;
      this._paint();
    }

    set hass(value) {
      this._hass = value;
      const sig = cardSignature(value, this._config);
      if (sig === this._sig) return;
      this._paint();
    }

    connectedCallback() {
      this._clock = setInterval(() => this._paint(), 30000);
      this._paint();
    }

    disconnectedCallback() {
      clearInterval(this._clock);
    }

    getCardSize() {
      return 5;
    }

    _paint() {
      if (!this.shadowRoot || !this._config) return;
      this.shadowRoot.innerHTML = `<style>${CARD_CSS}</style>${cardHtml(this._hass, this._config)}`;
      this._sig = cardSignature(this._hass, this._config);
    }
  }

  class TiMonitorCardEditor extends HTMLElement {
    constructor() {
      super();
      this.attachShadow({ mode: "open" });
      this.shadowRoot.addEventListener("change", (event) => this._onChange(event));
      this.shadowRoot.addEventListener("click", (event) => this._onClick(event));
    }

    setConfig(config) {
      if (!config || typeof config !== "object" || Array.isArray(config))
        throw new Error("TI-Monitor: Konfiguration fehlt");
      this._config = config;
      this._paint();
    }

    set hass(value) {
      this._hass = value;
      const sig = editorSignature(value, this._config);
      if (sig === this._sig) return;
      this._paint();
    }

    connectedCallback() {
      this._paint();
    }

    _paint() {
      if (!this.shadowRoot || !this._config) return;
      this.shadowRoot.innerHTML = `<style>${EDITOR_CSS}</style>${editorHtml(this._hass, this._config)}`;
      for (const input of this.shadowRoot.querySelectorAll("input[data-mixed]")) input.indeterminate = true;
      this._sig = editorSignature(this._hass, this._config);
    }

    _emit(config) {
      this._config = config;
      fire(this, "config-changed", { config });
      this._paint();
    }

    _onClick(event) {
      const button = event.target instanceof Element ? event.target.closest("button[data-action]") : null;
      if (!button || !this._config) return;
      if (button.dataset.action === "all") this._emit(applyConfig(this._config, { show: null }));
      if (button.dataset.action === "none") this._emit(applyConfig(this._config, { show: [] }));
    }

    _onChange(event) {
      const input = event.target;
      if (!(input instanceof Element) || !this._config) return;
      if (input.dataset.role === "practice") {
        this._emit(applyConfig(this._config, { entity: input.value, show: null }));
        return;
      }
      if (!(input instanceof HTMLInputElement)) return;
      if (input.dataset.group) {
        const on = input.dataset.mixed === "1" ? true : input.checked;
        for (const box of this.shadowRoot.querySelectorAll(`input[data-group-member="${input.dataset.group}"]`))
          box.checked = on;
      }
      if (input.dataset.group || input.dataset.entity) {
        const show = [...this.shadowRoot.querySelectorAll("input[data-entity]")]
          .filter((box) => box.checked)
          .map((box) => box.dataset.entity);
        this._emit(applyConfig(this._config, { show }));
      }
    }
  }

  class TiMonitorPracticesCard extends HTMLElement {
    static getConfigElement() {
      return document.createElement("ti-monitor-practices-card-editor");
    }

    static getStubConfig() {
      return {};
    }

    constructor() {
      super();
      this.attachShadow({ mode: "open" });
      this.shadowRoot.addEventListener("click", (event) => {
        const node = event.target instanceof Element ? event.target.closest("[data-entity]") : null;
        if (!node) return;
        fire(this, "hass-more-info", { entityId: node.dataset.entity });
      });
    }

    setConfig(config) {
      if (!config || typeof config !== "object" || Array.isArray(config))
        throw new Error("TI-Monitor: Konfiguration fehlt");
      this._config = config;
      this._paint();
    }

    set hass(value) {
      this._hass = value;
      if (practicesSignature(value, this._config) === this._sig) return;
      this._paint();
    }

    connectedCallback() {
      this._clock = setInterval(() => this._paint(), 30000);
      this._paint();
    }

    disconnectedCallback() {
      clearInterval(this._clock);
    }

    getCardSize() {
      const count = findPractices(this._hass).filter((practice) => practiceSelected(this._config, practice.entityId)).length;
      return Math.max(2, Math.min(10, 1 + count));
    }

    _paint() {
      if (!this.shadowRoot || !this._config) return;
      this.shadowRoot.innerHTML = `<style>${CARD_CSS}</style>${practicesCardHtml(this._hass, this._config)}`;
      this._sig = practicesSignature(this._hass, this._config);
    }
  }

  class TiMonitorPracticesCardEditor extends HTMLElement {
    constructor() {
      super();
      this.attachShadow({ mode: "open" });
      this.shadowRoot.addEventListener("change", (event) => this._onChange(event));
      this.shadowRoot.addEventListener("click", (event) => this._onClick(event));
    }

    setConfig(config) {
      if (!config || typeof config !== "object" || Array.isArray(config))
        throw new Error("TI-Monitor: Konfiguration fehlt");
      this._config = config;
      this._paint();
    }

    set hass(value) {
      this._hass = value;
      if (practicesEditorSignature(value, this._config) === this._sig) return;
      this._paint();
    }

    connectedCallback() {
      this._paint();
    }

    _paint() {
      if (!this.shadowRoot || !this._config) return;
      this.shadowRoot.innerHTML = `<style>${EDITOR_CSS}</style>${practicesEditorHtml(this._hass, this._config)}`;
      this._sig = practicesEditorSignature(this._hass, this._config);
    }

    _emit(config) {
      this._config = config;
      fire(this, "config-changed", { config });
      this._paint();
    }

    _onClick(event) {
      const button = event.target instanceof Element ? event.target.closest("button[data-action]") : null;
      if (!button || !this._config) return;
      if (button.dataset.action === "all") this._emit(applyConfig(this._config, { practices: null }));
      if (button.dataset.action === "none") this._emit(applyConfig(this._config, { practices: [] }));
    }

    _onChange(event) {
      const input = event.target;
      if (!(input instanceof HTMLInputElement) || !this._config) return;
      if (input.dataset.column) {
        const picked = new Set([...this.shadowRoot.querySelectorAll("input[data-column]")].filter((box) => box.checked).map((box) => box.dataset.column));
        this._emit(applyConfig(this._config, { columns: COLUMN_ORDER.filter((key) => picked.has(key)) }));
        return;
      }
      if (input.dataset.practice) {
        const practices = [...this.shadowRoot.querySelectorAll("input[data-practice]")].filter((box) => box.checked).map((box) => box.dataset.practice);
        this._emit(applyConfig(this._config, { practices }));
      }
    }
  }

  if (!customElements.get("ti-monitor-card")) customElements.define("ti-monitor-card", TiMonitorCard);
  if (!customElements.get("ti-monitor-card-editor")) customElements.define("ti-monitor-card-editor", TiMonitorCardEditor);
  if (!customElements.get("ti-monitor-practices-card")) customElements.define("ti-monitor-practices-card", TiMonitorPracticesCard);
  if (!customElements.get("ti-monitor-practices-card-editor")) customElements.define("ti-monitor-practices-card-editor", TiMonitorPracticesCardEditor);

  window.customCards = window.customCards || [];
  const docs = "https://github.com/JImmyB0nes/TI-Monitor/blob/main/homeassistant/ti-monitor-card/README.md";
  if (!window.customCards.some((card) => card.type === "ti-monitor-card")) {
    window.customCards.push({
      type: "ti-monitor-card",
      name: "TI-Monitor",
      description: "Konnektor, VPN, Karten und Zertifikate einer Praxis. Entitäten per Haken auswählbar.",
      preview: true,
      documentationURL: docs,
    });
  }
  if (!window.customCards.some((card) => card.type === "ti-monitor-practices-card")) {
    window.customCards.push({
      type: "ti-monitor-practices-card",
      name: "TI-Monitor Praxen",
      description: "Alle Praxen kompakt in einer Liste. Spalten und Praxen per Haken auswählbar.",
      preview: true,
      documentationURL: docs,
    });
  }
}
