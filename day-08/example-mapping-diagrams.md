# Example Mapping — Diagrammes

Vue des cartes de [example-mapping.md](example-mapping.md) : 🟨 story, 🟦 règles, 🟩 exemples, 🟥 questions.

## US1 — Comprendre l’état DORMANT

```mermaid
flowchart TD
    S["`US1 — Comprendre l’état DORMANT`"]:::story
    R1["`Une séquence constante froide est DORMANT`"]:::rule
    S --> R1
    R1E1["`-12, -12, -12 → DORMANT`"]:::example
    R1 --> R1E1
    R1E2["`-12, -8, -4 → pas DORMANT`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`6, 6, 6 → pas DORMANT`"]:::example
    R1E2 ~~~ R1E3
    Q1["`-12, -12, -12 → DORMANT est déduit, pas confirmé : une zone froide et immobile est-elle vraiment sans danger ?`"]:::question
    S -.- Q1
    Q2["`La frontière avec STABLE est fixée à 6 d’après un seul exemple : 5, 5, 5 est-elle DORMANT ?`"]:::question
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef question fill:#ef9a9a,stroke:#c62828,color:#000
```

## US2 — Détecter un réveil progressif

```mermaid
flowchart TD
    S["`US2 — Détecter un réveil progressif`"]:::story
    R1["`Une montée dont l’écart total reste sous le seuil critique est RÉVEIL`"]:::rule
    S --> R1
    R1E1["`-12, -8, -4 → RÉVEIL`"]:::example
    R1 --> R1E1
    R1E2["`-12, -12, -12 → pas RÉVEIL`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`1, 2, 3 → RÉVEIL`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-9, -5, 0 → RÉVEIL`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`-12, -8, -8 → pas RÉVEIL`"]:::example
    R1E4 ~~~ R1E5
    Q1["`-12, -8, -4 → RÉVEIL est déduit, pas confirmé : le seuil critique vaut-il bien 10, fixé d’après un seul exemple d’OUVERTURE ?`"]:::question
    S -.- Q1
    Q2["`La story parle de montée « progressive » : une montée irrégulière comme 0, 1, 8 est-elle encore un RÉVEIL ?`"]:::question
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef question fill:#ef9a9a,stroke:#c62828,color:#000
```

## US3 — Identifier une ouverture imminente

```mermaid
flowchart TD
    S["`US3 — Identifier une ouverture imminente`"]:::story
    R1["`Une montée dont l’écart total atteint le seuil critique est OUVERTURE`"]:::rule
    S --> R1
    R1E1["`-4, 0, 6 → OUVERTURE`"]:::example
    R1 --> R1E1
    R1E2["`-20, -10, 0 → OUVERTURE`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`1, 2, 3 → pas OUVERTURE`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-9, -5, 0 → pas OUVERTURE`"]:::example
    R1E3 ~~~ R1E4
    Q1["`-4, 0, 6 → OUVERTURE est déduit, pas confirmé : un écart total de 10 suffit-il vraiment à annoncer une ouverture ?`"]:::question
    S -.- Q1
    Q2["`La story parle de hausse « continue », le Gherkin d’un écart total : une hausse concentrée sur une seule variation, comme 0, 1, 11, est-elle une OUVERTURE ?`"]:::question
    S -.- Q2
    Q3["`Le Gherkin dit que l’écart total « dépasse » le seuil critique : un écart total égal au seuil est-il une OUVERTURE ?`"]:::question
    S -.- Q3
    Q4["`Le Gherkin dit « fortement croissantes », pas « strictement » : une séquence avec un palier ou un creux, comme -10, -10, 0 ou -10, -12, 0, est-elle une OUVERTURE ?`"]:::question
    S -.- Q4
    Q5["`Le statement ne définit pas l’écart total : est-ce bien la différence entre la dernière et la première mesure ?`"]:::question
    S -.- Q5
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef question fill:#ef9a9a,stroke:#c62828,color:#000
```

## US4 — Reconnaître une stabilité active

```mermaid
flowchart TD
    S["`US4 — Reconnaître une stabilité active`"]:::story
    R1["`Une séquence constante élevée est STABLE`"]:::rule
    S --> R1
    R1E1["`6, 6, 6 → STABLE`"]:::example
    R1 --> R1E1
    R1E2["`20, 20, 20 → STABLE`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`-12, -12, -12 → pas STABLE`"]:::example
    R1E2 ~~~ R1E3
    Q1["`6, 6, 6 → STABLE est déduit, pas confirmé : une température élevée commence-t-elle bien à 6 ?`"]:::question
    S -.- Q1
    Q2["`Le Gherkin exige « aucune variation » : une zone élevée qui oscille un peu, comme 6, 7, 6, est-elle STABLE ?`"]:::question
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef question fill:#ef9a9a,stroke:#c62828,color:#000
```

## US5 — Alerter en cas de danger

```mermaid
flowchart TD
    S["`US5 — Alerter en cas de danger`"]:::story
    R1["`Une chute brutale après une variation ascendante est DANGER`"]:::rule
    S --> R1
    R1E1["`0, 6, -6 → DANGER`"]:::example
    R1 --> R1E1
    R1E2["`0, 6, -5 → pas DANGER`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`0, 2, 1 → pas DANGER`"]:::example
    R1E2 ~~~ R1E3
    R2["`À confirmer : une chute depuis une température élevée, sans montée avant, est DANGER`"]:::rule
    S --> R2
    Q1["`6, 0, -6 chute depuis une température élevée sans montée avant : son état DANGER est déduit, pas confirmé. Est-ce un DANGER ?`"]:::question
    S -.- Q1
    Q2["`6, 0, -6 chute de 12 en tout, mais de 6 à chaque variation : une chute brutale se mesure-t-elle sur une variation ou sur toute la séquence ?`"]:::question
    S -.- Q2
    Q3["`0, 6, -6 chute de 12 exactement : une chute brutale commence-t-elle à 12, ou faut-il dépasser 12 ?`"]:::question
    S -.- Q3
    Q4["`La définition du tableau parle de « valeur élevée constante » : faut-il un palier élevé avant la chute ? 6, 0, -6 n’en a pas.`"]:::question
    S -.- Q4
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef question fill:#ef9a9a,stroke:#c62828,color:#000
```