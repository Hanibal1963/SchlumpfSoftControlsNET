# WizardValidationSummary

`WizardValidationSummary` verwaltet optionale Fehlermeldungen für Felder einer `WizardPage` und markiert diese mit einem `ErrorProvider`. Es verändert die Navigation nicht; ein erforderlicher Abbruch wird weiterhin über `BeforeSwitchPages` gesteuert.

## 1. Konstruktoren

- `New(page As WizardPage)`: Erstellt ein Modell für die Seite. `Nothing` löst `ArgumentNullException`, eine freigegebene Seite `ObjectDisposedException` aus.

## 2. Ereignisse

- Keine eigenen öffentlichen Ereignisse.

## 3. Eigenschaften

- Keine eigenen öffentlichen Eigenschaften.

## 4. Funktionen

- `SetError(field As Control, message As String)`: Setzt oder ersetzt einen Feldfehler. `Nothing` löst `ArgumentNullException` aus; ein fremdes Feld oder eine leere Meldung löst `ArgumentException` aus. Freigegebene Felder oder Modelle lösen `ObjectDisposedException` aus.

- `ClearError(field As Control)`: Entfernt einen Fehler; unbekannte Felder bleiben unverändert. `Nothing` löst `ArgumentNullException` aus.

- `ClearErrors()`: Entfernt alle Fehler und Markierungen.

- `GetErrors() As IReadOnlyDictionary(Of Control, String)`: Liefert eine unveränderliche Momentaufnahme der Fehler.

- `Dispose()`: Entfernt Markierungen und Ereignisbindungen und gibt den Provider frei. Mehrfache Aufrufe sind zulässig; die übrigen Methoden lösen nach der Freigabe `ObjectDisposedException` aus.

## 5. Hilfstypen/Strukturen

- Keine eigenen öffentlichen Hilfstypen oder Strukturen.

## 6. Hinweise

- Auf dem UI-Thread verwenden; höchstens eine Instanz pro Seite verwenden. Beim Entfernen eines Felds werden dessen Fehler gelöscht; beim Freigeben der Seite wird auch das Modell freigegeben. Momentaufnahmen behalten ihre Feldreferenzen.

- Fehler werden nicht automatisch aus Validierungsergebnissen ermittelt und blockieren nicht automatisch den Seitenwechsel.

## 7. bereits umgesetzte Optimierungen

Keine dokumentiert.

## 8. geplante Erweiterungen

Keine geplanten Erweiterungen.