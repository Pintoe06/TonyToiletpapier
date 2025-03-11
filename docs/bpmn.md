## Wat is BPMN en Hoe visualiseer ik het.

### Basis van BPMN:
BPMN (Business Process Model and Notation) is een visuele methode om bedrijfsprocessen te visualiseren. Het helpt bij het analyseren en verbeteren van workflows. De standaard is de Object Management Group (OMG)

### Onderdelen BPMN:
- Deelnemers
Pool: Vertegenwoordigt een organisatie of afdeling.
Lane: Onderdeel binnen een pool, zoals een specifieke rol of functie.

- Activiteiten
Task: Een enkele actie, bijvoorbeeld “factuur controleren”.
Subprocess: Een verzameling taken, zoals “orderverwerking”.
Call Activity: Verwijzing naar een herbruikbaar proces.
Ad-hoc Subprocess: Taken zonder vaste volgorde.
Event Subprocess: Wordt gestart door een gebeurtenis.


- Beslissingen/Gateways
Exclusieve Gateway (XOR): Slechts één pad wordt gekozen.
Parallelle Gateway (AND): Alle paden worden uitgevoerd.
Inclusieve Gateway (OR): Eén of meerdere paden kunnen tegelijk lopen.
Event-gebaseerde Gateway: De keuze hangt af van een gebeurtenis.

- Gebeurtenissen (Events)
Start Event: Begin van het proces.
Intermediate Event: Een gebeurtenis binnen het proces.
End Event: Het proces eindigt hier.

- Artefacten (Extra Info)
Data Object: Documenten of info binnen een proces.
Data Store: Externe opslag voor data.
Tekstannotatie: Extra uitleg in een diagram.
Groep (Group): Groepeert elementen zonder invloed op de processtroom.

### BPMN-model voor Tommyy Toiletpapier:

![Alt-tekst](BPMN.drawio.png)
