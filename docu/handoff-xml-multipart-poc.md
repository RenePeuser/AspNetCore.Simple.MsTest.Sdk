# XML + Multipart im Test-SDK (Stand 2026-12-18, Branch develop)

Beide Schritte sind fertig und getestet.

## XML
- Das SDK erkennt XML selbst: Request (raw `<...`, Content-Type-Header, Endpoint-Metadata, MVC-Input-Formatter) und Response (Content-Type).
- Eine XML-API wird mit `*.xml`-Dateien getestet, nie mit `*.json`:
  - Payload-Datei = genau das gesendete XML.
  - Snapshot-Datei = nur der XML-Body (kein Status, keine Header; der Status bleibt bei `Produces(...)`).
- Der Vergleich läuft intern über das umgewandelte JSON (`XmlToJsonConverter`), damit Ignore-Regeln und Diffs gleich bleiben.
- Falsches Format (`.json` für XML und umgekehrt):
  - vor dem Call, wenn der Endpoint XML deklariert (`EndpointValidator`, `[Produces]`/`[Consumes]`/`Accepts<T>`);
  - nach dem Call am echten Content-Type (`ContentTypeHeaderValidationStep`).
  - Eine reine JSON-Deklaration zählt vorab nicht: Minimal APIs deklarieren `application/json` standardmäßig, auch bei XML-Negotiation.
- `writeResponse` zeichnet das Roh-XML auf (`XmlSnapshotWriter`, aufgerufen aus `JsonComparisonStep.RecordXmlSnapshot`), ohne ungenutzte `xmlns:xsi/xsd`.
- Aufzeichnen überschreibt auch absichtlich falsche Snapshots (z. B. `ErrorResponseWrongDetail`, `NormalizedPerson`) - danach von Hand zurücksetzen.
- Fluent-Namen heißen weiter `AcceptsFromEmbeddedJson` / `ExpectedResponseFromEmbeddedJson` und nehmen auch `.xml`.

## Multipart
- `AcceptsMultipart(form => form.WithField(..).WithJson(..).WithFile(..).WithEmbeddedFile(..))`; Curl zeigt `--form`.
- Bei Endpoint-Validation-Fehlern zeigt die `Request`-Zeile die Form-Teile.
- Einschränkung: `{param}`-Platzhalter werden in Form-Teilen nicht ersetzt.

## Testergebnisse
Controllers.Xml 195 (je Adapter), MinimalApi.Xml 451 / 463 / 463, Controllers.Test 270 (+1 skip), MinimalApi.Test 451, xUnit v3/TUnit Controllers 271 (1 skip), MinimalApi 463, Analyzers 34, CodeFixes 8, Core.Test 603/604 (bekannter Zeitzonen-Fehler).

## Hinweis
`dotnet format` nie projektweit ausführen: es entfernt in vielen Dateien das abschließende Newline. Nur einzelne Dateien formatieren (`--include`).
