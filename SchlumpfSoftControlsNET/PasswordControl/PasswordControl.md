# PasswordControl

Ein Control zum Eingeben, Maskieren und Validieren von Passwörtern.

Die Komponente `Password` kapselt die Eingabe eines Passworts in einem eigenen Steuerelement.

Beim Bestätigen mit der Eingabetaste wird für eine nicht leere Eingabe ein PBKDF2-Hash erzeugt, zusätzlich geschützt und über ein Ereignis bereitgestellt. Eine leere oder nur aus Leerraum bestehende Eingabe löst stattdessen das Validierungsereignis aus; ein Passwort-Code wird nicht erzeugt.

## 1. Konstruktoren

- `Password.New()`: Initialisiert das Steuerelement, setzt Mindest- und Standardgröße, aktiviert die Passwortmaskierung und lädt das Standardsymbol.

- `PasswordChangedEventArgs.New(Code As String)`: Erstellt die Ereignisdaten und speichert den übergebenen Passwort-Code.

---

## 2. Ereignisse

- `Password.PasswortChanged(sender As Object, e As PasswordChangedEventArgs)`: Tritt nach Bestätigung einer nicht leeren Eingabe ein, wenn ein neuer geschützter Passwort-Code erzeugt wurde.
- `Password.PasswordValidationFailed(sender As Object, e As EventArgs)`: Tritt nach Bestätigung einer leeren oder nur aus Leerraum bestehenden Eingabe ein. `e` ist `EventArgs.Empty` und enthält weder Passwort noch Passwort-Code. Andere Tasten und Eingaben bei deaktiviertem Control lösen keines der beiden Ereignisse aus.

---

## 3. Eigenschaften

- `Password.ShowCapsLockWarning As Boolean`: Aktiviert einen lokalisierten Hinweis bei eingeschalteter Feststelltaste, solange das aktive Passwortfeld den Fokus hat. Der Standardwert ist `False`.

- `PasswordChangedEventArgs.PasswordCode As String`: Enthält den geschützten Code des erzeugten Passwort-Hashs.

---

## 4. Funktionen

- `Password.VerifyPasswordCode(PasswordCode As String) As Boolean`: Entschlüsselt einen zuvor erzeugten Passwort-Code und vergleicht ihn mit dem aktuell eingegebenen Passwort. Leere Eingaben oder ein leerer entschlüsselter Hash verursachen `ArgumentException`, ungültiges Base64 `FormatException`, nicht entschlüsselbare Daten `CryptographicException` und ein auf der Zielplattform nicht verfügbarer Algorithmus `NotSupportedException`.

- `Password.TryUpgradePasswordCode(PasswordCode As String, ByRef upgradedPasswordCode As String) As Boolean`: Prüft den Code gegen das eingegebene Passwort. Bei Erfolg liefert die Methode `True` und einen neu geschützten Code mit frischem Salt im aktuellen Format; der Aufrufer muss ihn selbst speichern. Bei falschem Passwort liefert sie `False` und setzt `upgradedPasswordCode` auf `Nothing`. Leere Eingaben verursachen `ArgumentException`, ungültiges Base64 `FormatException`, DPAPI-Fehler `CryptographicException` und ein nicht verfügbarer Hashalgorithmus `NotSupportedException`.

- `Password.ClearPassword()`: Löscht den Inhalt des Passwortfelds und setzt den Fokus auf das Steuerelement.

- Intern: `SecurityService.CreatePasswordHash(password As String) As String`: Erzeugt einen Passwort-Hash im Format `PBKDF2$2$Algorithmus$Iterationen$Salt-Länge$Hash-Länge$Salt$Hash`, wobei Längen in Byte und Salt sowie Hash in Base64 angegeben werden. Ein leeres Passwort verursacht `ArgumentException`.

- Intern: `SecurityService.VerifyPassword(password As String, storedHash As String) As Boolean`: Validiert versionierte und bisherige unversionierte PBKDF2-Hashes. Leere Eingaben verursachen `ArgumentException`, ungültiges Base64 `FormatException` und ein nicht verfügbarer Algorithmus `NotSupportedException`.

- Intern: `SecurityService.ProtectSecret(plainText As String) As String`: Verschlüsselt Daten benutzergebunden mit DPAPI und liefert einen Base64-kodierten Ciphertext zurück.

- Intern: `SecurityService.UnprotectSecret(protectedBase64 As String) As String`: Entschlüsselt benutzergebundene DPAPI-Daten und liefert den ursprünglichen Klartext zurück.

---

## 5. Hilfstypen/Strukturen

- `Password`: Passwort-Steuerelement mit Maskierungsumschaltung.

- `PasswordChangedEventArgs`: Ereignisdaten für den erzeugten Passwort-Code.

- `SecurityService` (projektintern): Sicherheitslogik für Hashing, Prüfung, Schutz und Entschlüsselung.

---

## 6. Hinweise

- Sicherheitsmerkmale: Neue Hashes verwenden PBKDF2 mit SHA-256 ab .NET Framework 4.7.2 sowie auf .NET 8 bis 11; die Ziele .NET Framework 4.6.2 bis 4.7.1 verwenden SHA-1. Version 2 speichert Algorithmus, Iterationszahl und Längen ausdrücklich. Für bisherige unversionierte Hashes prüfen Zielplattformen ab .NET Framework 4.7.2 beziehungsweise .NET 8 sowohl SHA-256 als auch SHA-1; ältere Ziele prüfen nur SHA-1 und melden bei einem versionierten SHA-256-Hash `NotSupportedException`. Ein unversionierter SHA-256-Hash kann dort nicht als solcher erkannt oder geprüft werden. Frühere Bibliotheksversionen können das neue Format nicht prüfen; bei gemeinsam genutzten gespeicherten Codes müssen alle prüfenden Anwendungen vor der Migration aktualisiert werden. Hinzu kommen ein zufälliger Salt pro Passwort, konstanter Bytevergleich zur Verringerung von Timing-Angriffen sowie benutzergebundener DPAPI-Schutz.

- Temporäre, vom Control verwaltete Byte-Arrays für Hashing und DPAPI werden nach der Verwendung auch bei Fehlern mit `Array.Clear` überschrieben. Visual Basic unterstützt den `Span<Byte>`-Parameter von `CryptographicOperations.ZeroMemory` nicht; ein darüber hinausgehender Schutz vor Laufzeitoptimierungen oder Kopien ist nicht garantiert. Passwort-Strings sind unveränderlich und können nicht zuverlässig überschrieben werden. Lokale Referenzen werden nach ihrer Verwendung freigegeben; das Eingabefeld behält seinen Inhalt bis zur Änderung oder bis `ClearPassword()` aufgerufen wird. Weitere Kopien durch Laufzeit, Steuerelemente oder Kryptografie-APIs lassen sich damit nicht ausschließen.

- Ein ungültiges Base64-Format des geschützten Codes wird durch `FormatException` gemeldet. DPAPI-Fehler beim Schützen beziehungsweise Entschlüsseln werden durch `CryptographicException` mit einer vorgangsbezogenen, neutralen Meldung gemeldet; Eingaben, ursprüngliche Betriebssystemdetails und innere Ausnahmen werden nicht weitergegeben. Der ursprüngliche DPAPI-Fehlercode steht Aufrufern dadurch ebenfalls nicht mehr zur Verfügung. Beschädigte Daten, ein anderer Benutzerkontext und ein nicht verfügbares Profil werden nicht als zuverlässig unterscheidbare Ursachen behauptet. Die Meldungen liegen auf Deutsch und Englisch vor.

- **Verhaltensänderung:** Leere oder nur aus Leerraum bestehende Eingaben erzeugen keinen geschützten Leerwert und kein `PasswortChanged` mehr. Anwendungen, die bisher darauf reagiert haben, können stattdessen `PasswordValidationFailed` abonnieren. Das Eingabefeld bleibt unverändert; Fehler bei Hashbildung oder DPAPI werden weiterhin als Ausnahmen weitergegeben und nicht als Validierungsfehler gemeldet.

- Das Symbol zur Umschaltung der Passwortanzeige ist eine per Tab erreichbare Schaltfläche mit lokalisiertem barrierefreiem Aktionsnamen. Maus und Tastatur verwenden dieselbe Umschaltung; bei deaktiviertem Control ist sie nicht bedienbar.

---

## 7. geplante Optimierungen

### 7.1. Zielbild

Sicheres Passwort-Control mit klarer API und minimierter Angriffsfläche.

---

### 7.2. Kryptoparameter zentral versionieren

**Status:** &#x2705; Umgesetzt:

Das versionierte Format speichert die PBKDF2-Parameter. Bisherige Hashes können im Rahmen der in Abschnitt 6 genannten Plattformgrenzen geprüft werden; `TryUpgradePasswordCode` liefert nach erfolgreicher Prüfung einen neuen Code zur Speicherung durch die Anwendung.

**Nutzen:** Zukunftssichere Passwortprüfung.

---

### 7.3. Sensitive Daten im Speicher minimieren

**Status:** &#x2705; Umgesetzt:

Lokale Passwortreferenzen werden nach der Prüfung und Hashbildung freigegeben; temporäre Byte-Arrays werden auch bei vorzeitigem Abbruch überschrieben. Die Grenzen für unveränderliche Strings und Laufzeitkopien stehen in Abschnitt 6.

**Nutzen:** Reduziert Risiko bei Memory-Dumps.

---

### 7.4. Fehlerbehandlung bei DPAPI härten

**Status:** &#x2705; Umgesetzt:

Ungültiges Base64 wird von DPAPI-Fehlern getrennt. Schutz- und Entschlüsselungsfehler erhalten unterschiedliche neutrale Meldungen ohne Eingabewerte oder ursprüngliche Systemdetails. Tests decken beschädigte Daten, simulierte Schutzfehler und einen mit abweichender Entropie geschützten Wert ab; ein echter Benutzerwechsel und ein nicht verfügbares Profil wurden nicht geprüft. Die neutrale Zusammenfassung der Ursachen wurde auf ausdrücklichen Wunsch vorerst als ausreichend angenommen.

**Nutzen:** Robustheit in Roaming/Service-Szenarien.

---

### 7.5. Eventfluss präzisieren

**Status:** &#x2705; Umgesetzt:

`PasswortChanged` wird nur für erfolgreich verarbeitete, nicht leere Eingaben ausgelöst. `PasswordValidationFailed` meldet abgelehnte Leereingaben ohne Passwortdaten; die Demo zeigt einen Hinweis und deaktiviert gegebenenfalls zuvor freigegebene Aktionen.

**Nutzen:** Eindeutigeres Verhalten für Konsumenten.

---

### 7.6. UI-Interaktion verbessern

**Status:** &#x2705; Umgesetzt:

Die Symbolfläche ist als tastaturbedienbare Schaltfläche umgesetzt; ein optionaler Caps-Lock-Hinweis ist über `ShowCapsLockWarning` verfügbar. Maus- und Tastaturbedienung sowie der Hinweis wurden in einem sichtbaren Testfenster interaktiv geprüft.

**Nutzen:** Bessere Usability ohne Sicherheitsverlust.

---

### 7.7. Empfohlene Reihenfolge

Alle aufgeführten Optimierungen sind umgesetzt.

---

## 8. geplante Erweiterungen

### 8.1. Passwortregeln konfigurierbar

**Status:** &#x1F4A1; offen.

**Vorschlag:** Mindestlänge, Zeichenklassen, verbotene Muster.

**Umsetzung:** `PasswordPolicy`-Klasse und Validierungsereignis.

---

### 8.2. Stärkeanzeige

**Status:** &#x1F4A1; offen.

**Vorschlag:** Visuelle Bewertung (schwach/mittel/stark).

**Umsetzung:** Entropie- oder regelbasierte Berechnung mit Farbfeedback.

---

### 8.3. Bestätigungsmodus

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optional zweites Eingabefeld zur Bestätigung.

**Umsetzung:** Modus-Property und Event `PasswordsMismatch`.

---

### 8.4. Provider-Modell für Kryptographie

**Status:** &#x1F4A1; offen.

**Vorschlag:** Austauschbarer Hash-/Schutzprovider.

**Umsetzung:** Interface (z. B. `IPasswordCryptoProvider`) und Standardimplementierung.

---

### 8.5. Sichere Zwischenablage

**Status:** &#x1F4A1; offen.

**Vorschlag:** Optionales, zeitlich begrenztes Kopieren des Passwortcodes.

**Umsetzung:** Clipboard-Timer mit automatischem Zurücksetzen.

---

### 8.6. Empfohlene Reihenfolge

1. Passwortregeln konfigurierbar
2. Stärkeanzeige
3. Bestätigungsmodus
4. Provider-Modell für Kryptographie
5. Sichere Zwischenablage
