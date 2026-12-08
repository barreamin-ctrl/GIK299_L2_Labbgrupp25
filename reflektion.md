# Reflektion - Labb 2 (GIK299_L2_Labbgrupp25)

## Varför vi använde array
I vår klass ´TemperaturAnalys`skapade vi en array med 31 platser (`private double[] temperaturer = new double[31];`) och fyllde den med slumpade temperaturer i `FyllaArrayMedData()`. Vi valde att låta `TemperaturAnalys`ha hand om datan och alla uträkningar, medan `Program`bara skapar ett objekt och kör metoderna.

Eftersom maj alltid har 31 dagar fungerande en array bra. Det blev enkelt att räkna ut vilken dag som hör til vilken temperatur genom att ta `i + 1` (så plats 0 blir 1 maj och plats för 30 blir 31 maj). När vi sorterade använde vi en kopia och en extra array för dagarna (`Array.Sort(kopia, dagar) så att rätt dag hände med rätt temperatur.

## Problem med en fast array
Eftersom en array har en låst storlek på 31 platser finns det några nackdelar om programmet ska byggas ut senare:
* **Går inte att lägga till fler dagar:** Om användaren vill lägga till en månad till går det inte i samma array. Då måste man skapa en helt ny, större array och kopiera över alla gamla värden.
* **Tomma platser kan bli fel:** Om man gör arrayen extra stor från början blir de oanvända platserna `0`, vilket kan göra att till exempel medeltemperaturen räknas ut fel.
* **Svårt att ta bort eller flytta värden:** Det är krångligt att ta bort enstaka dag mitt i eftersom storleken inte ändras av sig själv.

## Vad vi har lärt oss
Om programmet skulle behöva hantera olika många dagar eller flera månader hade en `List<double>` varit bättre, eftersom den kan växa och krympa av sig själv. Att skriva alla uträkningar med vanliga loopar utan LINQ har gjort att vi förstår index mycket bättre, och hur man hanterar gränsfall som 1 maj, 31 maj och felaktiga inmatningar med `TryParse`.

