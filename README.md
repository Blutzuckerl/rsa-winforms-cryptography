# RSA WinForms Cryptography

WinForms-Anwendung zur Demonstration zentraler RSA-Konzepte:
- Schlüsselerzeugung aus Primzahlen `p`, `q` und Exponent `e`
- Berechnung von `m = (p - 1) * (q - 1)` und `n = p * q`
- Bestimmung des privaten Exponenten `d` über den erweiterten euklidischen Algorithmus
- Ver- und Entschlüsselung von Text über modulare Exponentiation

## Projektüberblick

Dieses Projekt ist eine desktopbasierte Lern- und Demonstrationsanwendung in C# (.NET Framework, WinForms).  
Der Fokus liegt auf Nachvollziehbarkeit der Rechenschritte in der Oberfläche und nicht auf produktionsreifer Kryptografie.

## Features

- Eingabevalidierung für `p`, `q`, `e` (inkl. Primzahl- und Teilerfremdheitsprüfung)
- Schrittweise Darstellung des erweiterten euklidischen Algorithmus
- Berechnung und Anzeige der RSA-Schlüsselparameter
- Textbasierte Ver- und Entschlüsselung innerhalb der GUI
- Modulare Exponentiation per Square-and-Multiply

## Tech-Stack

- Sprache: C#
- GUI: Windows Forms
- Framework: .NET Framework 4.7.2
- IDE: Visual Studio (klassisches `.csproj`-Format)

## Build & Run

### Voraussetzungen

- Windows
- Visual Studio 2019/2022 (mit .NET-Desktopentwicklung)

### Starten

1. `RSA.sln` in Visual Studio öffnen.
2. Build-Konfiguration `Debug` oder `Release` wählen.
3. Projekt starten (`F5`).

## Bekannte Grenzen

- Für didaktische Zwecke entwickelt, nicht für produktiven Sicherheitseinsatz.
- Verwendet `long` statt BigInteger-basierter, kryptografisch großer Schlüssel.
- GUI und Datenfluss sind auf Verständlichkeit optimiert, nicht auf maximale Robustheit.

## Lernfokus

Das Projekt zeigt die praktische Umsetzung folgender Themen:
- Primzahlprüfung und Zahlentheorie-Grundlagen
- Erweiterter euklidischer Algorithmus
- Modulare Arithmetik und effiziente Potenzierung
- Verknüpfung von Algorithmik und GUI in WinForms

## Lizenz

Dieses Projekt steht unter der MIT-Lizenz. Details siehe [`LICENSE`](./LICENSE).
