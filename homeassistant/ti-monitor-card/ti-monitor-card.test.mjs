import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { dirname, join } from "node:path";
import test from "node:test";
import { fileURLToPath } from "node:url";
import {
  applyConfig,
  barWidth,
  belongs,
  cardHtml,
  columnOn,
  daysTone,
  editorHtml,
  entityKey,
  findPractices,
  groupOf,
  isShown,
  practiceOf,
  practiceSelected,
  practicesCardHtml,
  practicesEditorHtml,
  siblings,
  slugFromStatus,
  statusTone,
} from "./ti-monitor-card.js";

const here = dirname(fileURLToPath(import.meta.url));

function ent(id, state, attributes = {}) {
  return { entity_id: id, state: String(state), attributes };
}

function hassOf(states, language = "de") {
  const map = {};
  for (const state of states) map[state.entity_id] = state;
  return { language, states: map };
}

function praxis() {
  const p = "Praxis A";
  return [
    ent("sensor.timonitor_praxis_status", "ok", { praxis: p, friendly_name: `${p} Status`, hinweise: ["Hinweis eins"] }),
    ent("binary_sensor.timonitor_praxis_erreichbar", "on", { praxis: p, friendly_name: `${p} Konnektor erreichbar`, icon: 'mdi:vpn" onload="alert(1)' }),
    ent("binary_sensor.timonitor_praxis_vpn_ti", "off", { praxis: p, friendly_name: `${p} VPN TI` }),
    ent("binary_sensor.timonitor_praxis_vpn_sis", "on", { praxis: p, friendly_name: `${p} VPN SIS`, seit: "2026-11-28T08:00:00+01:00" }),
    ent("sensor.timonitor_praxis_betriebsfehler", "0", { praxis: p, friendly_name: `${p} Betriebsfehler` }),
    ent("sensor.timonitor_praxis_karten", "4", { praxis: p, friendly_name: `${p} Karten gesteckt` }),
    ent("sensor.timonitor_praxis_terminals", "2", { praxis: p, friendly_name: `${p} Terminals verbunden`, getrennt: ["Raum 2"] }),
    ent("sensor.timonitor_praxis_terminal_ct71", "Empfang", {
      praxis: p, friendly_name: `${p} Terminal Empfang`, ctid: "CT71", ip: "10.0.0.71",
      hersteller: "Samsung", produkt: "sTec 7200", firmware: "1.0.9.11", hardware: "2.0",
      verbunden: true, slots: 2, physisch: true,
    }),
    ent("binary_sensor.timonitor_praxis_terminal_ct71_verbunden", "on", {
      praxis: p, friendly_name: `${p} Terminal Empfang verbunden`, ip: "10.0.0.71", firmware: "1.0.9.11",
    }),
    ent("sensor.timonitor_praxis_terminal_ct72", "Zimmer 2", {
      praxis: p, friendly_name: `${p} Terminal Zimmer 2`, ctid: "CT72", ip: "10.0.0.72",
      hersteller: "Samsung", firmware: "1.0.9.11", verbunden: false,
    }),
    ent("binary_sensor.timonitor_praxis_terminal_ct72_verbunden", "off", {
      praxis: p, friendly_name: `${p} Terminal Zimmer 2 verbunden`,
    }),
    ent("binary_sensor.timonitor_praxis_smcb_gesteckt", "on", { praxis: p, friendly_name: `${p} SMC-B gesteckt` }),
    ent("sensor.timonitor_praxis_smcb_pin", "verified", { praxis: p, friendly_name: `${p} SMC-B PIN`, verifiziert: true }),
    ent("binary_sensor.timonitor_praxis_live_ereignisse", "on", { praxis: p, friendly_name: `${p} Live-Ereignisse` }),
    ent("sensor.timonitor_praxis_firmware", "5.1.8", { praxis: p, friendly_name: `${p} Konnektor-Firmware`, hersteller: "Secunet", produkt: "Konnektor" }),
    ent("sensor.timonitor_praxis_letzter_abruf", "2026-11-28T08:00:00+01:00", { praxis: p }),
    ent("sensor.timonitor_praxis_app_lebenszeichen", "2026-11-28T08:00:00+01:00", { praxis: p, rechner: "EMPFANG", version: "1.3.2" }),
    ent("sensor.timonitor_praxis_smcb_083818_ablauf", "47", { praxis: p, kartentyp: "SMC-B", inhaber: "Kurz", gueltig_bis: "2026-12-01" }),
    ent("sensor.timonitor_praxis_hba_111111_ablauf", "1047", { praxis: p, kartentyp: "HBA", inhaber: "Lang", gueltig_bis: "2028-03-03" }),
    ent("sensor.timonitor_praxis_konnektor_ablauf", "10", { praxis: p, kartentyp: "Konnektor-Zertifikat", gueltig_bis: "2026-12-08" }),
    ent("sensor.timonitor_praxis_nord_status", "ok", { praxis: "Praxis Nord", friendly_name: "Praxis Nord Status" }),
    ent("binary_sensor.timonitor_praxis_nord_vpn_ti", "on", { praxis: "Praxis Nord", friendly_name: "NUR-NORD" }),
    ent("sensor.timonitor_praxis_nord_west_status", "warnung", { praxis: "West", friendly_name: "West Status" }),
  ];
}

function inputTag(html, entityId) {
  const escaped = entityId.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
  const match = html.match(new RegExp(`<input\\b[^>]*data-entity="${escaped}"[^>]*>`));
  assert.ok(match, entityId);
  return match[0];
}

test("slugs stay inside their practice", () => {
  const hass = hassOf(praxis());
  assert.equal(slugFromStatus("sensor.timonitor_praxis_nord_west_status"), "praxis_nord_west");
  assert.equal(slugFromStatus("binary_sensor.timonitor_praxis_vpn_ti"), null);
  assert.equal(entityKey("sensor.timonitor_praxis_smcb_083818_ablauf", "praxis"), "smcb_083818_ablauf");

  const slugs = findPractices(hass).map((item) => item.slug);
  assert.deepEqual(slugs, ["praxis", "praxis_nord", "praxis_nord_west"]);
  assert.equal(belongs("timonitor_praxis_nord_vpn_ti", "praxis", slugs), false);
  assert.equal(belongs("timonitor_praxis_vpn_ti", "praxis", slugs), true);
  assert.equal(belongs("timonitor_praxis_nord_west_status", "praxis_nord", slugs), false);
  assert.equal(belongs("timonitor_praxis_nord_vpn_ti", "praxis_nord", slugs), true);

  assert.equal(practiceOf(hass, "binary_sensor.timonitor_praxis_nord_vpn_ti").slug, "praxis_nord");
  assert.equal(practiceOf(hass, "binary_sensor.timonitor_praxis_vpn_ti").entityId, "sensor.timonitor_praxis_status");
  assert.equal(siblings(hass, "praxis").length, 20);
  assert.equal(siblings(hass, "praxis_nord").length, 2);
  assert.equal(siblings(hass, "praxis_nord_west").length, 1);
});

test("thresholds match the app", () => {
  assert.equal(daysTone(-1), "bad");
  assert.equal(daysTone(0), "bad");
  assert.equal(daysTone(7), "bad");
  assert.equal(daysTone(8), "warn");
  assert.equal(daysTone(30), "warn");
  assert.equal(daysTone(31), "soon");
  assert.equal(daysTone(90), "soon");
  assert.equal(daysTone(91), "ok");
  assert.equal(daysTone(Number.NaN), "muted");
  assert.equal(barWidth(-3), 100);
  assert.equal(barWidth(0), 8);
  assert.equal(barWidth(10), 11);
  assert.equal(barWidth(47), 52);
  assert.equal(barWidth(90), 100);
  assert.equal(barWidth(1047), 100);
  assert.equal(statusTone("stoerung"), "bad");
  assert.equal(statusTone("abfrage_abgelehnt"), "warn");
  assert.equal(groupOf("clientsystem_ab12_ablauf"), "certs");
  assert.equal(groupOf("firmware"), "system");
  assert.equal(groupOf("neu"), "other");
});

test("card renders the practice and hides other practices", () => {
  const html = cardHtml(hassOf(praxis()), { entity: "sensor.timonitor_praxis_status" });
  assert.match(html, /Praxis A/);
  assert.match(html, /Secunet · Konnektor/);
  assert.match(html, /VPN TI/);
  assert.match(html, /Getrennt/);
  assert.match(html, /1 getrennt/);
  assert.match(html, /Verifiziert/);
  assert.match(html, /Hinweis eins/);
  assert.match(html, /EMPFANG/);
  assert.equal(html.includes("NUR-NORD"), false);
  assert.equal(html.includes("onload"), false);
  assert.match(html, /mdi:server-network/);
  const konnektor = html.indexOf("Konnektor-Zertifikat");
  const kurz = html.indexOf("SMC-B · Kurz");
  const lang = html.indexOf("HBA · Lang");
  assert.ok(konnektor >= 0 && konnektor < kurz && kurz < lang);
  assert.match(html, /data-entity="sensor\.timonitor_praxis_smcb_083818_ablauf"[^>]*--ti-soon[^>]*--w:52%/);
  assert.match(html, /data-entity="sensor\.timonitor_praxis_konnektor_ablauf"[^>]*--ti-warn[^>]*--w:11%/);
});

test("ticks choose the entities", () => {
  const hass = hassOf(praxis());
  const onlyVpn = cardHtml(hass, {
    entity: "binary_sensor.timonitor_praxis_vpn_ti",
    show: ["binary_sensor.timonitor_praxis_vpn_ti"],
  });
  assert.match(onlyVpn, /VPN TI/);
  assert.equal(onlyVpn.includes("Betriebsfehler"), false);
  assert.equal(onlyVpn.includes("SMC-B · Kurz"), false);
  assert.equal(onlyVpn.includes("Hinweis eins"), false);
  assert.equal(onlyVpn.includes("Secunet"), false);
  assert.match(onlyVpn, /Praxis A/);

  const none = cardHtml(hass, { entity: "sensor.timonitor_praxis_status", show: [] });
  assert.match(none, /Keine Entität ausgewählt/);
  assert.equal(isShown({}, "sensor.x"), true);
  assert.equal(isShown({ show: ["sensor.x"] }, "sensor.y"), false);
});

test("unavailable practice collapses, unreachable connector does not", () => {
  const states = praxis().map((state) =>
    state.entity_id.endsWith("_status") && state.entity_id.includes("timonitor_praxis_status")
      ? { ...state, state: "unavailable" }
      : state
  );
  const offline = cardHtml(hassOf(states), { entity: "sensor.timonitor_praxis_status" });
  assert.match(offline, /Praxisrechner meldet sich nicht/);
  assert.equal(offline.includes("VPN TI"), false);

  const down = cardHtml(hassOf(praxis().map((state) =>
    state.entity_id === "sensor.timonitor_praxis_status" ? { ...state, state: "nicht_erreichbar" } : state
  )), { entity: "sensor.timonitor_praxis_status" });
  assert.match(down, /Nicht erreichbar/);
  assert.match(down, /VPN TI/);
});

test("empty, missing, english and escaped names", () => {
  assert.match(cardHtml({ language: "de", states: {} }, {}), /Karteneinstellungen/);
  assert.match(cardHtml(hassOf([]), { entity: "sensor.timonitor_weg_status" }), /nicht vorhanden/);
  const hostile = cardHtml(hassOf([
    ent("sensor.timonitor_praxis_status", "ok", { praxis: '<img src=x onerror=alert(1)>' }),
  ]), { entity: "sensor.timonitor_praxis_status" });
  assert.match(hostile, /&lt;img/);
  assert.equal(hostile.includes("<img"), false);

  const english = cardHtml(hassOf([
    ent("sensor.timonitor_praxis_status", "ok", { praxis: "Practice" }),
    ent("binary_sensor.timonitor_praxis_erreichbar", "on", { praxis: "Practice" }),
  ], "en"), { entity: "sensor.timonitor_praxis_status" });
  assert.match(english, /Connector/);
  assert.match(english, /Connected/);
});

test("overdue certificate is labeled", () => {
  const html = cardHtml(hassOf([
    ent("sensor.timonitor_praxis_status", "ok", { praxis: "P" }),
    ent("sensor.timonitor_praxis_smcb_1_ablauf", "-2", { praxis: "P", kartentyp: "SMC-B", inhaber: "Alt", gueltig_bis: "2020-01-02" }),
  ]), { entity: "sensor.timonitor_praxis_status" });
  assert.match(html, /überfällig/);
  assert.match(html, /2020/);
  assert.match(html, /--ti-bad[^>]*--w:100%/);
});

test("terminals show their firmware in one row per device", () => {
  const html = cardHtml(hassOf(praxis()), { entity: "sensor.timonitor_praxis_status" });
  // Eigene Gruppe, ein Geraet, eine Zeile – die Verbindungswacht taucht nicht separat auf.
  assert.match(html, /<h3>Kartenterminals<\/h3>/);
  assert.equal(html.match(/Terminal Zimmer 2 verbunden/g)?.length, undefined);
  const rows = html.match(/<button[^>]*class="row[^"]*"[^>]*data-entity="[^"]*terminal_ct[^"]*"/g) || [];
  assert.equal(rows.length, 2);

  // Firmware steht rechts, Hersteller · Produkt · IP darunter.
  const ct71 = html.match(/<button[^>]*terminal_ct71"[\s\S]*?<\/button>/)[0];
  assert.match(ct71, /<span class="val">1\.0\.9\.11<\/span>/);
  assert.match(ct71, /Samsung · sTec 7200 · 10\.0\.0\.71/);
  assert.equal(ct71.includes("Terminal Empfang"), true);

  // Getrenntes Geraet faellt auf, die Firmware bleibt trotzdem lesbar.
  const ct72 = html.match(/<button[^>]*terminal_ct72"[\s\S]*?<\/button>/)[0];
  assert.match(ct72, /class="row alert"/);
  assert.match(ct72, /1\.0\.9\.11/);
  assert.match(ct72, /mdi:credit-card-off-outline/);
});

test("terminal without firmware is not silently dropped", () => {
  const html = cardHtml(hassOf([
    ent("sensor.timonitor_praxis_status", "ok", { praxis: "P" }),
    ent("sensor.timonitor_praxis_terminal_ct9", "K9", { praxis: "P", friendly_name: "P Terminal K9", ctid: "CT9", verbunden: true }),
  ]), { entity: "sensor.timonitor_praxis_status" });
  assert.match(html, /<h3>Kartenterminals<\/h3>/);
  assert.match(html, /data-entity="sensor\.timonitor_praxis_terminal_ct9"/);
  assert.match(html, /<span class="val">Unbekannt<\/span>/);
});

test("terminal entities group as terminals, not as other", () => {
  assert.equal(groupOf("terminal_ct71"), "terminals");
  assert.equal(groupOf("terminal_ct71_verbunden"), "terminals");
  assert.equal(groupOf("terminals"), "cards");
  assert.equal(groupOf("firmware"), "system");
});

test("editor checkboxes follow show", () => {
  const hass = hassOf(praxis());
  const all = editorHtml(hass, { entity: "sensor.timonitor_praxis_status" });
  assert.match(inputTag(all, "binary_sensor.timonitor_praxis_vpn_ti"), / checked/);
  assert.match(all, /data-group="state" checked/);

  const partial = editorHtml(hass, {
    entity: "sensor.timonitor_praxis_status",
    show: siblings(hass, "praxis").map((state) => state.entity_id).filter((id) => !id.endsWith("_vpn_ti")),
  });
  assert.equal(/ checked/.test(inputTag(partial, "binary_sensor.timonitor_praxis_vpn_ti")), false);
  assert.match(inputTag(partial, "sensor.timonitor_praxis_status"), / checked/);
  assert.match(partial, /data-group="state" data-mixed="1"/);

  const none = editorHtml(hass, { entity: "sensor.timonitor_praxis_status", show: [] });
  assert.match(none, /0 von 20/);

  const same = hassOf([
    ent("sensor.timonitor_praxis_status", "ok", { praxis: "Gleich" }),
    ent("sensor.timonitor_praxis_nord_status", "ok", { praxis: "Gleich" }),
  ]);
  const options = editorHtml(same, { entity: "sensor.timonitor_praxis_status" });
  assert.match(options, /Gleich \(praxis\)/);
  assert.match(options, /Gleich \(praxis_nord\)/);
});

test("applyConfig keeps unrelated keys and clears show", () => {
  const cleared = applyConfig({ entity: "a", view_layout: "panel", show: ["x"] }, { show: null });
  assert.deepEqual(cleared, { entity: "a", view_layout: "panel" });
  const listed = applyConfig({ entity: "a" }, { entity: "b", show: ["c"] });
  assert.equal(listed.entity, "b");
  assert.deepEqual(listed.show, ["c"]);
});

function many() {
  const row = (slug, name, status, extra = []) => [
    ent(`sensor.timonitor_${slug}_status`, status, { praxis: name }),
    ent(`binary_sensor.timonitor_${slug}_vpn_ti`, "on", { praxis: name }),
    ent(`binary_sensor.timonitor_${slug}_vpn_sis`, slug === "muster" ? "off" : "on", { praxis: name }),
    ent(`binary_sensor.timonitor_${slug}_smcb_gesteckt`, "on", { praxis: name }),
    ent(`sensor.timonitor_${slug}_smcb_1_ablauf`, slug === "nord" ? "12" : "400", { praxis: name, kartentyp: "SMC-B", inhaber: name }),
    ...(slug === "nord" ? [ent("sensor.timonitor_nord_hba_2_ablauf", "900", { praxis: name, kartentyp: "HBA", inhaber: "Lang" })] : []),
    ...extra,
  ];
  return [
    ...row("muster", "Praxis Dr. Muster", "ok"),
    ...row("nord", "Praxis Nord", "warnung"),
    ent("sensor.timonitor_sued_status", "unavailable", { praxis: "Praxis Süd" }),
    ent("binary_sensor.timonitor_sued_vpn_ti", "on", { praxis: "Praxis Süd" }),
  ];
}

test("practices card lists every practice, worst first, nearest certificate", () => {
  const html = practicesCardHtml(hassOf(many()), {});
  assert.match(html, /4 Praxen|3 Praxen/);
  assert.match(html, /Praxis Süd/);
  assert.match(html, /Nicht verfügbar/);
  assert.match(html, /Warnung/);
  assert.match(html, /SMC-B 12 d/);
  assert.equal(html.includes("900"), false);
  assert.ok(html.indexOf("Praxis Süd") < html.indexOf("Praxis Dr. Muster"));
  assert.match(html, />TI</);
  assert.match(html, />SIS</);
  const only = practicesCardHtml(hassOf(many()), {
    practices: ["sensor.timonitor_muster_status"],
    columns: ["vpn_ti"],
  });
  assert.match(only, /Praxis Dr. Muster/);
  assert.equal(only.includes("Praxis Nord"), false);
  assert.equal(only.includes("SIS"), false);
  assert.match(only, />TI</);
  assert.equal(columnOn({}, "pin"), false);
  assert.equal(columnOn({}, "cert"), true);
  assert.equal(practiceSelected({ practices: ["a"] }, "b"), false);
});

test("practices editor ticks columns and practices", () => {
  const hass = hassOf(many());
  const html = practicesEditorHtml(hass, {});
  assert.match(html, /data-column="vpn_ti" checked/);
  assert.equal(/data-column="pin" checked/.test(html), false);
  assert.match(html, /data-practice="sensor.timonitor_nord_status" checked/);
  const hidden = practicesEditorHtml(hass, { practices: ["sensor.timonitor_nord_status"], columns: ["cert"] });
  assert.match(hidden, /data-practice="sensor\.timonitor_nord_status" checked/);
  assert.equal(hidden.includes('data-practice="sensor.timonitor_muster_status" checked'), false);
  assert.match(hidden, /data-column="cert" checked/);
  assert.equal(/data-column="vpn_ti" checked/.test(hidden), false);
});

test("applyConfig clears practice and column lists", () => {
  const cleared = applyConfig({ practices: ["a"], columns: ["cert"], entity: "e" }, { practices: null, columns: null });
  assert.deepEqual(cleared, { entity: "e" });
});

test("dist copy matches the source", () => {
  const source = readFileSync(join(here, "ti-monitor-card.js"));
  const dist = readFileSync(join(here, "../../dist/ti-monitor-card.js"));
  assert.deepEqual(source, dist);
});
