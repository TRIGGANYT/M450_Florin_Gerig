# MoqedCalculator

## Wechselkurse

Der handgeschriebene Stub liefert immer den Kurs 2. Damit ergibt der erste Test für 10 CHF den Betrag 20 USD. Nach dem Wechsel zu einem unkonfigurierten Moq-Objekt ergab derselbe Test 0 USD. Moq verwendet standardmässig einen losen Mock. Für einen Aufruf ohne passendes Setup liefert er bei double den Standardwert 0. [Moq Quickstart – Mock Behavior](https://github.com/devlooped/moq/wiki/Quickstart#customizing-mock-behavior)

Für CHF → USD passt nur GetRate(Currency.USD, Currency.CHF). Der erste Parameter ist die Zielwährung und der zweite die Ausgangswährung. Das umgekehrte Setup gehört zu USD → CHF. Ein Kurs von 2 in beiden Richtungen ergibt beim Hin- und Zurückrechnen den vierfachen Betrag. Die Moq-Tests verwenden stattdessen die festen Testkurse 1,25 USD pro CHF und 0,80 CHF pro USD.

## Verifikation

Verify mit Times.Once prüft den erwarteten Aufruf und seine Häufigkeit. VerifyNoOtherCalls steht danach am Ende der Assert-Phase und deckt Aufrufe auf, die noch nicht verifiziert wurden. Ein zusätzlicher Aufruf für das umgekehrte Währungspaar liess den Test bei VerifyNoOtherCalls scheitern, obwohl der berechnete Betrag stimmte. [Moq Quickstart – Verification](https://github.com/devlooped/moq/wiki/Quickstart#verification)

## Ausdrücke und Datendienst

Die Ausdruckstests verwenden It.IsRegex für gültige Eingaben. Bei einer abgelehnten Eingabe prüfen sie, dass der Calculator eine InvalidArgumentException auslöst und den Dienst nicht zur Auswertung aufruft. [Moq Quickstart – Matching Arguments](https://github.com/devlooped/moq/wiki/Quickstart#matching-arguments)

Der Aufrufer öffnet und schliesst die Datenquelle, weil CollectDataFrom keinen Pfad erhält. Die Methode liest den ersten Wert mit GetFirst und danach mit GetNext bis zum ersten false. Eine leere Datenquelle ergibt 0. Die Tests verwenden SetupSequence für aufeinanderfolgende bool-Rückgaben und MockSequence für unterschiedliche out-Werte in festgelegter Aufrufreihenfolge. [Moq Quickstart – Sequences](https://github.com/devlooped/moq/wiki/Quickstart#miscellaneous)
