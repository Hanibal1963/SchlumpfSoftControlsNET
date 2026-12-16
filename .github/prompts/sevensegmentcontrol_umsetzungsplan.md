# Umsetzungsplan: SevenSegmentControl

## Ziel und Ausgangslage

Dieser Plan beschreibt die spätere Umsetzung der Punkte 12.1 bis 12.5 aus `SchlumpfSoftControlsNET/geplante Erweiterungen.md`. Er implementiert noch keine Erweiterung. Ziel sind eine erweiterbare Musterbibliothek, Blink- und Alarmmodus, Übergangsanimationen, Formatierung und Datenbindung.

`SingleDigit` zeichnet sieben Segmente sowie optionale Dezimal- und Doppelpunkte. `DigitValue` speichert den Eingabestring; kulturabhängig als `Int32` lesbare ganze Zahlen werden auf 0 bis 9 begrenzt, sonst entscheidet das erste Zeichen. `Nothing`, leer oder nicht unterstützt ergibt das inaktive Muster. `CustomBitPattern` speichert einen `Int32` unverändert, gezeichnet werden nur Bits 0 bis 6. Das interne `CharacterPattern` und `GetDigitPattern` enthalten bereits A–F, Minus und weitere Buchstaben und Sonderzeichen; Punkt 12.1 beginnt daher mit einer Bestandsaufnahme statt deren erneuter Einführung.

`MultiDigit.Value` ist bereits eine öffentliche String-Eigenschaft und verteilt Zeichen rechtsbündig von rechts nach links. Ein Punkt aktiviert den Dezimalpunkt einer Stelle und belegt keine eigene Anzeige. Gleiche Wertzuweisungen erzeugen keine wertbedingte Aktualisierung; bei `DigitCount` werden Einzelanzeigen neu erzeugt und der gespeicherte Wert erneut angewandt. `DigitPadding` bezeichnet geometrischen Abstand, nicht Textauffüllung. Bestehende WinForms-Eigenschaften können grundsätzlich an Binding teilnehmen; ein typisierter Zahlenkonverter und automatisches Zahlenformat sind damit noch nicht implementiert.

**Empfohlene Reihenfolge: 12.1 → 12.4 → 12.5 → 12.2 → 12.3.** Eine stabile Zeichenzuordnung bildet die Grundlage für Formatierung; diese definiert die Anzeige für gebundene Zahlen und Texte. Blinken ergänzt danach eine vom logischen Inhalt getrennte Darstellung. Übergänge folgen zuletzt, damit sie Änderungen aus Formatierung, Binding und Blinkzustand koordiniert darstellen können. Jede Erweiterung bleibt unabhängig von späteren Funktionen verwendbar.

Alle Typ- und API-Namen sind Vorschläge, keine bereits vorhandenen Schnittstellen. Entscheidungen über Mehrdeutigkeiten und öffentliches Verhalten vor dem jeweiligen Schritt festlegen. Jede Phase mit Tests und Dokumentation abschließen. Bei größeren Änderungen schrittweise vorgehen und im Guided-Modus vor jedem größeren Schritt Freigabe einholen; keine neuen NuGet-Abhängigkeiten ohne Rücksprache.

## Vorbereitung: Bestand und gemeinsame Grundlagen

1. `SingleDigit.vb`, `MultiDigit.vb`, `CharacterPattern.vb`, `SegmentQualityMode.vb`, Designerdateien, `SevenSegmentControl.md`, Tests unter `SchlumpfSoftControlsNET.Tests/SevenSegment/` und `SchlumpfSoftControlsNET.Demo/FormSevenSegment.vb` prüfen. Öffentliche Eigenschaften, Standardwerte, Designer-Serialisierung, Anzeigegeometrie und Ressourcenlebensdauer festhalten.
2. Regressionstests für bestehende Muster und Fallbacks, `DigitValue`-Zahlengrenzen, `CustomBitPattern`, Punktverteilung, Überlänge, `DigitCount`, Farbberechnung, Qualitätsmodi und gezielte Neuzeichnung erhalten oder gezielt ergänzen. Gleiches `Value` darf externe Änderungen an Kindanzeigen im Standardmodus weiterhin nicht stillschweigend zurücksetzen.
3. Logischen Eingabewert, formatierte Zeichenfolge, Zielmuster und sichtbaren Animationszustand trennen. Neue Funktionen sind optional; beim Abschalten bleibt das bestehende Verhalten einschließlich direkter Änderungen an `Controls` und `CustomBitPattern` erhalten. Keine Zeichen- oder Zahlensemantik allein wegen einer UI-Erweiterung verändern.
4. UI-Thread, Handle-Erstellung, Designer, Sichtbarkeit, Größenwechsel, Neuerzeugen von Digits und Dispose als gemeinsame Lebenszyklusgrenzen festlegen. Neue Timer nur bei Bedarf betreiben und bei Handle-Verlust, Entfernen oder Dispose kontrolliert beenden; keine freigegebenen Kindcontrols ansprechen.
5. API, Guard-Clauses, XML-Kommentare und `SevenSegmentControl.md` je Phase synchron pflegen. Neue öffentliche Funktionen und Typen mit Beispielen dokumentieren; Erweiterungsstatus erst nach Abnahme aktualisieren. Markdown ohne harte Tabs und mit Leerzeilen um Überschriften und Listen verfassen.

**Abnahme:** Bestehende Zuordnung, Darstellung und Repaint-Verträge sind abgesichert; logische Daten und temporäre Darstellung sind eindeutig getrennt.

## 1. Punkt 12.1 – Alphanumerische Musterbibliothek

1. Alle bestehenden Zuordnungen in `GetDigitPattern` und `CharacterPattern` einschließlich Groß-/Kleinschreibung, A–F, Minus, Sonderzeichen und gleicher Muster für verschiedene Zeichen inventarisieren. Neue Zeichen anhand der realen Grenzen von sieben Segmenten auswählen und visuelle Mehrdeutigkeiten dokumentieren.
2. Eine gemeinsame, deterministische Mapping-Tabelle beziehungsweise einen internen Resolver entwerfen. Die bisherige Reihenfolge aus numerischer `Int32`-Interpretation und Auswertung des ersten Zeichens erhalten; `Nothing`, Überlauf und unbekannte Zeichen weiterhin wie dokumentiert behandeln. Optionales alternatives Fallback nur über explizite Konfiguration anbieten.
3. Zusammenhang mit `CustomBitPattern`, sieben sichtbaren Bits, direkter Kindänderung und `MultiDigit` festlegen. Eine spätere `DigitValue`-Zuweisung muss weiterhin das benutzerdefinierte Muster ersetzen; das Mapping darf den gespeicherten `Int32`-Wert nicht stillschweigend begrenzen.
4. Tabellengetriebene Tests für bestehende und neue Zeichen, beide Groß-/Kleinschreibungen, Sonderzeichen, unbekannte Zeichen, leere Werte, kulturabhängige numerische Strings und Überläufe ergänzen. Für optisch ähnliche Zeichen tatsächliche Bitmasken statt angenommener Eindeutigkeit prüfen.
5. Zeichenübersicht, Fallback und Beispiele in `SevenSegmentControl.md` dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Alle bisherigen Zuordnungen und Fallbacks bleiben kompatibel; neue Muster sind nachvollziehbar und in Einzel- und Mehrfachanzeige konsistent.

## 2. Punkt 12.4 – Formatierungsfunktionen

1. Eine optionale `DisplayFormat`-Konfiguration und deren Grammatik für Textauffüllung, Ausrichtung, führende Nullen und Dezimaltrennzeichen definieren. Zwischen `DigitPadding` als Layoutabstand und Zeichenauffüllung unterscheiden. Ohne Formatkonfiguration den bisherigen `Value`- und Verteilungsalgorithmus unverändert verwenden.
2. Quellwert und formatierten Anzeigetext getrennt halten; `Value` nicht durch die Ausgabe überschreiben. Formatregeln für negative Werte, Vorzeichen bei Nullen, leere Werte, Dezimalpunkt, Komma, mehrere Trennzeichen und nicht unterstützte Zeichen festlegen. Ein Dezimalpunkt belegt keine eigene Stelle; mehrstellige oder nicht darstellbare Kulturtrennzeichen ausdrücklich behandeln statt stillschweigend umzudeuten.
3. Belegung der `DigitCount`-Stellen, Überlauf, Abschneiden beziehungsweise Fehler, Rundung und Kultur einschließlich `Nothing` definieren. Bestehendes Abschneideverhalten im Standardmodus nicht ändern; neue Formate vor Übernahme vollständig validieren und bei Fehlern den bisherigen Zustand erhalten.
4. Formatierer getrennt von Controls testen und anschließend an die bestehende Aktualisierung nur geänderter Digits anbinden. Änderung von Format, Kultur oder `DigitCount` muss den aktuellen logischen Wert neu anwenden, ohne unnötige Updates im unveränderten Standardmodus zu erzeugen.
5. Tests für Ausrichtung, Auffüllung, führende Nullen mit Vorzeichen, Punktposition, Kultur, ungültige Formate, Überlauf, Änderungsreihenfolge und Neuerzeugung von Digits ergänzen. Designer- und Repaint-Regressionstests erhalten.
6. Formatgrammatik, Grenzen und Beispiele dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Formatierung ist explizit und reproduzierbar; ohne Konfiguration bleiben Speicherung, Punktbehandlung und Wertverteilung unverändert.

## 3. Punkt 12.5 – Datenquellenbindung

1. Bestehendes WinForms-Binding von `Value As String` und tatsächliche Format-/Parse-Ereignisse untersuchen, bevor neue öffentliche API eingeführt wird. Ein optionaler Konverter beziehungsweise eine getrennte typisierte Quelle für Zahlen und Strings darf den vorhandenen `Value`-Typ nicht inkompatibel ändern.
2. Unterstützte numerische Typen, `Nothing`, `DBNull`, Kultur, Rundung, negative Zahlen, Überlauf sowie nicht endliche Fließkommawerte definieren. Anzeigekultur und optionales `DisplayFormat` gemeinsam anwenden; verlustbehaftete Konvertierung und Fehler nicht als gültige Werte ausgeben.
3. Richtung und Aktualisierungszeitpunkt der Bindung, `BindingSource`-Benachrichtigungen, Quellenwechsel, Reentranz und Fehlerzustellung festlegen. Falls Rückschreiben unterstützt wird, Parse-Semantik und Fehler ausdrücklich spezifizieren; andernfalls Anzeige eindeutig als einseitig dokumentieren. Keine Fremdthreads direkt auf WinForms-Controls zugreifen lassen.
4. STA-Tests mit `BindingSource` und geeigneter benachrichtigender Testquelle für Aktualisierung, Quellwechsel, unterschiedliche Kulturen, Nullwerte und Fehler ergänzen. Zusammenspiel mit `DisplayFormat`, `DigitCount`, unverändertem `Value`, Dispose und direkter String-Zuweisung prüfen.
5. Unterstützte Bindungsformen, Fehler und Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Gebundene Werte werden nach dokumentierten Regeln angezeigt, während direkte String-Nutzung und bestehende Binding-Verträge erhalten bleiben.

## 4. Punkt 12.2 – Blinking- und Alarmmodus

1. Opt-in-Optionen für gesamte Anzeige und einzelne Stellen, Intervall und Phase definieren. Die Zuordnung von Stellenindizes ausdrücklich festlegen: Intern ist Index 0 rechts. Ungültige Intervalle und Änderungen von `DigitCount` dürfen keine verwaisten Stellenreferenzen erzeugen.
2. Blinkphase als Darstellungsschicht implementieren: Der logische Wert, Segmentmuster und Dezimal-/Doppelpunktzustand bleiben erhalten. Festlegen, ob die Aus-Phase aktive Segmente inaktiv oder vollständig unsichtbar zeichnet und welche Punkte betroffen sind. Alarmmodus und seine Aktivierung klar von der Blinkmechanik unterscheiden; keine unaufgeforderten akustischen Alarme einführen.
3. Einen WinForms-Timer und deterministisch testbare Phasenlogik vorsehen. UI-Thread, Designer, Handle-Neuerstellung, unsichtbares Control, wiederholte Aktivierung, Wertwechsel und Dispose behandeln. Deaktivieren stellt unverzüglich die korrekte Zielanzeige wieder her.
4. Tests für einzelne und alle Stellen, Punktzustände, Indizierung, Größenänderung, neue Werte während der Aus-Phase, Intervallwechsel, Handle-Lebenszyklus und Dispose ergänzen. Zeitabläufe über kontrollierte Ticks statt fragile Schlafzeiten testen.
5. Blink-/Alarmsemantik, Ressourcen und Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Blinken verändert keine gespeicherten Werte und hinterlässt nach Deaktivierung oder Dispose keine laufenden Timer.

## 5. Punkt 12.3 – Übergangsanimationen

1. Eine standardmäßig deaktivierte Interpolation der Segmenthelligkeit zwischen aktuellem und neuem Zielmuster entwerfen. Dauer, Bildrate, Farbinterpolation und Verhalten von Dezimal- und Doppelpunkten definieren. Zielzustand und `DigitValue`/`CustomBitPattern` bleiben unabhängig von Zwischenbildern korrekt abrufbar.
2. Zusammenspiel mit Blinkphase festlegen: Blinken darf Zielmuster nicht zerstören; bei erneutem Wertwechsel muss ein dokumentierter Übergang vom aktuellen sichtbaren beziehungsweise interpolierten Zustand erfolgen. Änderungen an Farben, Qualitätsmodus, Format, `DigitCount` und direktem `CustomBitPattern` während einer Animation berücksichtigen.
3. Monotone Zeitbasis und begrenzte UI-Timer-Nutzung prüfen; Endzustand auch bei verspäteten Ticks exakt erreichen. Handle-Neuerstellung, unsichtbare Anzeige, reduzierte Animationen, Deaktivierung und Dispose behandeln; Graphics-Objekte und temporäre Ressourcen nicht über ihre Lebensdauer hinaus halten.
4. Mit kontrollierter Uhr Zwischen- und Endzustände, schnelle Wertwechsel, Blinküberlagerung, Farben, Punkte, neuerzeugte Digits und Dispose testen. Rendering-Tests beider Qualitätsmodi ergänzen; bestehende Geometrie und Repaint-Verträge ohne aktivierte Animation erhalten.
5. Dauer, Zustandsübergänge und Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Übergänge erreichen deterministisch den Zielzustand und beeinträchtigen weder gespeicherte Werte noch den deaktivierten Standardmodus.

## Abschluss und Validierung

1. Nach jeder Phase gezielte MSTest-Tests unter `SchlumpfSoftControlsNET.Tests/SevenSegment/` sowie vorhandene Repaint-, Farb-, Geometrie- und Qualitätstests ausführen. Integration von Mapping, Formatierung, Binding, Blinken und Übergängen prüfen.
2. Für `net8.0-windows`, `net9.0-windows`, `net10.0-windows` und `net11.0-windows` passende Builds und Tests ausführen, sofern SDKs und Umgebung verfügbar sind. Neue Compiler- und Analyzerwarnungen an der Ursache beheben; nicht überprüfbare Ziele und verbleibende Warnungen melden. Durch einen Build automatisch geänderte Versionsnummern nicht zurücksetzen.
3. STA-Verhalten, Designer, DPI und verfügbare manuelle Darstellungsprüfungen dokumentieren. Signaturen, XML-Kommentare, Beispiele, `SevenSegmentControl.md` und Erweiterungsstatus gegen den tatsächlichen Stand prüfen; zusätzliche Detailprüfungen außerhalb des vereinbarten Umfangs nur nach Rückfrage durchführen.