# Umsetzungsplan: WizardControl

## Ziel und Ausgangslage

Dieser Plan beschreibt die spätere Umsetzung der Punkte 15.1 bis 15.5 aus `SchlumpfSoftControlsNET/geplante Erweiterungen.md`. Er implementiert noch keine Erweiterung. Ziel sind bedingte Seitenflüsse, asynchrone Schrittverarbeitung, Seitenvalidierung, persistenter Zustand und erweiterte Lokalisierung.

`Wizard` verwaltet seine `WizardPage`-Instanzen in `PagesCollection`. `Next()` und `Back()` navigieren derzeit anhand benachbarter Indizes und lösen `BeforeSwitchPages` sowie nach erfolgreichem Wechsel `AfterSwitchPages` aus. Das Vorereignis kann den Wechsel abbrechen oder `NewIndex` ändern. Verschachtelte Navigation wird ignoriert; Änderungen der aktiven Seite oder der Sammlung während des Vorereignisses verhindern den vorgesehenen Wechsel. Direkte Zuweisungen an `SelectedPage` und `SelectedIndex` verwenden diesen Ereignisweg nicht.

`WizardValidationSummary` verwaltet bereits optionale Feldfehler und `ErrorProvider`-Markierungen für eine Seite, blockiert aber selbst keine Navigation. Die Seitensammlung ist veränderbar und besitzt intern eine Version; Einfügen aktiviert die neue Seite, Ersetzen aktualisiert die Auswahl nicht automatisch. Beim Entsorgen des Wizards werden seine Seiten und die Hilfeschaltfläche freigegeben, zugewiesene Bilder und Schriftarten jedoch nicht ausdrücklich entsorgt. Schaltflächentexte sind öffentlich veränderbar und werden bei der Seitenaktivierung teilweise abhängig vom Seitenstil neu gesetzt.

**Empfohlene Reihenfolge: 15.3 → 15.1 → 15.2 → 15.4 → 15.5.** Zuerst wird ein einheitlicher, optionaler Validierungsvertrag geschaffen. Bedingte Seitenflüsse definieren anschließend Zielwahl und Rückweg. Darauf baut die asynchrone Verarbeitung mit wohldefinierten Abbruch- und Reentranzregeln auf. Persistenz benötigt danach stabile Seitenidentität und Navigationshistorie. Die Lokalisierung folgt zuletzt, damit auch neue Validierungs-, Fortschritts- und Wiederaufnahmetexte einbezogen werden. Jede Funktion bleibt ohne Aktivierung späterer Erweiterungen verwendbar.

Alle Typ- und API-Namen sind Vorschläge, keine vorhandenen Schnittstellen. Öffentliche Verträge und offene Verhaltensentscheidungen vor der jeweiligen Implementierung festlegen. Jede Phase mit Tests und Dokumentation abschließen. Bei größeren Änderungen schrittweise vorgehen und im Guided-Modus vor jedem größeren Schritt Freigabe einholen; keine neuen NuGet-Abhängigkeiten ohne Rücksprache.

## Vorbereitung: Bestand und gemeinsame Grundlagen

1. `Wizard.vb`, `Wizard.Designer.vb`, `WizardPage.vb`, `PagesCollection.vb`, `BeforeSwitchPagesEventArgs.vb`, `AfterSwitchPagesEventArgs.vb`, `WizardValidationSummary.vb` und zugehörige Dokumentation, Seitentypen, Tests unter `SchlumpfSoftControlsNET.Tests/Wizard/` sowie `SchlumpfSoftControlsNET.Demo/FormWizard.vb` prüfen. Designer, Fokus, DialogResult, Seitenbesitz und vorhandene lokalisierbare Texte erfassen.
2. Regressionstests für lineare Navigation, `NewIndex`, Abbruch, direkte Auswahl, ungültige Indizes, veränderte Seitensammlung, Reentranz, Schaltflächen, Finish/Cancel, Fokus und Dispose erhalten beziehungsweise gezielt ergänzen. Verhalten ohne neue Optionen unverändert lassen; direkte Auswahl nicht stillschweigend validieren oder über Navigationsereignisse leiten.
3. Ein gemeinsames Navigationsmodell für Quell- und Zielseite, Richtung, Ereignisreihenfolge und tatsächlichen Abschluss entwerfen. Seitenreferenzen und Sammlungsstand vor jedem verzögerten Fortsetzen erneut prüfen; Index allein ist nach Einfügen, Entfernen oder Ersetzen nicht stabil. Bestehende Änderbarkeit von `BeforeSwitchPagesEventArgs.NewIndex` ausdrücklich berücksichtigen.
4. WinForms-UI-Thread, Nachrichtenpumpe, Designer, Reentranz und Lebensdauer des Wizards als gemeinsame Grenzen festlegen. Bilder und Schriftarten bleiben im bisherigen Besitzvertrag; neue Ereignisabonnements, Cancellation-Quellen und Validierungsobjekte bei Seitenentfernung und Dispose kontrolliert freigeben.
5. API, Guard-Clauses, XML-Kommentare, `WizardControl.md` und gegebenenfalls `WizardValidationSummary.md` je Phase synchron pflegen. Neue öffentliche Funktionen und Typen mit Beispielen dokumentieren; Erweiterungsstatus erst nach Abnahme aktualisieren. Markdown ohne harte Tabs und mit Leerzeilen um Überschriften und Listen verfassen.

**Abnahme:** Bestehende Navigation und Lebensdauer sind abgesichert; Erweiterungen haben einen klaren Integrationspunkt ohne Änderung des Standardverhaltens.

## 1. Punkt 15.3 – Validierungsframework pro Seite

1. Ein optionales `IWizardPageValidation` und ein unveränderliches Ergebnis mit Erfolg, Fehlern und gegebenenfalls Warnungen entwerfen. Zuordnung zu Seite und Feld, allgemeine Meldungen, Reihenfolge, leere Ergebnisse und Fehlerverhalten definieren. Ergebnisdaten dürfen nicht implizit Passwörter oder andere Eingabewerte enthalten.
2. Integration mit `WizardValidationSummary` festlegen: vorhandene Fehlermarkierungen gezielt aktualisieren, entfernte oder fremde Controls abweisen und maximal eine Summary pro Seite entsprechend deren Vertrag verwenden. Besitz, Bereinigung und Verhalten bei Seitenentfernung oder Dispose regeln; das bestehende Summary-Modell nicht ungefragt besitzen oder freigeben.
3. Den Prüfzeitpunkt und Richtungsumfang festlegen: beispielsweise optional bei `Next()`, gesondert für `Back()` und Finish. Reihenfolge gegenüber `BeforeSwitchPages`, dessen `Cancel` und geändertem `NewIndex` dokumentieren. Ohne Validator gelten bisherige Ereignisse unverändert; direkte Auswahl und Abschlusswege nicht stillschweigend in eine neue Pflichtvalidierung umwandeln.
4. Ergebnisanwendung, Fokus auf fehlerhafte Felder und barrierefreie Fehlermeldung auf dem UI-Thread planen. Exceptions eines Validators, Änderungen von Seite oder Sammlung während der Prüfung und verschachtelte Navigation dürfen keinen unbeabsichtigten Seitenwechsel auslösen; keine Fehler stillschweigend als Erfolg behandeln.
5. Tests für gültige und ungültige Seiten, Feld- und Gesamtfehler, Warnungen, Summary-Lebensdauer, Abbruch, Fehler, Rückwärtsnavigation, Finish und unveränderte direkte Auswahl ergänzen. Standardverhalten ohne Validator und Ereignisreihenfolge nachweisen.
6. Schnittstelle, Fehlerbehandlung und Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Seiten können optional konsistent validiert werden, ohne bestehende Navigations- oder Summary-Verträge zu verändern.

## 2. Punkt 15.1 – Bedingte Seitenflüsse

1. Ein deklaratives, optionales Rule-Set für Zielseiten und Bedingungen entwerfen. Stabile, eindeutige Seitenkennungen gegenüber veränderlichen Indizes bevorzugen; Regeln, Priorität, fehlendes Ziel, Mehrdeutigkeit, Zyklen und ungültige Konfiguration vor Nutzung prüfen. Bedingungen greifen nur auf ausdrücklich bereitgestellten Kontext zu; keine dynamische Ausführung fremder Ausdrücke vorsehen.
2. Reihenfolge von Validierung, Regelauswertung und bestehendem `BeforeSwitchPages` festlegen. Ein durch den Handler gesetzter `NewIndex` muss nach dem vereinbarten Vertrag berücksichtigt und erneut gegen den aktuellen Sammlungsstand geprüft werden. Keine Regel darf bei deaktivierter Funktion den bisherigen linearen Ablauf verändern.
3. Für `Back()` einen tatsächlichen Besuchsverlauf statt bloß `SelectedIndex - 1` im verzweigten Modus vorsehen. Direkte Auswahl, neue Verzweigung nach Rückkehr, entfernte oder ersetzte Seiten, Zyklen, Verlaufslimit und Zustand nach abgebrochenem Wechsel ausdrücklich regeln. Gescheiterte oder abgebrochene Wechsel dürfen keinen Verlaufseintrag erzeugen.
4. `NextEnabled`, `BackEnabled`, Finish-/Cancel-Text und -Verhalten anhand der tatsächlich erreichbaren Ziele planen, ohne lineare Standardregeln zu verändern. Regeln und Zustandsänderungen müssen vor Benutzeraktion beziehungsweise nach relevanten Eingabeänderungen konsistent aktualisiert werden; keine Nebenwirkungen bei reiner Verfügbarkeitsabfrage voraussetzen.
5. Tests für linearen Modus, mehrere Verzweigungen, Regelpriorität, fehlende Ziele, Zyklen, Verlauf nach Back und erneuter Auswahl, direkte Selektion, `NewIndex`-Änderung, Sammlungsänderung und Abbruch ergänzen. Fokus, Schaltflächen und Ereignisfolge prüfen.
6. Regelmodell, Verlauf, Grenzen und Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Optionaler Seitenfluss wählt gültige Ziele und führt entlang tatsächlich besuchter Seiten zurück; Standardnavigation bleibt kompatibel.

## 3. Punkt 15.2 – Asynchrone Schrittverarbeitung

1. Eine explizite asynchrone Navigations-API beziehungsweise registrierbare `Task`-Handler entwerfen. Die bisherigen synchronen `Next()`, `Back()` und Ereignisse nicht blockierend auf Tasks warten lassen und deren bestehenden Vertrag erhalten. Bei mehreren asynchronen Handlern jeden zurückgegebenen Task nach festgelegter Reihenfolge beobachten; ein normales Multicast-Event mit nur dem zuletzt zurückgegebenen Task reicht nicht aus.
2. Die Reihenfolge synchroner Vorereignisse, optionaler asynchroner Validierung oder Verarbeitung, Zielermittlung, Seitenaktivierung und Nachereignis verbindlich definieren. `Cancel`, `CancellationToken`, Progress, Validator-Ausnahmen und Fehlerzustellung explizit unterscheiden. Kein `Async Sub` außerhalb notwendiger UI-Ereignisbrücken als beobachtbaren Abschlussvertrag verwenden.
3. Während eines laufenden Wechsels konkurrierende Navigation, Doppelklick, direkte Auswahl, Cancel, Finish und Seitenänderungen behandeln. Nach jedem `Await` Quellseite, Seitenreferenz, Sammlungsversion, Cancellation und Dispose erneut prüfen; verspätete Ergebnisse dürfen keinen veralteten Wechsel auslösen. Schaltflächenzustände einschließlich zuvor vom Host gesetzter Werte zuverlässig wiederherstellen.
4. UI-Arbeit und Ereignisse auf dem dokumentierten UI-Thread ausführen; Hintergrundoperationen dürfen Controls nicht direkt verwenden. Abbruch bei Dispose oder Host-Schließen, Lebensdauer von Cancellation-Quellen, Progress-Rückmeldungen nach Abschluss und Beobachtung aller Task-Ausnahmen festlegen. Keine Garantie behaupten, dass fremde Handler ihre Arbeit nach Abbruch sofort beenden.
5. Deterministische STA-Tests mit kontrollierten Tasks für Erfolg, mehrere Handler, Fehler, Abbruch vor und nach `Await`, Reentranz, direkte Auswahl, entfernte oder ersetzte Seite, Dispose und verspäteten Progress ergänzen. Tests für Weiter, Zurück und gegebenenfalls Finish sowie unveränderte synchrone Navigation ausführen.
6. Async-Vertrag, Threading, Cancel und Progress mit Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Asynchrone Verarbeitung ist beobachtbar und abbruchfähig; verspätete Ergebnisse oder Fehler führen nicht zu einem unerwarteten Seitenwechsel.

## 4. Punkt 15.4 – Persistenter Wizard-State

1. Ein explizites, versioniertes Zustandsmodell mit stabiler Seitenkennung, gegebenenfalls Besuchsverlauf und vom Host freigegebenen Eingabedaten entwerfen. Ein gespeicherter Seitenindex allein reicht nach Änderung der Seitenfolge nicht aus; Umgang mit fehlenden, doppelten oder unbekannten Kennungen und alten Schema-Versionen definieren.
2. Seiten beziehungsweise Host für Export und Import wohldefinierter Daten verantwortlich machen. Keine WinForms-Controls, Delegates, Bilder oder beliebigen Objekttypen automatisch serialisieren. Nur ausdrücklich freigegebene Felder aufnehmen; Passwörter und andere Geheimnisse standardmäßig ausschließen. Speicherort, Verschlüsselung, Zugriffsschutz und Lebensdauer sind ausdrücklich zu vereinbaren, nicht durch bloße Serialisierung garantiert.
3. Persistenz standardmäßig deaktivieren und Speicher-/Ladeschnittstellen sowie Eigentum und Fehlerbehandlung definieren. Unvertrauenswürdige Zustandsdateien mit Größen- und Strukturlimits prüfen; keine beliebige Typinstanziierung oder Codeausführung beim Deserialisieren. Veraltete oder ungültige Daten dürfen den aktuellen Assistenten nicht teilweise überschreiben.
4. Wiederaufnahme zunächst vollständig validieren und dann in dokumentierter Reihenfolge Eingabedaten, Verlauf und aktive Seite übernehmen. Direkte Auswahl und vorhandene Navigationsereignisse haben unterschiedliche Verträge; entscheiden, ob Wiederaufnahme eine eigene explizite Benachrichtigung benötigt, statt Ereignisse vorzutäuschen. Während laufender Async-Navigation speichern oder wiederherstellen nur nach definiertem Abschluss-/Abbruchverfahren erlauben.
5. Tests für erfolgreichen Roundtrip, geänderte Seitenreihenfolge, unbekannte Kennungen, Versionen, manipulierte oder übergroße Daten, Importfehler, fehlende Felder, Verlauf und geheime Felder ergänzen. Nach Fehlern unveränderten Zustand sowie Zusammenspiel mit Regeln und Validierung prüfen.
6. Datenvertrag, Sicherheitsgrenzen, Migration und Beispiel für Speicherung und Wiederaufnahme dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Ein ausdrücklich freigegebener Zustand kann robust wiederhergestellt werden, ohne fremde Objekte auszuführen oder sensible Daten unbeabsichtigt zu speichern.

## 5. Punkt 15.5 – Lokalisierungsunterstützung ausbauen

1. Aktuelle hartcodierte Schaltflächen- und Seitentexte sowie Ressourcen und öffentliche Texteigenschaften inventarisieren. Deutsche Texte bilden die maßgebliche Quelle; englische Übersetzungen daraus ableiten. Bestehende Standardtexte und `DialogResult`-Wechsel für Finish, Abbruch und letzte benutzerdefinierte Seite im Standardmodus erhalten.
2. Eine ressourcenbasierte Kulturwahl mit definiertem Fallback und explizitem Laufzeitwechsel entwerfen. Vorrang zwischen Ressourcen und vom Host gesetzten `NextText`, `BackText`, `CancelText`, `HelpText` sowie Seitentiteln festlegen. Ein Kulturwechsel darf benutzerdefinierte Texte nicht ungefragt überschreiben; gegebenenfalls explizites Zurücksetzen auf Ressourcen anbieten.
3. Anwendungstexte von Bibliothekstexten trennen: Benutzerdefinierte Seiteninhalte nur über einen dokumentierten Host-Mechanismus lokalisieren, nicht deren gesamte Control-Hierarchie ungefragt überschreiben. Validierungs- und Fortschrittsmeldungen über Kennungen beziehungsweise einen klaren Verantwortungsvertrag einbeziehen. Kulturwechsel auf dem UI-Thread und ohne globale Änderung anderer Threads durchführen.
4. Bei Wechsel Textlängen, Layout, Fokus, aktuelle Seite, Schaltflächenzustand, `DialogResult` und vorhandene Fehler berücksichtigen. Designer und spätere Seitenaktivierungen dürfen lokalisierte oder explizit gesetzte Werte nicht unbemerkt zurücksetzen.
5. Tests für Deutsch, Englisch, fehlende Ressourcen und Fallback, Wechsel bei verschiedenen Seitenstilen, benutzerdefinierte Texte, dynamisch hinzugefügte Seiten und Validierungsmeldungen ergänzen. Unicode, Accelerator-Tasten und lange Übersetzungen auf Darstellbarkeit und Tastaturbedienung prüfen.
6. Kulturwahl, Fallback, Host-Verantwortung und Beispiel dokumentieren; Status nach Abnahme aktualisieren.

**Abnahme:** Bibliothekstexte können kontrolliert zur Laufzeit lokalisiert werden, ohne Hosttexte oder das bisherige Standardverhalten ungewollt zu verändern.

## Abschluss und Validierung

1. Nach jeder Phase gezielte MSTest-Tests unter `SchlumpfSoftControlsNET.Tests/Wizard/` sowie vorhandene Navigations-, Lebensdauer-, Rendering- und Summary-Tests ausführen. Integration von Validierung, Verzweigung, Async-Abbruch, Wiederaufnahme und Kulturwechsel prüfen.
2. Für `net8.0-windows`, `net9.0-windows`, `net10.0-windows` und `net11.0-windows` passende Builds und Tests ausführen, sofern SDKs und Umgebung verfügbar sind. Neue Compiler- und Analyzerwarnungen an der Ursache beheben; nicht überprüfbare Ziele und verbleibende Warnungen melden. Durch einen Build automatisch geänderte Versionsnummern nicht zurücksetzen.
3. STA-Verhalten, Designer, Fokus, Tastaturbedienung, Lokalisierung und verfügbare manuelle UI-Prüfungen dokumentieren. Signaturen, XML-Kommentare, Beispiele, `WizardControl.md`, betroffene Hilfstyp-Dokumentation und Erweiterungsstatus gegen den tatsächlichen Stand prüfen; zusätzliche Detailprüfungen außerhalb des vereinbarten Umfangs nur nach Rückfrage durchführen.