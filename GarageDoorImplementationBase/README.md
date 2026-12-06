# Garagentor mit Übergangsbaum testen

Die Anschlussaufgabe prüft den Zustandsautomaten aus Aufgabe 5-5 anhand der Zustandsübergangstabelle aus Aufgabe 5-4. Der erste Tastendruck im Zustand Unbekannt startet das Schliessen.

## Übergangsbaum

Unbekannt bildet die Wurzel. Jeder Zustand wird an einer Stelle im Baum einmal aufgefächert. Weitere Vorkommen dieses Zustands bleiben Blätter. Jeder Pfad von der Wurzel zu einem Blatt ergibt einen Testfall. Dieses Vorgehen begrenzt die Zyklen und dient der Abdeckung der Zustandsübergänge. [Grundlagen zum zustandsbezogenen Test](https://de.wikipedia.org/wiki/Zustandsbezogener_Test#Vorgehensweise)

Auch die in der Tabelle mit `/` markierten Ereignisse sind eingezeichnet. Sie werden ignoriert, Zustand und Motor bleiben dabei gleich. Die Kennungen T01 bis T15 verbinden die Blätter mit den automatischen Tests.

| Kürzel | Ereignis | Methode |
| --- | --- | --- |
| K | Taste gedrückt | `KeyPressed()` |
| U | Endschalter oben | `DoorIsUp()` |
| D | Endschalter unten | `DoorIsDown()` |

```text
Unbekannt
├── U → Unbekannt                                      [T01]
├── D → Unbekannt                                      [T02]
└── K → Schliessend
    ├── U → Schliessend                                [T03]
    ├── D → Geschlossen
    │   ├── U → Geschlossen                            [T04]
    │   ├── D → Geschlossen                            [T05]
    │   └── K → Öffnend
    │       ├── U → Offen
    │       │   ├── K → Schliessend                    [T06]
    │       │   ├── U → Offen                          [T07]
    │       │   └── D → Offen                          [T08]
    │       ├── D → Öffnend                            [T09]
    │       └── K → Gestoppt öffnend
    │           ├── K → Schliessend                    [T10]
    │           ├── U → Gestoppt öffnend               [T11]
    │           └── D → Gestoppt öffnend               [T12]
    └── K → Gestoppt schliessend
        ├── K → Öffnend                                [T13]
        ├── U → Gestoppt schliessend                   [T14]
        └── D → Gestoppt schliessend                   [T15]
```

## Abgeleitete Testfälle

Jeder Test beginnt mit einem neuen `DoorController` im Zustand Unbekannt und mit ausgeschaltetem Motor. Die Ereignisse werden von links nach rechts ausgelöst. Anschliessend werden Zustandsklasse und Motorzustand geprüft.

| Testfall | Ereignisfolge | Erwarteter Zustand | Erwarteter Motor |
| --- | --- | --- | --- |
| T01 | `U` | Unbekannt (`Unknown`) | Aus (`Off`) |
| T02 | `D` | Unbekannt (`Unknown`) | Aus (`Off`) |
| T03 | `KU` | Schliessend (`Closing`) | Ab (`OnDown`) |
| T04 | `KDU` | Geschlossen (`Closed`) | Aus (`Off`) |
| T05 | `KDD` | Geschlossen (`Closed`) | Aus (`Off`) |
| T06 | `KDKUK` | Schliessend (`Closing`) | Ab (`OnDown`) |
| T07 | `KDKUU` | Offen (`Open`) | Aus (`Off`) |
| T08 | `KDKUD` | Offen (`Open`) | Aus (`Off`) |
| T09 | `KDKD` | Öffnend (`Opening`) | Auf (`OnUp`) |
| T10 | `KDKKK` | Schliessend (`Closing`) | Ab (`OnDown`) |
| T11 | `KDKKU` | Gestoppt öffnend (`OpeningStopped`) | Aus (`Off`) |
| T12 | `KDKKD` | Gestoppt öffnend (`OpeningStopped`) | Aus (`Off`) |
| T13 | `KKK` | Öffnend (`Opening`) | Auf (`OnUp`) |
| T14 | `KKU` | Gestoppt schliessend (`ClosingStopped`) | Aus (`Off`) |
| T15 | `KKD` | Gestoppt schliessend (`ClosingStopped`) | Aus (`Off`) |

Die 15 Pfade erreichen alle sieben Zustände. Sie decken alle neun Zustandswechsel und alle zwölf Fälle mit ignorierten Endschaltersignalen ab. Damit werden alle 21 Kombinationen aus Zustand und Ereignis mindestens einmal ausgeführt.

## Automatische Tests

Das MSTest-Projekt [GarageDoor.Tests](Tests/GarageDoor.Tests.csproj) ist bereits in `GarageDoorImplementationBase.sln` eingebunden und referenziert das Simulatorprojekt.

In [DoorControllerTests.cs](Tests/DoorControllerTests.cs) enthält `TransitionTreePathReachesExpectedState` eine `DataRow` je Blatt des Baums. Die Testfallkennung und die Ereignisfolge entsprechen der Tabelle. Die erwarteten Zustände und Motorwerte sind als feste Testdaten hinterlegt.

Sechs zusätzliche Tests aus Aufgabe 5-5 prüfen den Startzustand, den ersten Tastendruck, das Erreichen der unteren Endlage, einen vollständigen Öffnungs- und Schliessvorgang sowie beide Zwischenstopps mit Richtungswechsel. Diese Tests prüfen auch wichtige Zwischenzustände.

Die vorhandene Implementierung wurde in Aufgabe 5-5 in Red-Green-Schritten entwickelt. Für die Anschlussaufgabe werden die Tests anhand des Baums vervollständigt. Insgesamt ergeben sich 21 Testfälle.

Die Tests lassen sich in Visual Studio über den Test-Explorer oder im Repository-Hauptverzeichnis ausführen.

```powershell
dotnet test GarageDoorImplementationBase.sln
```
