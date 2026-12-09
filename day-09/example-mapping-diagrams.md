# Example Mapping — Diagrammes

Vue des cartes de [example-mapping.md](example-mapping.md) : 🟨 story, 🟦 règles, 🟩 exemples. Les questions du jour 08 sont toutes tranchées : leurs réponses sont dans les cartes.
Les cartes du jour 08, avant ces réponses, sont dans [day-08/example-mapping-diagrams.md](../day-08/example-mapping-diagrams.md).

## US1 — Comprendre l’état DORMANT

```mermaid
flowchart TD
    S["`US1 — Comprendre l’état DORMANT`"]:::story
    R1["`Les températures sont constantes`"]:::rule
    S --> R1
    R1E1["`-12 -12 -12 → DORMANT`"]:::example
    R1 --> R1E1
    R1E2["`-5 -5 -5 → DORMANT`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`-8 -8 -8 → DORMANT`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-12 -8 -4 → pas DORMANT`"]:::example
    R1E3 ~~~ R1E4
    R2["`Les températures sont négatives, 0 compris`"]:::rule
    S --> R2
    R2E1["`0 0 0 → DORMANT`"]:::example
    R2 --> R2E1
    R2E2["`1 1 1 → pas DORMANT`"]:::example
    R2E1 ~~~ R2E2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US2 — Détecter un réveil progressif

```mermaid
flowchart TD
    S["`US2 — Détecter un réveil progressif`"]:::story
    R1["`La croissance est stricte`"]:::rule
    S --> R1
    R1E1["`-12 -8 -4 → RÉVEIL`"]:::example
    R1 --> R1E1
    R1E2["`-6 -3 0 → RÉVEIL`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`-3 0 3 → RÉVEIL`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`1 3 5 → RÉVEIL`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`-4 -2 1 → RÉVEIL`"]:::example
    R1E4 ~~~ R1E5
    R1E6["`1 1 5 → pas RÉVEIL`"]:::example
    R1E5 ~~~ R1E6
    R1E7["`1 5 5 → pas RÉVEIL`"]:::example
    R1E6 ~~~ R1E7
    R2["`Le delta ne dépasse pas le seuil critique`"]:::rule
    S --> R2
    R2E1["`-4 0 6 → RÉVEIL`"]:::example
    R2 --> R2E1
    R2E2["`0 5 11 → pas RÉVEIL`"]:::example
    R2E1 ~~~ R2E2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US3 — Identifier une ouverture imminente

```mermaid
flowchart TD
    S["`US3 — Identifier une ouverture imminente`"]:::story
    R1["`La croissance est stricte`"]:::rule
    S --> R1
    R1E1["`-10 0 5 → OUVERTURE`"]:::example
    R1 --> R1E1
    R1E2["`5 10 20 → OUVERTURE`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`-8 -2 5 → OUVERTURE`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-10 -10 0 → pas OUVERTURE`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`-10 -12 0 → pas OUVERTURE`"]:::example
    R1E4 ~~~ R1E5
    R2["`Le delta dépasse le seuil critique`"]:::rule
    S --> R2
    R2E1["`-4 0 8 → OUVERTURE`"]:::example
    R2 --> R2E1
    R2E2["`0 5 11 → OUVERTURE`"]:::example
    R2E1 ~~~ R2E2
    R2E3["`-4 0 6 → pas OUVERTURE`"]:::example
    R2E2 ~~~ R2E3
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US4 — Reconnaître une stabilité active

```mermaid
flowchart TD
    S["`US4 — Reconnaître une stabilité active`"]:::story
    R1["`Les températures sont constantes`"]:::rule
    S --> R1
    R1E1["`6 6 6 → STABLE`"]:::example
    R1 --> R1E1
    R1E2["`10 10 10 → STABLE`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`3 3 3 → STABLE`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`15 15 15 → STABLE`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`8 8 8 → STABLE`"]:::example
    R1E4 ~~~ R1E5
    R1E6["`6 8 10 → pas STABLE`"]:::example
    R1E5 ~~~ R1E6
    R2["`Les températures sont positives`"]:::rule
    S --> R2
    R2E1["`1 1 1 → STABLE`"]:::example
    R2 --> R2E1
    R2E2["`0 0 0 → pas STABLE`"]:::example
    R2E1 ~~~ R2E2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US5 — Alerter en cas de danger

```mermaid
flowchart TD
    S["`US5 — Alerter en cas de danger`"]:::story
    R1["`La première température est positive`"]:::rule
    S --> R1
    R1E1["`6 0 -6 → DANGER`"]:::example
    R1 --> R1E1
    R1E2["`9 5 -1 → DANGER`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`7 2 -5 → DANGER`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`0 -3 -6 → pas DANGER`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`0 6 -6 → pas DANGER`"]:::example
    R1E4 ~~~ R1E5
    R2["`La dernière température est inférieure d’au moins 6 à la première`"]:::rule
    S --> R2
    R2E1["`12 6 -2 → DANGER`"]:::example
    R2 --> R2E1
    R2E2["`10 5 0 → DANGER`"]:::example
    R2E1 ~~~ R2E2
    R2E3["`6 3 0 → DANGER`"]:::example
    R2E2 ~~~ R2E3
    R2E4["`6 3 1 → pas DANGER`"]:::example
    R2E3 ~~~ R2E4
    R3["`La température du milieu ne compte pas`"]:::rule
    S --> R3
    R3E1["`6 10 0 → DANGER`"]:::example
    R3 --> R3E1
    R3E2["`9 -20 5 → pas DANGER`"]:::example
    R3E1 ~~~ R3E2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US6 — Classer toutes les séquences

```mermaid
flowchart TD
    S["`US6 — Classer toutes les séquences`"]:::story
    R1["`Une séquence qu’aucune règle ne reconnaît est STABLE par défaut`"]:::rule
    S --> R1
    R1E1["`4 2 0 → STABLE`"]:::example
    R1 --> R1E1
    R1E2["`0 -3 -6 → STABLE`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`8 2 10 → STABLE`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-2 -5 -2 → STABLE`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`1 1 5 → STABLE`"]:::example
    R1E4 ~~~ R1E5
    R1E6["`1 5 5 → STABLE`"]:::example
    R1E5 ~~~ R1E6
    R1E7["`6 3 1 → STABLE`"]:::example
    R1E6 ~~~ R1E7
    R1E8["`6 7 6 → STABLE`"]:::example
    R1E7 ~~~ R1E8
    R1E9["`-12 -8 -10 → STABLE`"]:::example
    R1E8 ~~~ R1E9
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```