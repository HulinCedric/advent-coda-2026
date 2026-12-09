# Example Mapping — Diagrammes

Vue des cartes de [example-mapping.md](example-mapping.md) : 🟨 story, 🟦 règles, 🟩 exemples, ✅ questions tranchées (cartes rouges bordées de vert).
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
    Q1["`✅ Une zone froide et immobile est-elle vraiment sans danger ? → **Oui** : l’énoncé décrit DORMANT comme une « zone inactive, aucune variation ».`"]:::answered
    S -.- Q1
    Q2["`✅ La frontière avec STABLE est-elle à 6 ? → **Non, à 0** : des températures négatives sont DORMANT, des températures positives sont STABLE ; 5 5 5 est STABLE.`"]:::answered
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef answered fill:#ffcdd2,stroke:#2e7d32,stroke-width:3px,color:#000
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
    Q1["`✅ Le seuil critique vaut-il bien 10 ? → **Oui** : l’énoncé écrit « delta ≤ 10 → RÉVEIL ».`"]:::answered
    S -.- Q1
    Q2["`✅ Une montée irrégulière comme 0 1 8 est-elle encore un RÉVEIL ? → **Oui** : elle est strictement croissante et son delta vaut 8.`"]:::answered
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef answered fill:#ffcdd2,stroke:#2e7d32,stroke-width:3px,color:#000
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
    Q1["`✅ Un écart de 10 suffit-il à annoncer une ouverture ? → **Non** : il faut dépasser 10. Les lutins l’ont confirmé et ont corrigé le tableau : -4 0 6 est un RÉVEIL.`"]:::answered
    S -.- Q1
    Q2["`✅ Une hausse concentrée sur une seule variation, comme 0 1 11, est-elle une OUVERTURE ? → **Oui** : elle est strictement croissante et son delta vaut 11.`"]:::answered
    S -.- Q2
    Q3["`✅ Une séquence avec un palier ou un creux, comme -10 -10 0 ou -10 -12 0, est-elle une OUVERTURE ? → **Non** : la croissance est stricte ; aucune règle ne la reconnaît, elle est STABLE par défaut.`"]:::answered
    S -.- Q3
    Q4["`✅ L’écart se mesure-t-il entre la dernière et la première mesure ? → **Non** : le delta est la température maximale moins la minimale. Pour une croissance, les deux valent la même chose.`"]:::answered
    S -.- Q4
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef answered fill:#ffcdd2,stroke:#2e7d32,stroke-width:3px,color:#000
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
    Q1["`✅ Une température élevée commence-t-elle à 6 ? → **Non** : la zone est active dès que ses températures sont positives ; 1 1 1 est STABLE.`"]:::answered
    S -.- Q1
    Q2["`✅ Une zone active qui oscille un peu, comme 6 7 6, est-elle STABLE ? → **Oui, mais par défaut** : ce n’est pas cette règle qui la reconnaît, c’est l’US6.`"]:::answered
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef answered fill:#ffcdd2,stroke:#2e7d32,stroke-width:3px,color:#000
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
    Q1["`✅ Une chute depuis une température élevée, sans montée avant, comme 6 0 -6, est-elle un DANGER ? → **Oui** : la règle ne demande ni montée ni palier avant la chute.`"]:::answered
    S -.- Q1
    Q2["`✅ Une chute brutale se mesure-t-elle sur une variation ou sur toute la séquence ? → **Sur toute la séquence** : entre la première et la dernière température, quelle que soit celle du milieu.`"]:::answered
    S -.- Q2
    Q3["`✅ Une chute brutale commence-t-elle à 12 ? → **Non, à 6** : la dernière température est inférieure ou égale à la première moins 6.`"]:::answered
    S -.- Q3
    Q4["`✅ Faut-il un palier élevé avant la chute ? → **Non** : il faut seulement une première température positive.`"]:::answered
    S -.- Q4
    Q5["`✅ Une première température de 0 est-elle positive ? → **Non** : 0 est négatif, comme pour la frontière entre DORMANT et STABLE ; 0 -3 -6 n’est pas un DANGER.`"]:::answered
    S -.- Q5
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef answered fill:#ffcdd2,stroke:#2e7d32,stroke-width:3px,color:#000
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
    Q1["`✅ Quel état donner à une séquence qui ne suit aucune règle ? → **STABLE** : « Si ces règles ne suffisent pas, on déclare l’état STABLE par défaut ».`"]:::answered
    S -.- Q1
    Q2["`✅ STABLE signifie « zone active mais constante » : une séquence ni active ni constante, comme -2 -5 -2, doit-elle vraiment être STABLE ? → **Oui** : la règle par défaut de l’énoncé prime sur le sens du mot.`"]:::answered
    S -.- Q2
    classDef story fill:#fff59d,stroke:#f9a825,color:#000
    classDef rule fill:#90caf9,stroke:#1565c0,color:#000
    classDef example fill:#a5d6a7,stroke:#2e7d32,color:#000
    classDef answered fill:#ffcdd2,stroke:#2e7d32,stroke-width:3px,color:#000
```