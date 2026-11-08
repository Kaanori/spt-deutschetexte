# DeutscheTexte (deutsche Texte für SPT)

*English: German translations for items, quests, objectives and the Storyline Backport dialogues in SPT 4.1.6. Only useful if you play with the German game language.*

Bringt **14.776 deutsche Texte** ins Spiel: 9.143 für Gegenstände und Aufgaben, seit 1.1.0 **3.114 Gesprächszeilen** des Storyline Backports (VisitAPI) und seit 1.2.0 **2.519 Texte, die in einem gemoddeten SPT 4.1.6 noch englisch waren** (Gegenstandsbeschreibungen, Aufgabennamen und -texte, Aufgabenziele). Welche Mods mitübersetzt werden, steht unter [Kompatible Mods](#kompatible-mods--diese-werden-mitübersetzt).

Alle Texte wurden gegen die englischen bzw. russischen Originale gegengelesen; mit 1.2.1 und 1.2.2 wurden rund **3.600 Einträge** verbessert (Sinnfehler, holprige Wort-für-Wort-Übersetzungen, Grammatik, einheitliche Begriffe nach der offiziellen deutschen Spielfassung).

## Wie diese Mod entstanden ist (KI-Hinweis)

Diese Mod wurde **von Claude programmiert**, einem KI-Assistenten von Anthropic.
**Kaan war der Tester**: Kaan kann nicht programmieren, hat mit der Mod auf SPT 4.1.6
gespielt, gemeldet, was nicht stimmte, und Claude hat es behoben. Kein menschlicher
Programmierer hat den Code geprüft. Er ist offen, jeder kann ihn ansehen – Fehler bitte als
[Issue](https://github.com/Kaanori/spt-deutschetexte/issues) melden.

## Voraussetzungen

- SPT 4.1.6 (Server).

## Installation

1. `DeutscheTexte-1.2.2.zip` von der Seite [Releases](https://github.com/Kaanori/spt-deutschetexte/releases) herunterladen.
2. **In den SPT-Spielordner** entpacken (der Ordner mit `EscapeFromTarkov.exe`).
   Das ZIP hat schon den richtigen Aufbau; die Mod landet in `SPT_Runtime/user/mods/DeutscheTexte/`.
   Unter Windows darauf achten, dass „Alle extrahieren“ keinen zusätzlichen Unterordner anlegt.
3. Den SPT-Server neu starten.

## Deinstallieren

Die Dateien der Mod aus `SPT_Runtime/user/mods/DeutscheTexte/` löschen und den SPT-Server neu starten.

## Komischer Satz gefunden? Bitte melden!

Bei fast 15.000 Texten liest sich bestimmt noch irgendwo etwas seltsam. Wenn dir im Spiel ein deutscher Text komisch vorkommt, falsch ist oder keinen Sinn ergibt, melde ihn bitte als [Issue](https://github.com/Kaanori/spt-deutschetexte/issues) oder als Kommentar auf der Forge-Seite – mit:

- dem Text, wie du ihn gesehen hast (ein Screenshot ist perfekt),
- wo er stand (Gegenstand, Aufgabe, Gespräch mit welchem Händler).

Jede Meldung hilft – danke!

## Warum eine Mod und nicht direkt in der Datenbank

Die Dateien unter `SPT_Data/database` sind mit Prüfsummen (`checks.dat`) geschützt; wer sie ändert, bekommt den Server nicht mehr gestartet.

Außerdem lädt SPT die Sprachtabelle erst **bei Bedarf**. Die Mod klinkt sich deshalb über einen Transformer ein: Er läuft erst, wenn SPT die deutsche Sprachdatei wirklich liest – vorher gäbe es nichts zu ergänzen.

## Herkunft der Texte

Die Texte sind **selbst erstellt**: aus den englischen Namen und Beschreibungen ins Deutsche übersetzt und in einer Datei zusammengeführt. Aus der deutschen Sprachdatei des Spiels wurde **nichts** übernommen und aus keiner anderen Übersetzungsmod kopiert. Übersetzt und gegengelesen wurde mit Hilfe eines KI-Assistenten (Claude).

## Story-Gespräche (seit 1.1.0)

Seit 1.1.0 enthält die Mod deutsche Übersetzungen aller **3.114 Gesprächszeilen** des Pakets *Storyline Backport* für **VisitAPI** (Händlergespräche, Erzählungen, Sprüche). Die englischen Originale gehören ihren Autoren – aller Dank für Geschichte, Figuren und Texte geht an sie; diese Mod ergänzt nur die deutsche Fassung.

- Sie erscheinen nur, wenn VisitAPI mit dem Storyline-Paket installiert ist; sonst bleiben die Einträge einfach ungenutzt.
- VisitAPI füllt nur fehlende Texte auf, diese Mod setzt sie – die deutsche Fassung gewinnt also unabhängig von der Ladereihenfolge. Die Storyline-Dateien selbst werden nicht verändert.
- Namen von Personen, Karten, Fraktionen und Waffen bleiben englisch, wie in der deutschen Spielfassung. Derber Ton bleibt derb.

## Fehlende Texte (seit 1.2.0)

Seit 1.2.0 füllt die Mod außerdem **2.519 Texte** auf, die in der deutschen Sprachtabelle eines gemoddeten SPT 4.1.6 noch englisch waren (gefunden durch Vergleich der englischen und deutschen Tabelle, die der Server schickt): Gegenstandsbeschreibungen (z. B. Definitive Weapon Variants, WTT-Gegenstände und Kleidung), Aufgabennamen, -beschreibungen und -meldungen sowie Aufgabenziele. Texte von Mods, die du nicht installiert hast, bleiben einfach ungenutzt. Die Originaltexte gehören ihren Autoren.

## Kompatible Mods – diese werden mitübersetzt

Außer dem Grundspiel enthält die Mod deutsche Texte für Inhalte dieser Mods (Stand: SPT 4.1.6, November 2026; Anzahl der Texte in Klammern). Ist eine Mod nicht installiert, bleiben ihre Texte einfach ungenutzt – nichts geht kaputt.

| Mod | Was übersetzt ist |
|---|---|
| **Storyline Backport** für **VisitAPI** (≈ 3.300) | alle Gesprächszeilen, Story-Aufgaben und ihre Ziele |
| **Definitive Weapon Variants** (≈ 780) | Waffen- und Teilenamen, Beschreibungen |
| **WTT – Artem** (≈ 390) | Gegenstände und Aufgaben |
| **WTT – Content Backport** (≈ 290) | Gegenstände, Kleidung, Aufgaben |
| **Russian SF Pack** (≈ 110) | Ausrüstung |
| **Quest Backport** (≈ 90) | Aufgaben und Ziele |
| **Epic's All In One** (≈ 75) | Gegenstände und Aufgaben |
| **Leg Armor** (≈ 45) | Beinpanzerung |
| **WTT – Armory** (≈ 15) | Gegenstände |
| Karten-Backports von **Manimal**: Interchange, Icebreaker, Lighthouse, Labs Boiler (≈ 40) | Aufgaben und Orte |
| kleinere: **AK Resonant**, **Ref Friendly Quests**, **Gilded Key Storage**, **Hideout Backport**, **NATO Quartermaster**, **Load Ammo Anim**, **BlackDiv**, **Keymaster**, **CS Gas** (je 1–9) | einzelne Gegenstände/Aufgaben |

Dazu kommen rund 670 **Oberflächentexte des Spiels** (Arena, Händler, Versteck, Fehlermeldungen …), die in der deutschen Sprachtabelle von SPT fehlten.

Andere Fassungen dieser Mods können neue Texte haben, die hier noch fehlen – dann erscheinen diese einfach englisch. Bitte melden, dann kommen sie dazu.

## Aufbau der Datei

`texte-ge.json` ist eine flache Zuordnung von Schlüssel zu Text. Die Schlüssel sind die von SPT, also Vorlagen-ID plus Feldname:

```json
{
  "544fb25a4bdc2dfb738b4567 ShortName": "Verband",
  "5580239d4bdc2de7118b4583 Description": "Eine schwere Mündungsbremse …"
}
```

Übliche Feldnamen sind `Name`, `ShortName` und `Description`.

Eigene Einträge kannst du direkt in der installierten Datei `SPT_Runtime/user/mods/DeutscheTexte/texte-ge.json` ergänzen (beim Update wird sie ersetzt – vorher sichern).

## Selbst bauen

Braucht das .NET-10-SDK und eine SPT-4.1.6-Installation.

```bash
./build.sh             # Linux: nur bauen
./build.sh --install   # bauen und in den Spielordner kopieren
```
```powershell
.\build.ps1            # Windows
.\build.ps1 -Install
```

Der Spielordner steht in `Directory.Build.props` (Windows-Standard `C:/SPT`)
oder in der Umgebungsvariable `SPT_DIR`.

## Hilfe

Fehler und Fragen: [GitHub-Issues](https://github.com/Kaanori/spt-deutschetexte/issues).

## Lizenz

MIT – siehe [LICENSE](https://github.com/Kaanori/spt-deutschetexte/blob/main/LICENSE).
