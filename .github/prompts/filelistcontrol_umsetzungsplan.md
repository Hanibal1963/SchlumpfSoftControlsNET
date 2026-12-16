# Umsetzungsplan: FileListControl

## Ziel und Ausgangslage

Die Punkte 7.1 bis 7.5 aus `SchlumpfSoftControlsNET/geplante Erweiterungen.md` erweitern `FileListControl.FileList` um konfigurierbare Spalten, Dateivorschau, Filter und Suche, Dateioperationen sowie dateisystembasierte Aktualisierung. Dieser Plan beschreibt die spätere Umsetzung; er implementiert noch keine der Funktionen.

Das WinForms-Control in `SchlumpfSoftControlsNET/FileListControl/FileList.vb` verwaltet Einträge in `_entries`, unterstützt den normalen und den virtuellen ListView-Modus und lädt Dateien und Ordner asynchron. Ordnergrößen werden anschließend separat berechnet. `ListViewColumnComparer.vb` sortiert anhand fester Spaltenindizes; die sechs Anzeigetexte liegen derzeit in fester Reihenfolge vor. Die Spaltenreihenfolge wird über `ColumnOrderState` im Format `v1` und in `My.Settings` gespeichert; unversionierte Zustände werden ebenfalls gelesen. `RefreshEntries()` lädt den aktuellen Ordner erneut. Eine öffentliche Ereignisschnittstelle für Auswahl, Vorschau, Operationen oder Überwachung ist bisher nicht dokumentiert.

**Empfohlene Reihenfolge: 7.1 → 7.3 → 7.5 → 7.2 → 7.4.** Die Spaltenkonfiguration löst zuerst feste Spaltenindizes auf. Die Filterung schafft anschließend eine eindeutige sichtbare Datenmenge. Der Watcher baut auf deren Aktualisierung auf; die Vorschau nutzt eine stabile Auswahl. Dateioperationen kommen zuletzt, damit Auswahl, Fehlerbehandlung und Synchronisierung mit externen Änderungen bereits geklärt sind. Vorschau und Operationen dürfen für ihre Korrektheit nicht voraussetzen, dass der optionale Watcher aktiviert ist.

API-Namen sind Vorschläge. Vor dem jeweiligen Schritt konkrete Signaturen und offene Verhaltensentscheidungen anhand des Bestands festlegen. Jede Erweiterung einzeln mit Tests und Dokumentation abschließen. Bei größeren Änderungen schrittweise vorgehen; im Guided-Modus vor jedem größeren Schritt Freigabe einholen. Keine neuen NuGet-Abhängigkeiten ohne Rücksprache.

## Vorbereitung: Kompatibilität und gemeinsame Grundlagen

1. `FileList.vb`, `FileList.Designer.vb`, `ListViewColumnComparer.vb`, `FileListControl.md`, die drei vorhandenen Testdateien unter `SchlumpfSoftControlsNET.Tests/FileList/` und die Demo `SchlumpfSoftControlsNET.Demo/FormFileList.vb` als Ausgangspunkt prüfen. Bestehende Standards, Ereignisreihenfolge, Sortierung, Auswahl, Handle-Lebenszyklus und Einstellungspersistenz festhalten.
2. Bestehende öffentliche Eigenschaften und `RefreshEntries()` kompatibel halten. Neue Funktionen sind standardmäßig deaktiviert beziehungsweise verhalten sich ohne Konfiguration wie bisher. Die vorhandenen sechs Spalten, ihre Schlüssel und bisherigen Sortierregeln bleiben erhalten.
3. Ordnerwechsel, erneutes Laden, Abbruch, ausstehende Größenberechnungen und Freigabe als gemeinsame Lebenszyklusfälle festlegen. Veraltete asynchrone Ergebnisse dürfen einen neueren Ordner oder bereits aktualisierte Einträge nicht überschreiben; UI-Zugriffe erfolgen auf dem WinForms-Thread.
4. Auswahl anhand stabiler Dateisystemidentität statt ausschließlich anhand von ListView-Indizes erhalten. Pfadnormalisierung und Windows-Groß-/Kleinschreibung festlegen; Umbenennung, Verschwinden und Filterwechsel ausdrücklich berücksichtigen.
5. Vorhandene Tests als Regression erhalten und fehlende Basisfälle für beide ListView-Modi ergänzen. Tests verwenden isolierte temporäre Verzeichnisse und stellen geänderte Benutzereinstellungen zuverlässig wieder her. Keine produktiven Dateien oder Benutzerdaten verändern.

**Abnahme:** Bestehendes Verhalten und die Grenzen des Daten-, Auswahl- und Lebenszyklusmodells sind nachvollziehbar durch Tests abgesichert.

## 1. Punkt 7.1 – Spaltenkonfiguration erweitern

1. Ein Descriptor-Modell für stabile, eindeutige Spaltenschlüssel, Titel, Sichtbarkeit, Reihenfolge und benötigte Werte beziehungsweise Vergleichsfunktionen entwerfen. Standarddeskriptoren bilden die sechs bisherigen Spalten ab. Änderungen an Deskriptoren und die Zuständigkeit für ihre Lebensdauer eindeutig regeln.
2. Benutzerdefinierte Spalten additiv ermöglichen: Wertbereitstellung, Darstellung und Sortierung definieren; bei fehlenden Werten, doppelten Schlüsseln, ungültigen Deskriptoren und Fehlern in Benutzer-Callbacks deterministisch reagieren. Für selbst definierte Spalten keine automatische Wiederherstellung ausführbarer Callbacks versprechen; die Anwendung registriert sie erneut.
3. Darstellung, Größenaktualisierung und `ListViewColumnComparer.vb` von festen numerischen Spaltenpositionen lösen. Die Zuordnung von sichtbaren Spalten zu Daten und Sortierschlüsseln muss auch nach Ausblenden, Einblenden und Umordnen korrekt sein. Die für den ListView notwendige erste Spalte und das Verhalten bei ausgeblendeter Sortierspalte ausdrücklich festlegen.
4. Persistenz für Sichtbarkeit und Reihenfolge mit versioniertem Format entwerfen. `ColumnOrderState` und vorhandene unversionierte sowie `v1`-Zustände weiterhin gemäß ihrem bisherigen Vertrag behandeln; eine Erweiterung oder separate Konfiguration nur mit eindeutig dokumentierter Migration einführen. Unbekannte, entfernte, doppelte und nachträglich registrierte Schlüssel behandeln, ohne gültige Einstellungen unbeabsichtigt zu überschreiben.
5. Designer-Serialisierung, Standardeinstellungen, Handle-Neuerstellung und Speichern beim Freigeben prüfen. Benutzereinstellungen isolieren; ein ungültiger Zustand darf keine teilweise angewendete Konfiguration hinterlassen.
6. Tests für bestehende und neue Persistenzformate, Migration, Sichtbarkeit, Reihenfolge, benutzerdefinierte Werte und Sortierung, fehlerhafte Konfigurationen, beide ListView-Modi und Wechsel der Konfiguration ergänzen.

**Abnahme:** Spalten lassen sich ein- und ausblenden, ordnen und erweitern; alte gespeicherte Reihenfolgen und die bisherige Standardsortierung bleiben funktionsfähig.

## 2. Punkt 7.3 – Filter und Suche

1. Ein Filtermodell für Name, Typ, Größe und Datum festlegen: Vergleichsregeln, Kombination mehrerer Kriterien, inklusive Grenzen, Kultur und Groß-/Kleinschreibung. Leere Filter zeigen alle Einträge; ungültige Bereiche werden vor einer Zustandsänderung nachvollziehbar abgewiesen.
2. Vollständigen Datenbestand und sichtbare, sortierte Teilmenge getrennt führen. Auswahl, virtuelle Indizes, `RetrieveVirtualItem`, `SearchForVirtualItem`, normale ListView-Elemente und Zählwerte konsequent auf dieselbe sichtbare Menge beziehen; Änderungen ohne erneute Dateisystemaufzählung anwenden.
3. Unbekannte oder noch ausstehende Ordnergrößen und nicht verfügbare Metadaten ausdrücklich behandeln. Nach Abschluss einer Größenberechnung Filter und Sortierung konsistent aktualisieren; Ergebnisse abgebrochener oder ersetzter Ladevorgänge ignorieren.
4. Live-Anwendung und optionales Entprellen für schnelle Eingaben festlegen. Eine öffentliche Filter-API vom UI trennen; eine serverseitige Provider-Schnittstelle nur nach gesonderter Architekturentscheidung ergänzen, nicht als Voraussetzung für die lokale Filterung.
5. Auswahl und Fokus bei Filterwechsel und Sortierung nach stabiler Identität erhalten, soweit Einträge noch sichtbar sind. Verhalten für ausgeblendete Auswahl, leere Trefferlisten und Moduswechsel dokumentieren.
6. Tests für einzelne und kombinierte Kriterien, Grenzen, unbekannte Größen, Filteränderung während des Ladens, Ordnerwechsel, Sortierung, Auswahl und beide ListView-Modi ergänzen.

**Abnahme:** Filter und Suche liefern in beiden Modi dieselben Treffer und korrekte Sortierung; leere Filter bewahren das bisherige Verhalten.

## 3. Punkt 7.5 – Watcher-basierte Aktualisierung

1. Eine standardmäßig deaktivierte Überwachung des aktuellen `StartFolder` ergänzen. Überwachungsumfang zunächst auf direkt angezeigte Einträge beschränken; Auswirkungen von Änderungen innerhalb angezeigter Unterordner auf deren berechnete Größe ausdrücklich definieren.
2. `FileSystemWatcher` an Start, Ordnerwechsel, ungültigen Pfad, Handle-Lebenszyklus und `Dispose` binden. Alte Watcher, Ereignisabonnements, Timer und ausstehende Arbeit zuverlässig freigeben; Ereignisse früherer Ordner anhand einer Generation verwerfen.
3. Ereignisse für Erstellen, Ändern, Löschen und Umbenennen bündeln und entprellen. Ereignisse auf den UI-Thread übergeben; keine Annahme über Reihenfolge oder vollständige Zustellung treffen. Das Fehlerereignis, insbesondere Pufferüberläufe und nicht mehr erreichbare Ordner, melden und eine erneute vollständige Synchronisierung vorsehen.
4. Zunächst einen korrekten, zusammengefassten Aktualisierungspfad mit Abbruch und Wiederherstellung von Filter, Sortierung und Auswahl sicherstellen. Anschließend Teilupdates für eindeutig zuordenbare Änderungen ergänzen; bei mehrdeutigen Ereignissen auf einen vollständigen Abgleich zurückfallen. Neuere Änderungen dürfen nicht durch einen älteren Ladevorgang verloren gehen.
5. Änderungen durch spätere Dateioperationen und Watcher-Ereignisse ohne doppelte Einträge zusammenführen. `RefreshEntries()` bleibt unabhängig vom Watcher nutzbar; Mehrfachereignisse und gleichzeitiger Ordnerwechsel müssen sicher sein.
6. Tests mit kontrollierbarer Ereignisquelle beziehungsweise Debounce-Steuerung und ergänzenden Windows-Integrationstests für Ereignisfolgen, Umbenennung, Überlauf, Zugriffsentzug, Deaktivierung, Ordnerwechsel und Freigabe ergänzen. Asynchrone Tests warten auf Bedingungen mit Zeitlimit statt auf feste Zeitspannen.

**Abnahme:** Bei aktivierter Überwachung entspricht die sichtbare Liste nach Ereignisbündelung dem Dateisystem; bei deaktivierter Überwachung bleibt das bisherige Verhalten erhalten.

## 4. Punkt 7.2 – Dateivorschau

1. Vorschau als optionale, ereignisbasierte Provider-Schnittstelle mit klaren Anfrage- und Ergebnisverträgen entwerfen. Auswahl, nicht unterstützter Typ, Ladezustand, Fehler und leere Auswahl definieren; ein Host kann eigene Provider registrieren. Die Vorschau darf keine Dateioperation auslösen.
2. Bild- und Textvorschau sowie PDF-Metadaten als getrennte, austauschbare Fähigkeiten planen. Umfang und Grenzen für PDF-Metadaten vor der Umsetzung klären; keine vollständige PDF-Darstellung oder neue Bibliothek voraussetzen. Nicht unterstützte Dateien zeigen einen nachvollziehbaren Fallback.
3. Bei Auswahlwechsel oder Ordnerwechsel laufende Anfragen abbrechen und veraltete Ergebnisse verwerfen. Große Dateien, ungültige Kodierung, beschädigte Bilder, gesperrte und entfernte Dateien mit begrenztem Ressourcenverbrauch behandeln; Text- und Bildgrößen begrenzen.
4. Vorschaupanel und Ergebnisübernahme auf dem UI-Thread verwalten. Eigentum an Bildern, Streams und Provider-Ergebnissen sowie Freigabe bei Austausch und `Dispose` explizit festlegen. Mehrfachauswahl und Verzeichnisse eindeutig behandeln.
5. Tests mit kontrollierbaren Providern für Auswahlwechsel, Abbruch, verspätete Ergebnisse, Fehler, Grenzwerte und Ressourcenfreigabe ergänzen; sowohl normalen als auch virtuellen Modus abdecken.

**Abnahme:** Die optionale Vorschau zeigt nur Ergebnisse der aktuellen Auswahl, bleibt bei nicht unterstützten oder fehlerhaften Dateien bedienbar und gibt Ressourcen zuverlässig frei.

## 5. Punkt 7.4 – Dateioperationen

1. Ein optionales Kommandomodell für Kopieren, Verschieben, Löschen und Umbenennen festlegen. Quelle und Ziel, einzelne beziehungsweise mehrere Einträge, Ergebnis je Eintrag, Abbruch und Fehlerkanal ausdrücklich definieren. Voreinstellung: keine destruktive Operation ohne ausdrücklichen Aufruf und Bestätigung durch den Host.
2. Bestätigungs-Callbacks vor Änderungen anbieten und Konfliktverhalten für vorhandene Ziele festlegen; keine Dateien stillschweigend überschreiben. Löschsemantik, insbesondere endgültiges Löschen gegenüber Papierkorb, vor Umsetzung entscheiden und dokumentieren. Ungültige Namen, fehlende Rechte, gesperrte oder zwischenzeitlich entfernte Dateien sowie Teilfehler berücksichtigen.
3. Pfade vor der Ausführung validieren; identische Quelle und Ziel, Kopieren oder Verschieben eines Ordners in sich selbst und konkurrierende Dateisystemänderungen behandeln. Validierung ersetzt keine Fehlerbehandlung bei der eigentlichen Operation. Keine unbeabsichtigte Änderung außerhalb der ausdrücklich übergebenen Ziele.
4. Operationen bei Bedarf asynchron ausführen; UI-Zugriffe, Fortschritt, Abbruchgrenzen und die Reihenfolge von Ergebnis- und Fehlerereignissen festlegen. Bereits abgeschlossene Teilschritte bei Abbruch oder Fehler transparent melden; keine implizite atomare Transaktion versprechen.
5. Nach erfolgreicher oder teilweise erfolgreicher Operation die Anzeige unabhängig vom Watcher aktualisieren. Bei aktiviertem Watcher Ereignisse und expliziten Abgleich idempotent zusammenführen; Filter, Sortierung und weiterhin gültige Auswahl berücksichtigen.
6. Tests ausschließlich in isolierten temporären Verzeichnissen für alle vier Operationen, Ablehnung der Bestätigung, Konflikte, Mehrfachauswahl, Teilfehler, Abbruch, Pfadvalidierung und Watcher an/aus ergänzen. Zielverzeichnis und Quellbestand nach jedem Test unabhängig prüfen.

**Abnahme:** Alle vier Operationen sind ausdrücklich gesteuert, melden Ergebnisse und Fehler nachvollziehbar und hinterlassen auch ohne Watcher eine konsistente Anzeige.

## Dokumentation und Validierung je Schritt

1. `SchlumpfSoftControlsNET/FileListControl/FileListControl.md` im selben Änderungsumfang um neue öffentliche Ereignisse, Eigenschaften, Methoden, Hilfstypen, Guards, Ausnahmen und Anwendungsbeispiele erweitern. XML-Kommentare und Dokumentation konsistent halten; Ressourcenmeldungen bei Bedarf ausgehend vom deutschen Text übersetzen.
2. Nach tatsächlicher Abnahme den jeweiligen Status in `SchlumpfSoftControlsNET/geplante Erweiterungen.md` aktualisieren und die zugehörigen Dokumentationsabschnitte gemäß Projektrichtlinien pflegen. Nicht umgesetzte Teilbereiche bleiben ausdrücklich offen.
3. Relevante MSTest-Regressionen und neue Tests unter Windows ausführen. Die betroffenen Zielplattformen `net8.0-windows`, `net9.0-windows`, `net10.0-windows` und `net11.0-windows` mit passenden Builds prüfen; nicht verfügbare SDKs, verbleibende oder nicht überprüfbare Warnungen melden. Durch Builds automatisch geänderte Versionsnummern nicht zurücksetzen.
4. Demo bei Bedarf um nachvollziehbare Beispiele erweitern und Designer-Verhalten, Standardkonfiguration sowie die Kombination aller bereits umgesetzten Erweiterungen prüfen. Keine pauschale Unterdrückung von Compiler- oder Analyzerwarnungen.

**Gesamtabnahme:** Alle fünf Punkte sind einzeln dokumentiert und getestet; bestehende APIs und gespeicherte Einstellungen bleiben kompatibel, optionale Funktionen ändern das Standardverhalten nicht und Fehler sowie Lebenszyklusgrenzen sind nachvollziehbar behandelt.
