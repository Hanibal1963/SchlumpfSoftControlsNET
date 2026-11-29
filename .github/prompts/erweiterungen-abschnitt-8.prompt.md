# Erweiterungen aus Abschnitt 8 umsetzen

Setze die geplanten Erweiterungen aus Abschnitt 8 der Dokumentationsdateien im Projekt `SchlumpfSoftControlsNET` um. Bearbeite jeweils nur eine Dokumentationsdatei und frage nach deren Bearbeitung ausdrücklich nach dem weiteren Vorgehen. Diese Datei beschreibt den Arbeitsablauf; ihr Anlegen allein startet keine Umsetzung.

## Umfang und Reihenfolge

1. Ermittle rekursiv die Markdown-Dokumentationsdateien unter `SchlumpfSoftControlsNET`, die einen Abschnitt 8 zu Erweiterungen enthalten. Berücksichtige auch abweichende Bezeichnungen wie „Erweiterungsvorschläge“.
2. Ermittle für jede Datei die tatsächlich vorhandenen, offenen oder teilweise umgesetzten Erweiterungsvorschläge. Ein fehlender Status bedeutet nicht automatisch, dass ein Vorschlag umgesetzt ist: Vergleiche ihn mit dem aktuellen Code und dokumentiere das Ergebnis. Zielbilder und Abschnitte zur Durchführungsreihenfolge sind keine eigenständigen Umsetzungspunkte.
3. Bearbeite die Dateien in alphabetischer Reihenfolge ihrer relativen Pfade, sofern der Benutzer keine andere Reihenfolge vorgibt. Innerhalb einer Datei gilt ihre dokumentierte Durchführungsreihenfolge; nicht darin aufgeführte Vorschläge folgen in ihrer Dokumentreihenfolge. Führe die dokumentierten Umsetzungsschritte eines Punktes in ihrer angegebenen Reihenfolge aus. Bereits vollständig umgesetzte Vorschläge werden nicht erneut umgesetzt.
4. Falls keine umsetzbaren Vorschläge mehr vorhanden sind, melde dies mit einer kurzen Zusammenfassung und beende den Ablauf.

## Bearbeitung einer Datei

1. Lies den gesamten Abschnitt 8, die betroffenen Quelltexte und relevante Tests. Prüfe Abhängigkeiten, bestehendes Verhalten und den tatsächlichen Umsetzungsstand, bevor du Änderungen vornimmst. Benenne eine abweichende Überschrift des Erweiterungsabschnitts in `## 8. geplante Erweiterungen` um; Inhalt und Unterpunkte bleiben dabei erhalten.
2. Setze die offenen Schritte der Vorschläge in der festgelegten Reihenfolge um. Bewahre bestehendes Verhalten und beachte die Projektanweisungen, insbesondere zu Abhängigkeiten, Warnungen, Kommentaren und Versionsänderungen. Abschnitt 7 gehört nicht zum Auftrag; notwendige Dokumentationsänderungen an betroffenen APIs bleiben davon unberührt.
3. Ergänze oder aktualisiere passende Tests und prüfe die Änderungen mit den vorhandenen Test- und Buildwerkzeugen für die betroffenen Zielplattformen. Berichte über verbleibende oder nicht überprüfbare Warnungen und Tests.
4. Aktualisiere die zugehörige Dokumentation entsprechend dem nachgewiesenen Stand: Markiere einen vollständig umgesetzten Vorschlag als `**Status** &#x2705; Umgesetzt:`, entferne seine Umsetzungsschritte und seinen Eintrag aus der Durchführungsreihenfolge; der Nutzen bleibt erhalten. Bei unvollständiger Umsetzung kennzeichne den Punkt als teilweise umgesetzt und halte die noch offenen Schritte und Hindernisse fest. Halte auch API-Dokumentation und XML-Kommentare konsistent.
5. Fasse nach der Bearbeitung aller Punkte dieser Datei die umgesetzten und gegebenenfalls noch offenen Punkte sowie die Prüfungsergebnisse zusammen und stelle die Rückfrage zur nächsten Datei. Beachte darüber hinaus die geltenden Projektanweisungen zu schrittweisem Vorgehen und Freigaben.

## Rückfrage und Fortsetzung

Halte nach der Bearbeitung jeder Datei an, bevor du die nächste Datei änderst, und frage ausdrücklich: „Soll ich mit der nächsten Dokumentationsdatei fortfahren, eine andere Datei bearbeiten oder stoppen?“ Warte auf die Antwort, auch wenn ein automatischer Arbeitsmodus aktiv ist. Fahre nur nach ausdrücklicher Zustimmung fort; berücksichtige eine andere Dateiauswahl oder beende den Ablauf auf Wunsch.

Wenn ein Punkt wegen fehlender Voraussetzungen, unklarer Anforderungen, notwendiger neuer Abhängigkeiten oder fehlgeschlagener Prüfungen nicht sicher abgeschlossen werden kann, melde den konkreten Hindernisgrund und frage nach dem weiteren Vorgehen, statt ihn als umgesetzt zu markieren oder stillschweigend zu überspringen. Fahre erst nach Klärung beziehungsweise ausdrücklicher Entscheidung des Benutzers fort.