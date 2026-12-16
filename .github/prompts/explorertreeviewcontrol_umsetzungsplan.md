# Umsetzungsplan: ExplorerTreeViewControl

## Ziel und Ausgangslage

Die Punkte 5.1 bis 5.5 aus `SchlumpfSoftControlsNET/geplante Erweiterungen.md` sollen das WinForms-Steuerelement `ExplorerTreeViewControl.ExplorerTreeView` um ein optionales Kontextmenü, Mehrfachauswahl, Suche und Filter, Drag-and-drop sowie Favoriten erweitern. Dieses Dokument beschreibt ausschließlich die spätere Umsetzung; die Funktionen sind damit noch nicht implementiert.

Die Komponente in `SchlumpfSoftControlsNET/ExplorerTreeViewControl/ExplorerTreeView.vb` verwendet einen internen `TreeView` und `DirectoryNode`-Ableitungen. Unterordner werden verzögert geladen; asynchrone Abfragen, Auswahlprüfungen und Navigation verwerfen überholte Ergebnisse. `SelectedPath` und `SelectedPathChanged` beziehen sich auf die zuletzt erfolgreich geprüfte Einzelauswahl. `ExpandPath` und `ExpandPathAsync` navigieren über gegebenenfalls noch nicht geladene Ebenen. Geöffnete Verzeichnisse werden über `FileSystemWatcher` überwacht; Änderungen werden gebündelt und betroffene Knoten aktualisiert. Derselbe Pfad kann bereits in unterschiedlichen Baumzweigen vorkommen.

**Empfohlene Reihenfolge: 5.2 → 5.3 → 5.5 → 5.1 → 5.4.** Die Mehrfachauswahl legt zunächst die gemeinsame Identität und Interaktionsregeln fest. Der Filter baut auf dem Auswahlmodell und dem verzögerten Laden auf. Favoriten ergänzen eine weitere Darstellung derselben Pfade und müssen mit Auswahl und Filter zusammenspielen. Das Kontextmenü kann danach den vollständigen Auswahl- und Knotenkontext verwenden. Drag-and-drop folgt zuletzt, da es Quell- und Zielvalidierung, Auswahl, Favoriten, Dateisystemänderungen und optional das Kontextmenü berührt. Jede Erweiterung muss auch funktionieren, wenn andere Erweiterungen deaktiviert sind.

API-Namen sind Vorschläge; öffentliche Signaturen und offene Verhaltensentscheidungen sind vor dem jeweiligen Umsetzungsschritt anhand des aktuellen Bestands festzulegen. Neue Funktionen bleiben standardmäßig deaktiviert beziehungsweise ändern ohne Konfiguration das bisherige Verhalten nicht. Größere Arbeiten schrittweise durchführen und nach jedem Schritt explizit freigeben; im Guided-Modus vor jedem größeren Schritt eine Freigabe einholen. Keine neuen NuGet-Abhängigkeiten ohne Rücksprache.

## Vorbereitung: Bestand und gemeinsame Verträge

1. `ExplorerTreeView.vb`, `ExplorerTreeView.Designer.vb`, `DirectoryNode.vb`, `ComputerNode.vb`, `DriveNode.vb`, `FolderNode.vb`, `SpecialFolderNode.vb`, `NodeHelpers.vb` und `SelectedPathChangedEventArgs.vb` untersuchen. Initialisierung, Pfadauflösung, Zugriffsprüfung, Navigation, Watcher, Knotenaktualisierung und Entsorgung einschließlich Handle-Neuerstellung festhalten.
2. Die bestehende Dokumentation `SchlumpfSoftControlsNET/ExplorerTreeViewControl/ExplorerTreeViewControl.md`, `SchlumpfSoftControlsNET.Tests/ExplorerTreeView/ExplorerTreeViewTests.vb` und `SchlumpfSoftControlsNET.Demo/FormExplorerTreeView.vb` prüfen. Bestehende Tests zunächst als Regression nutzen und fehlende Ausgangsfälle ergänzen.
3. Einen gemeinsamen Pfadvergleich für Windows festlegen: absolute Pfade und Trennzeichen konsistent behandeln, ohne Wurzelpfade zu beschädigen; Groß-/Kleinschreibung und ungültige Pfade berücksichtigen. Symbolische Links, Junctions, UNC-Pfade und nicht verfügbare Laufwerke ausdrücklich behandeln, ohne unterschiedliche Dateisystemobjekte durch unbewiesene Aliasauflösung gleichzusetzen.
4. Logische Pfadidentität von sichtbarer Knotenidentität trennen. Regeln für mehrfach dargestellte Pfade, Platzhalter und pfadlose Wurzelknoten festlegen; das Entfernen oder Neuladen eines Knotens darf keine veralteten UI-Referenzen hinterlassen.
5. UI-Zugriffe auf den WinForms-Thread beschränken. Für Hintergrundarbeit Abbruch, Generationen und Schutz gegen verspätete Ergebnisse bei Filterwechsel, Auswahländerung, Watcher-Aktualisierung, Handle-Verlust und `Dispose` vorsehen. Keine rekursive Dateisystemsuche oder zusätzlichen Watcher stillschweigend aktivieren.
6. Tests mit Windows- und STA-Voraussetzungen, isolierten temporären Verzeichnissen und deterministischer Synchronisierung vorbereiten. Benutzerdaten und echte Explorer-Einstellungen nicht verändern; Zustand, Dateien und Ressourcen auch bei fehlgeschlagenen Tests freigeben.

**Abnahme:** Bestehende Auswahl-, Navigations- und Lebenszyklusverträge sind nachvollziehbar und durch Regressionstests abgesichert.

## 1. Punkt 5.2 – Multi-Selection-Modus

1. Einen optionalen Auswahlmodus mit unverändertem Einzelauswahl-Standard entwerfen. `SelectedPaths` als schreibgeschützten Snapshot und ein eigenes Änderungsereignis mit dokumentierter Reihenfolge und Ursache vorsehen; Änderungen an zurückgegebenen Sammlungen dürfen den internen Zustand nicht verändern.
2. Primärauswahl, Fokus und Auswahlmenge getrennt modellieren. Die bestehenden Verträge von `SelectedPath`, `SelectedPathChanged`, `ExpandPath` und `ExpandPathAsync` beibehalten; festlegen, wann eine asynchrone Zugriffsprüfung eine Auswahl bestätigt und wie überholte oder fehlgeschlagene Prüfungen behandelt werden.
3. Maus- und Tastaturbedienung für einfache Auswahl, Strg-Umschalten und Umschalt-Bereich über aktuell sichtbare auswählbare Knoten definieren. Fokus, Anker, leere Bereiche, Rechtsklick und Wechsel zurück zum Einzelmodus konsistent behandeln; pfadlose Knoten und Ladeplatzhalter nicht als Dateisystempfade aufnehmen.
4. Markierungen für mehrere Knoten unter Berücksichtigung von Fokus, inaktivem Control, Systemfarben und Barrierefreiheit darstellen. Bei eigener Zeichenlogik Symbole, Text, Einrückung, DPI, Tastaturfokus und bestehende Farben erhalten; keine allein durch Farbe unterscheidbare Auswahl voraussetzen.
5. Identität und Deduplizierung mehrfach sichtbarer Pfade festlegen. Bei Auf- und Zuklappen, Filterung, Refresh, Umbenennung, Entfernen, Laufwerkswechsel und Handle-Neuerstellung Auswahl und Fokus anhand des dokumentierten Vertrags wiederherstellen oder bereinigen; Ereignisse nur bei tatsächlichen Änderungen auslösen.
6. STA-Tests für Maus- und Tastaturregeln, Auswahlanker, Duplikate, inaktive Darstellung, Moduswechsel, asynchrone Zugriffsprüfungen, Navigation sowie Aktualisierung und Entsorgung ergänzen. Unverändertes Verhalten im Einzelmodus explizit prüfen.

**Abnahme:** Mehrfachauswahl ist optional, bedienbar und deterministisch; vorhandene Einzelauswahl und Navigation bleiben kompatibel.

## 2. Punkt 5.3 – Such- und Filterfunktion

1. Filtervertrag für Text, Präfix oder Muster, Vergleichsregeln und Hervorhebung festlegen. Leerer Filter stellt die bisherige Ansicht wieder her; ungültige Muster werden vor einer Zustandsänderung nachvollziehbar behandelt. Zwischen reinem Hervorheben und optionalem „nur Treffer“-Modus unterscheiden.
2. Den Umfang explizit auf bereits geladene Knoten begrenzen; ungeöffnete Unterbäume werden weder stillschweigend rekursiv durchsucht noch als garantiert trefferfrei ausgegeben. Falls später eine vollständige Suche gewünscht ist, diese als gesonderte, abbrechbare Erweiterung mit eigenem Ressourcenbudget planen.
3. Datenbestand und sichtbare Projektion so trennen, dass Filtern keine Pfade, Ladezustände oder Watcher versehentlich vernichtet. Sichtbare Vorfahren von Treffern erhalten; Platzhalter, Fehler- und Wurzelknoten sowie Treffer in Favoritenzweigen mit eindeutigen Regeln behandeln.
4. Filterwechsel, neu geladene Kinder und Watcher-Aktualisierungen konsistent einarbeiten. Auswahl, Primärknoten, Fokus und Aufklappzustand beim Verbergen und Zurücksetzen nach einem dokumentierten Vertrag behandeln; alte asynchrone Ergebnisse dürfen keinen neueren Filterzustand überschreiben.
5. Hervorhebung mit Mehrfachauswahl, Fokus, Systemfarben, DPI und Screenreadern abstimmen. Schnelle Eingaben bei Bedarf entprellen; auf dem UI-Thread keine unbeschränkte Dateisystemarbeit ausführen.
6. Tests für Präfix und Muster, leere und ungültige Filter, Treffer und Vorfahren, ungeladene Zweige, Wiederherstellung, Auswahl, Watcher-Änderungen, Duplikate sowie veraltete Ladeergebnisse ergänzen.

**Abnahme:** Geladene Knoten lassen sich nachvollziehbar hervorheben oder filtern, ohne Datenverlust, unbemerkte Vollsuche oder Bruch der Navigation.

## 3. Punkt 5.5 – Bookmarks/Favoriten

1. Eine optionale Favoritengruppe und eine öffentliche Sammlung mit klaren Operationen zum Hinzufügen, Entfernen und Ordnen entwerfen. Prüfen, wie sich die zusätzliche Gruppe in den vorhandenen Wurzelknoten einfügt, ohne Annahmen der bestehenden Navigation und Laufwerksaktualisierung zu verletzen.
2. Normalisierte absolute Verzeichnispfade als Identität verwenden; leere und ungültige Eingaben sowie Duplikate vor Änderungen behandeln. Anzeigenamen, Reihenfolge, eventuell nicht verfügbare Pfade und den Umgang mit umbenannten oder entfernten Verzeichnissen dokumentieren; gespeicherte Favoriten nicht wegen vorübergehender Nichtverfügbarkeit automatisch löschen.
3. Ein versioniertes Persistenzformat und eine sichere Zuständigkeit festlegen: Export und Import als Control-Vertrag, dauerhafte Speicherung über eine explizit konfigurierte Anwendungsschnittstelle oder einen vereinbarten Speicherort. Keine ungefragte gemeinsame Speicherung in Benutzereinstellungen; ungültige, unbekannte oder beschädigte Daten atomar und nachvollziehbar behandeln.
4. Favoritenknoten mit Lazy Loading, `ExpandPath` und `ExpandPathAsync`, Auswahl und Filter verbinden. Bei doppelten Darstellungen eine deterministische Navigationspriorität festlegen; bestehende Pfadnavigation darf nicht ungewollt einen anderen Zweig bevorzugen.
5. Watcher-Lebensdauer bei mehreren Knoten desselben Pfads prüfen: Zusammenklappen oder Entfernen eines Zweigs darf die noch benötigte Überwachung eines anderen Zweigs nicht beenden. Aktualisierungen, Laufwerkswechsel, Filterung und Entsorgung für alle Darstellungen konsistent halten.
6. Tests für Hinzufügen, Entfernen, Reihenfolge, Duplikate, Pfadvalidierung, Import und Export, beschädigte Daten, fehlende Laufwerke, mehrere Instanzen, Navigation, doppelte Darstellungen und Watcher-Lebensdauer ergänzen.

**Abnahme:** Favoriten sind optional, wiederherstellbar und ohne Datenverlust auch bei vorübergehend nicht verfügbaren Pfaden nutzbar.

## 4. Punkt 5.1 – Kontextmenü-Integration

1. Ein standardmäßig deaktiviertes, Shell-nahes Menü als WinForms-Erweiterungspunkt entwerfen, zum Beispiel über das Ereignis `BuildContextMenu` mit eigenen EventArgs. Kontext enthält angeklickten Knoten beziehungsweise Pfad, Primärpfad, einen unveränderlichen Snapshot der Auswahl und das befüllbare Menü; Verfügbarkeit und Gültigkeit vor Anzeige prüfen.
2. Rechtsklick auf ausgewählten und nicht ausgewählten Knoten, leeren Bereich, Wurzel, Platzhalter und Favorit sowie Tastaturaufruf über Kontextmenütaste und Umschalt+F10 festlegen. Auswahländerungen und Ereignisreihenfolge müssen zum Mehrfachauswahlvertrag passen.
3. Verantwortlichkeit für Erzeugen, Anzeigen und Entsorgen des Menüs und seiner Einträge dokumentieren. Leere oder abgebrochene Menüs nicht anzeigen; nach Schließen, Handle-Neuerstellung und `Dispose` keine Handler oder Ressourcen zurücklassen.
4. Keine vollständige Integration des nativen Windows-Shell-Kontextmenüs oder Shell-Erweiterungen versprechen: Der Vorschlag umfasst zunächst einen anwendungsseitig befüllbaren Erweiterungspunkt. Native Shell-Integration wäre eine gesondert zu entscheidende Erweiterung mit eigenen Sicherheits- und Lebenszyklusanforderungen.
5. STA-Tests für Maus- und Tastaturaufruf, Auswahlkontext, Mehrfachauswahl, Favoriten, deaktivierten Zustand, leeres beziehungsweise abgebrochenes Menü und Ressourcenlebensdauer ergänzen.

**Abnahme:** Anwendungen können für gültige Knoten ein optionales Menü erstellen, ohne dass das Control ungefragt Shell-Befehle ausführt.

## 5. Punkt 5.4 – Drag-and-drop-Unterstützung

1. Quell- und Zielrolle getrennt und standardmäßig deaktiviert definieren. Interne und externe Drag-Daten, insbesondere Windows-Dateiablage mit Datei- und Ordnerpfaden, auf unterstützte Formate und Größe prüfen; beim Ziehen mehrerer Knoten deduplizierte Auswahl-Snapshots verwenden.
2. Quellpfade, Zielverzeichnis und mögliche Effekte anhand eines überprüfbaren Vertrags bereitstellen. Zielknoten durch Trefferprüfung ermitteln; Wurzel, Platzhalter, nicht verfügbare oder nicht beschreibbare Ziele und einen Drop auf Quelle oder Nachfahren ablehnen. Bei Verzeichnisgrenzen, UNC-Pfaden und Reparse-Points keine unsicheren rein textuellen Annahmen über physische Identität treffen.
3. Ein validierbares und abbrechbares Ereignis für Ziel und erlaubte Effekte bereitstellen. Quelle, Ziel und Effekt vor Ausführung erneut prüfen; Strg- und Umschalttasten, Escape, externen Abbruch, nicht unterstützte Daten und veränderte Dateisystemzustände behandeln. Kopieren und Verschieben nicht anhand des Cursors allein zusichern.
4. Standardmäßig keine destruktiven Dateioperationen ausführen: Die Anwendung entscheidet nach Validierung ausdrücklich über Kopieren oder Verschieben und behandelt Konflikte, Berechtigungen, Teilfehler und Rückmeldung. Falls eine eingebaute Ausführung gewünscht wird, sie separat spezifizieren und freigeben; nicht mit einem bereits von einer externen Quelle ausgeführten Move doppelt ausführen.
5. Auswahl, Favoriten und gefilterte Ansicht nach erfolgreicher Anwendungsoperation mit den vorhandenen Watchern und Refresh-Mechanismen synchronisieren. Auch ohne verfügbares Watcher-Ereignis eine explizite Aktualisierungsmöglichkeit vorsehen; veraltete Ladeergebnisse verwerfen und die UI nicht durch lange Dateioperationen blockieren.
6. Tests für mehrere Quellen, Datei- und Ordnerdaten, unzulässige und verschwindende Ziele, Drop auf Nachfahren, Effektverhandlung, Abbruch, externe Quellen, Favoriten, Filter und Aktualisierung ergänzen. Ausschließlich isolierte Testverzeichnisse verwenden; manuelle Windows-Prüfung für den tatsächlichen OS-Drag-and-drop-Ablauf einplanen.

**Abnahme:** Ziehen und Ablegen ist optional, validiert und abbrechbar; ohne ausdrückliche Anwendungshandlung werden keine Dateien verändert.

## Dokumentation und Qualitätssicherung je Schritt

1. Neue öffentliche Typen, Ereignisse, Eigenschaften und Methoden sowie Änderungen an Guard-Clauses in `ExplorerTreeViewControl.md` mit Signaturen, Bedingungen, Ausnahmen, Lebenszyklus und mindestens einem Anwendungsbeispiel je neuer Funktion dokumentieren. XML-Kommentare und Dokumentation synchron halten; Ressourcen für neue sichtbare Texte entsprechend den Projektrichtlinien pflegen.
2. Den Status der tatsächlich umgesetzten Unterpunkte in `SchlumpfSoftControlsNET/geplante Erweiterungen.md` und gegebenenfalls die zugehörigen geplanten Erweiterungen in `ExplorerTreeViewControl.md` erst nach erfolgreicher Abnahme aktualisieren. Nicht implementierte Unterpunkte bleiben offen.
3. Die Demo in `SchlumpfSoftControlsNET.Demo/FormExplorerTreeView.vb` und bei Bedarf den Designer um nachvollziehbare, optionale Beispiele erweitern; keine produktiven Dateien ohne ausdrückliche Benutzeraktion verändern.
4. Neue und bestehende ExplorerTreeView-Tests ausführen; zusätzlich Wechselwirkungen zwischen Auswahl, Filter, Favoriten, Menü und Drag-and-drop sowie Regressionen der asynchronen Navigation und Watcher prüfen. UI-nahe Tests auf einem Windows-System mit STA und geeigneter Nachrichtenverarbeitung ausführen; nicht automatisierbare Bedienung einschließlich Tastatur, DPI und Barrierefreiheit dokumentieren.
5. Bibliothek und Tests für `net8.0-windows`, `net9.0-windows`, `net10.0-windows` und `net11.0-windows` mit verfügbarem SDK bauen und prüfen. Neue Compiler- und Analyzerwarnungen an ihrer Ursache beheben; nicht überprüfbare Ziele und verbleibende Warnungen melden. Automatische Versionsänderungen durch Builds nicht zurücksetzen.
6. Änderungen je Erweiterung klein und nachvollziehbar halten. Vor dem nächsten größeren Schritt das Ergebnis einschließlich Testergebnis und offener Entscheidungen zur Freigabe vorlegen.
