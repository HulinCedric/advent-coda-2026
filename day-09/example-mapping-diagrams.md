# Example Mapping — Diagrammes

Vue des cartes de [example-mapping.md](example-mapping.md) : 🟨 story, 🟦 règles, 🟩 exemples. Les questions du jour 08 sont toutes tranchées : leurs réponses sont dans les cartes.
Les cartes du jour 08, avant ces réponses, sont dans [day-08/example-mapping-diagrams.md](../day-08/example-mapping-diagrams.md).

## US1 — Comprendre l’état DORMANT

```mermaid
flowchart TD
    S["`US1 — Comprendre l’état DORMANT`"]:::story
    R1["`Des températures constantes et négatives sont DORMANT`"]:::rule
    S --> R1
    R1E1["`-12 -12 -12 → DORMANT`"]:::example
    R1 --> R1E1
    R1E2["`0 0 0 → DORMANT`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`-5 -5 -5 → DORMANT`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-8 -8 -8 → DORMANT`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`1 1 1 → pas DORMANT`"]:::example
    R1E4 ~~~ R1E5
    R1E6["`-12 -8 -4 → pas DORMANT`"]:::example
    R1E5 ~~~ R1E6
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US2 — Détecter un réveil progressif

```mermaid
flowchart TD
    S["`US2 — Détecter un réveil progressif`"]:::story
    R1["`Une croissance dont le delta ne dépasse pas le seuil critique est un RÉVEIL`"]:::rule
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
    R1E6["`-4 0 6 → RÉVEIL`"]:::example
    R1E5 ~~~ R1E6
    R1E7["`1 1 5 → pas RÉVEIL`"]:::example
    R1E6 ~~~ R1E7
    R1E8["`1 5 5 → pas RÉVEIL`"]:::example
    R1E7 ~~~ R1E8
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US3 — Identifier une ouverture imminente

```mermaid
flowchart TD
    S["`US3 — Identifier une ouverture imminente`"]:::story
    R1["`Une croissance dont le delta dépasse le seuil critique est une OUVERTURE`"]:::rule
    S --> R1
    R1E1["`-4 0 8 → OUVERTURE`"]:::example
    R1 --> R1E1
    R1E2["`-10 0 5 → OUVERTURE`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`5 10 20 → OUVERTURE`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`-8 -2 5 → OUVERTURE`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`0 5 11 → OUVERTURE`"]:::example
    R1E4 ~~~ R1E5
    R1E6["`-4 0 6 → pas OUVERTURE`"]:::example
    R1E5 ~~~ R1E6
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US4 — Reconnaître une stabilité active

```mermaid
flowchart TD
    S["`US4 — Reconnaître une stabilité active`"]:::story
    R1["`Des températures constantes et positives sont STABLE`"]:::rule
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
    R1E6["`1 1 1 → STABLE`"]:::example
    R1E5 ~~~ R1E6
    R1E7["`0 0 0 → pas STABLE`"]:::example
    R1E6 ~~~ R1E7
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
```

## US5 — Alerter en cas de danger

```mermaid
flowchart TD
    S["`US5 — Alerter en cas de danger`"]:::story
    R1["`Une chute brutale depuis une première température positive est un DANGER`"]:::rule
    S --> R1
    R1E1["`6 0 -6 → DANGER`"]:::example
    R1 --> R1E1
    R1E2["`9 5 -1 → DANGER`"]:::example
    R1E1 ~~~ R1E2
    R1E3["`10 5 0 → DANGER`"]:::example
    R1E2 ~~~ R1E3
    R1E4["`7 2 -5 → DANGER`"]:::example
    R1E3 ~~~ R1E4
    R1E5["`12 6 -2 → DANGER`"]:::example
    R1E4 ~~~ R1E5
    R1E6["`6 10 0 → DANGER`"]:::example
    R1E5 ~~~ R1E6
    R1E7["`6 3 1 → pas DANGER`"]:::example
    R1E6 ~~~ R1E7
    R1E8["`0 -3 -6 → pas DANGER`"]:::example
    R1E7 ~~~ R1E8
    R1E9["`0 6 -6 → pas DANGER`"]:::example
    R1E8 ~~~ R1E9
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