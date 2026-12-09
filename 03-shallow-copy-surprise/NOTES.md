# Notater

- TODO: Hva skjer med selve listen?
- TODO: Hva skjer med objektene i listen?

1. Listen fjerner ikke element fordi at copy er en ny kopi av samme liste. Du fjerner fra kopien men det er den gamle listen som vises i terminalen så ingenting ser fjernet ut.
2. Grunnen til at å bytte navnet fungerer er fordi at når du byttet navn så endrer du på selve objektet i minnet, og kopi listen peker på samme objektet så elementet blir endret begge steder, både nye listen og den nye kopien.
3. Kort sagt: samme minne, forskjellige referanser lager disse forskjellige resultatene.
