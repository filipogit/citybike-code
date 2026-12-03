# Gränsfall i PriceCalculator

## Värden jag testar
- 0 sekunder: 10 kr. Ingen påbörjad minut, bara upplåsningsavgiften (P1).
- 59 sekunder: 12,50 kr. Precis före första minutgränsen, räknas som en påbörjad minut (P2).
- 1 sekund: 12,50 kr. Precis efter 0, minsta tid som ger en påbörjad minut (P2).
- 60 sekunder: 12,50 kr. Exakt en minut, ska inte räknas som två minuter (P2).
- 61 sekunder: 15 kr. Precis efter en minut, nu har minut två påbörjats (P2).
- 120 sekunder: 15 kr. Exakt två minuter, på gränsen (P2).
- 121 sekunder: 17,50 kr. Precis efter två minuter, tredje minuten påbörjad (P2).
- 5 760 sekunder (96 minuter): 250 kr. 10 + 96 × 2,50 = 250, priset når exakt taket (P3).
- 5 761 sekunder: 250 kr. Precis efter taket, utan tak hade det blivit 252,50 kr (P3).
- -1 sekund: ArgumentOutOfRangeException. Precis under 0, minsta ogiltiga tid.
- int.MaxValue sekunder: 250 kr. Största möjliga indata, kan komma från ett annat system (P3).

## Varför de är intressanta
- Fel uppstår oftast vid gränser. Med "påbörjade minuter" (P2) är det lätt att räkna fel precis vid en minutgräns, till exempel med heltalsdivision som kapar decimaler.
- Värden mitt i ett intervall (30 eller 90 sekunder) ger samma svar både med rätt och fel avrundning, så de hittar inte felet. Värdena precis före, på och efter gränsen gör det.
- Taket (P3) behöver testas både där det precis nås (96 minuter) och precis efter (96 minuter + 1 sekund), annars vet vi inte att kapningen slår till på rätt ställe.
- 0 och -1 testar gränsen mellan giltig och ogiltig tid.
- int.MaxValue testar vad som händer med extrema värden, där beräkningar kan svämma över.
