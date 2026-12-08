# Example Mapping — Les températures fracturées

## Langage commun

- **Séquence de températures** : liste ordonnée de 3 mesures consécutives provenant d’une zone surveillée.
- **Variation** : différence entre deux mesures consécutives dans la séquence.
- **Écart total** : différence entre la dernière et la première mesure de la séquence.
- **Séquence constante** : séquence dont les trois températures sont identiques.
- **Montée** : séquence dont les températures sont strictement croissantes.
- **Seuil critique** : écart total à partir duquel une montée est forte ; il vaut 10.
- **Température élevée** : température d’au moins 6.
- **Température froide** : température sous 6.
- **Chute brutale** : variation descendante d’au moins 12.
- **Inversion brutale** : chute rapide de la température après une montée ou valeur élevée constante.
- **État** : description qualitative de la zone selon la séquence (DORMANT, RÉVEIL, OUVERTURE, STABLE, DANGER).

## 🟨 US1 — Comprendre l’état DORMANT

> **En tant que** lutin analyste\
> **Je veux** identifier quand une zone est considérée comme dormante\
> **Afin de** savoir quand elle ne représente aucun danger immédiat

```gherkin
Étant donné une séquence de températures identiques
Quand aucune variation n’est observée
Alors l’état déduit est DORMANT
```

### 🟦 Règle : une séquence constante froide est DORMANT

- 🟩 L’exemple où la température reste à -12 : `-12, -12, -12` → DORMANT
- 🟩 L’exemple où la température monte : `-12, -8, -4` → pas DORMANT
- 🟩 L’exemple où la température reste élevée, à 6 : `6, 6, 6` → pas DORMANT

### 🟥 Questions

- `-12, -12, -12` → DORMANT est déduit, pas confirmé : une zone froide et immobile est-elle vraiment sans danger ?
- La frontière avec STABLE est fixée à 6 d’après un seul exemple : `5, 5, 5` est-elle DORMANT ?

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

## 🟨 US2 — Détecter un réveil progressif

> **En tant que** lutin de surveillance\
> **Je veux** reconnaître une montée progressive de température\
> **Afin d'** anticiper une activité imminente

```gherkin
Étant donné une séquence de températures strictement croissantes
Quand l’augmentation est modérée
Alors l’état déduit est RÉVEIL
```

### 🟦 Règle : une montée dont l’écart total reste sous le seuil critique est RÉVEIL

- 🟩 L’exemple où la température monte de -12 à -4 : `-12, -8, -4` → RÉVEIL
- 🟩 L’exemple où la température reste à -12 : `-12, -12, -12` → pas RÉVEIL
- 🟩 L’exemple où la température monte un peu en restant positive : `1, 2, 3` → RÉVEIL
- 🟩 L’exemple où l’écart total reste juste sous le seuil critique : `-9, -5, 0` → RÉVEIL
- 🟩 L’exemple où la température monte puis marque un palier : `-12, -8, -8` → pas RÉVEIL

### 🟥 Questions

- `-12, -8, -4` → RÉVEIL est déduit, pas confirmé : le seuil critique vaut-il bien 10, fixé d’après un seul exemple d’OUVERTURE ?
- La story parle de montée « progressive » : une montée irrégulière comme `0, 1, 8` est-elle encore un RÉVEIL ?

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

## 🟨 US3 — Identifier une ouverture imminente

> **En tant que** lutin de sécurité\
> **Je veux** détecter une hausse rapide et continue de température\
> **Afin de** savoir qu’une ouverture est possible

```gherkin
Étant donné une séquence de températures fortement croissantes
Quand l’écart total dépasse un seuil critique
Alors l’état déduit est OUVERTURE
```

### 🟦 Règle : une montée dont l’écart total atteint le seuil critique est OUVERTURE

- 🟩 L’exemple où la température monte de -4 à 6 : `-4, 0, 6` → OUVERTURE
- 🟩 L’exemple où la température monte beaucoup sans devenir positive : `-20, -10, 0` → OUVERTURE
- 🟩 L’exemple où la température monte un peu en restant positive : `1, 2, 3` → pas OUVERTURE
- 🟩 L’exemple où l’écart total reste juste sous le seuil critique : `-9, -5, 0` → pas OUVERTURE

### 🟥 Questions

- `-4, 0, 6` → OUVERTURE est déduit, pas confirmé : un écart total de 10 suffit-il vraiment à annoncer une ouverture ?
- La story parle de hausse « continue », le Gherkin d’un écart total : une hausse concentrée sur une seule variation, comme `0, 1, 11`, est-elle une OUVERTURE ?
- Le Gherkin dit que l’écart total « dépasse » le seuil critique : un écart total égal au seuil est-il une OUVERTURE ?
- Le Gherkin dit « fortement croissantes », pas « strictement » : une séquence avec un palier ou un creux, comme `-10, -10, 0` ou `-10, -12, 0`, est-elle une OUVERTURE ?
- Le statement ne définit pas l’écart total : est-ce bien la différence entre la dernière et la première mesure ?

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

## 🟨 US4 — Reconnaître une stabilité active

> **En tant que** responsable de l’atelier\
> **Je veux** différencier une zone stable froide d’une zone stable active\
> **Afin de** ne pas confondre sécurité et activité contrôlée

```gherkin
Étant donné une séquence de températures élevées et constantes
Quand aucune variation n’est détectée
Alors l’état déduit est STABLE
```

### 🟦 Règle : une séquence constante élevée est STABLE

- 🟩 L’exemple où la température reste à 6 : `6, 6, 6` → STABLE
- 🟩 L’exemple où la température reste bien au-dessus de 6 : `20, 20, 20` → STABLE
- 🟩 L’exemple où la température reste à -12 : `-12, -12, -12` → pas STABLE

### 🟥 Questions

- `6, 6, 6` → STABLE est déduit, pas confirmé : une température élevée commence-t-elle bien à 6 ?
- Le Gherkin exige « aucune variation » : une zone élevée qui oscille un peu, comme `6, 7, 6`, est-elle STABLE ?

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

## 🟨 US5 — Alerter en cas de danger

> **En tant que** lutin en première ligne\
> **Je veux** être alerté lors d’une inversion brutale de température\
> **Afin de** déclencher une procédure d’urgence

```gherkin
Étant donné une séquence avec une variation ascendante suivie d’une chute brutale
Quand la tendance s’inverse fortement
Alors l’état déduit est DANGER
```

### 🟦 Règle : une chute brutale après une variation ascendante est DANGER

- 🟩 L’exemple où la température monte puis chute fortement : `0, 6, -6` → DANGER
- 🟩 L’exemple où la chute reste juste sous la chute brutale : `0, 6, -5` → pas DANGER
- 🟩 L’exemple où la température monte puis baisse un peu : `0, 2, 1` → pas DANGER

### 🟦 Règle à confirmer : une chute depuis une température élevée, sans montée avant, est DANGER

### 🟥 Questions

- `6, 0, -6` chute depuis une température élevée sans montée avant : son état DANGER est déduit, pas confirmé. Est-ce un DANGER ?
- `6, 0, -6` chute de 12 en tout, mais de 6 à chaque variation : une chute brutale se mesure-t-elle sur une variation ou sur toute la séquence ?
- `0, 6, -6` chute de 12 exactement : une chute brutale commence-t-elle à 12, ou faut-il dépasser 12 ?
- La définition du tableau parle de « valeur élevée constante » : faut-il un palier élevé avant la chute ? `6, 0, -6` n’en a pas.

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

## Outcome

### Règles affinées

| État | Règle |
|------|-------|
| DORMANT | séquence constante froide |
| RÉVEIL | montée dont l’écart total reste sous le seuil critique |
| OUVERTURE | montée dont l’écart total atteint le seuil critique |
| STABLE | séquence constante élevée |
| DANGER | chute brutale (d’au moins 12) après une variation ascendante ; chute depuis une température élevée sans montée avant, à confirmer |

### Exemples clés

| Séquence | État | Pourquoi |
|----------|------|----------|
| `-12, -12, -12` | DORMANT | identiques, sous 6 |
| `6, 6, 6` | STABLE | identiques, à partir de 6 |
| `-12, -8, -4` | RÉVEIL | écart total 8, sous le seuil critique |
| `-9, -5, 0` | RÉVEIL | écart total 9, juste sous le seuil critique |
| `-12, -8, -8` | aucun | palier, donc pas une montée |
| `-4, 0, 6` | OUVERTURE | écart total 10, atteint le seuil critique |
| `0, 6, -6` | DANGER | monte puis chute de 12 |
| `0, 6, -5` | aucun | monte puis chute de 11, sous la chute brutale |

### Compréhension partagée

- Ce n’est pas la température brute qui compte, mais son évolution : variation, écart total, chute.
- Les règles combinent une forme (séquence constante, montée, inversion) et une ampleur.
- Trois valeurs portent les frontières : la température élevée (6), le seuil critique (10) et la chute brutale (12).

### À faire confirmer par les lutins

- Les états du tableau sont déduits, pas confirmés : les valeurs 6, 10 et 12 viennent chacune d’un seul exemple.
- `6, 0, -6` est-elle un DANGER sans montée avant, et une chute brutale se mesure-t-elle sur une variation ou sur toute la séquence ?
- Les frontières sont placées sur l’exemple connu (6, 10, 12 inclus), alors que le Gherkin d’US3 dit « dépasse » : faut-il les inclure ?
- « Fortement croissantes » exige-t-il que chaque variation monte, et l’écart total est-il bien la différence entre la dernière et la première mesure ?
- Les exemples ajoutés pendant la séance (`20, 20, 20`, `-12, -8, -8`, `-9, -5, 0`, `0, 6, -5`, `0, 2, 1`, `-20, -10, 0`, `1, 2, 3`) sont déduits de nos règles ou de nos réponses : les lutins les confirment-ils ?
- Quel état donner à une séquence qui ne suit aucune règle, comme `6, 7, 6` ou `-12, -8, -10` ?