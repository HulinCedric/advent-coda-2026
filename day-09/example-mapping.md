# Example Mapping — Le détecteur de portails

La séance du [jour 08](../day-08/example-mapping.md) refaite avec ce que le chapitre 9 nous a appris : les règles écrites de l’énoncé, la réponse des lutins et les décisions prises en TDD.
Le jour 08 reste tel quel, pour garder la trace de ce que nous avions deviné.

Les cartes de chaque story sont dessinées dans [example-mapping-diagrams.md](example-mapping-diagrams.md).
Le langage commun complet est dans [ubiquitous-language.md](ubiquitous-language.md), et chaque story s’exécute en Gherkin dans [tests/Features](tests/Features).

## Langage commun

- **Séquence de températures** : 3 températures consécutives d’une zone ; une ligne du fichier de mesures.
- **Températures constantes** : les trois températures sont identiques.
- **Positive** : strictement supérieure à 0 ; la zone est active.
- **Négative** : pas positive, 0 compris ; la zone est inactive.
- **Croissance** : chaque température est strictement plus haute que la précédente.
- **Delta** : température maximale − température minimale.
- **Seuil critique** : 10 ; une croissance dont le delta le dépasse est une OUVERTURE.
- **Chute brutale** : la première température est positive et la dernière lui est inférieure d’au moins 6, quelle que soit celle du milieu.
- **STABLE par défaut** : l’état d’une séquence qu’aucune règle ne reconnaît.
- **État** : DORMANT, RÉVEIL, OUVERTURE, STABLE ou DANGER.

## 🟨 US1 — Comprendre l’état DORMANT

> **En tant que** lutin analyste\
> **Je veux** identifier quand une zone est considérée comme dormante\
> **Afin de** savoir quand elle ne représente aucun danger immédiat

Gherkin : [US1-Dormant.feature](tests/Features/US1-Dormant.feature)

### 🟦 Règle : les températures sont constantes

- 🟩 L’exemple où la température reste à -12 : `-12 -12 -12` → DORMANT
- 🟩 L’exemple où la température reste à -5 : `-5 -5 -5` → DORMANT
- 🟩 L’exemple où la température reste à -8 : `-8 -8 -8` → DORMANT
- 🟩 L’exemple où la température monte : `-12 -8 -4` → pas DORMANT

### 🟦 Règle : les températures sont négatives, 0 compris

- 🟩 L’exemple où la température reste à 0 : `0 0 0` → DORMANT
- 🟩 L’exemple où la température reste juste positive : `1 1 1` → pas DORMANT

### 🟪 Questions tranchées

- Une zone froide et immobile est-elle vraiment sans danger ? → **Oui** : l’énoncé décrit DORMANT comme une « zone inactive, aucune variation ».
- La frontière avec STABLE est-elle à 6 ? → **Non, à 0** : des températures négatives sont DORMANT, des températures positives sont STABLE ; `5 5 5` est STABLE.

## 🟨 US2 — Détecter un réveil progressif

> **En tant que** lutin de surveillance\
> **Je veux** reconnaître une croissance modérée de température\
> **Afin d’** anticiper une activité imminente

Gherkin : [US2-Awakening.feature](tests/Features/US2-Awakening.feature)

### 🟦 Règle : la croissance est stricte

- 🟩 L’exemple où la température monte de -12 à -4 : `-12 -8 -4` → RÉVEIL
- 🟩 L’exemple où la température monte jusqu’à 0 : `-6 -3 0` → RÉVEIL
- 🟩 L’exemple où la température passe 0 en montant : `-3 0 3` → RÉVEIL
- 🟩 L’exemple où la température monte en restant positive : `1 3 5` → RÉVEIL
- 🟩 L’exemple où la température monte de façon irrégulière : `-4 -2 1` → RÉVEIL
- 🟩 L’exemple où la température marque un palier avant de monter : `1 1 5` → pas RÉVEIL
- 🟩 L’exemple où la température monte puis marque un palier : `1 5 5` → pas RÉVEIL

### 🟦 Règle : le delta ne dépasse pas le seuil critique

- 🟩 L’exemple où le delta atteint juste le seuil critique : `-4 0 6` → RÉVEIL
- 🟩 L’exemple où le delta dépasse juste le seuil critique : `0 5 11` → pas RÉVEIL

### 🟪 Questions tranchées

- Le seuil critique vaut-il bien 10 ? → **Oui** : l’énoncé écrit « delta ≤ 10 → RÉVEIL ».
- Une montée irrégulière comme `0 1 8` est-elle encore un RÉVEIL ? → **Oui** : elle est strictement croissante et son delta vaut 8.

## 🟨 US3 — Identifier une ouverture imminente

> **En tant que** lutin de sécurité\
> **Je veux** détecter une croissance rapide de température\
> **Afin de** savoir qu’une ouverture est possible

Gherkin : [US3-Opening.feature](tests/Features/US3-Opening.feature)

### 🟦 Règle : la croissance est stricte

- 🟩 L’exemple où la température monte de -10 à 5 : `-10 0 5` → OUVERTURE
- 🟩 L’exemple où la température monte en restant positive : `5 10 20` → OUVERTURE
- 🟩 L’exemple où la température passe 0 en montant vite : `-8 -2 5` → OUVERTURE
- 🟩 L’exemple du jour 08 où la température marque un palier avant de monter : `-10 -10 0` → pas OUVERTURE
- 🟩 L’exemple du jour 08 où la température creuse avant de monter : `-10 -12 0` → pas OUVERTURE

### 🟦 Règle : le delta dépasse le seuil critique

- 🟩 L’exemple où la température monte de -4 à 8 : `-4 0 8` → OUVERTURE
- 🟩 L’exemple où le delta dépasse juste le seuil critique : `0 5 11` → OUVERTURE
- 🟩 L’exemple où le delta atteint seulement le seuil critique : `-4 0 6` → pas OUVERTURE

### 🟪 Questions tranchées

- Un écart de 10 suffit-il à annoncer une ouverture ? → **Non** : il faut dépasser 10. Les lutins l’ont confirmé et ont corrigé le tableau : `-4 0 6` est un RÉVEIL.
- Une hausse concentrée sur une seule variation, comme `0 1 11`, est-elle une OUVERTURE ? → **Oui** : elle est strictement croissante et son delta vaut 11.
- Une séquence avec un palier ou un creux, comme `-10 -10 0` ou `-10 -12 0`, est-elle une OUVERTURE ? → **Non** : la croissance est stricte ; aucune règle ne la reconnaît, elle est STABLE par défaut.
- L’écart se mesure-t-il entre la dernière et la première mesure ? → **Non** : le delta est la température maximale moins la minimale. Pour une croissance, les deux valent la même chose.

## 🟨 US4 — Reconnaître une stabilité active

> **En tant que** responsable de l’atelier\
> **Je veux** différencier une zone stable froide d’une zone stable active\
> **Afin de** ne pas confondre sécurité et activité contrôlée

Gherkin : [US4-Stable.feature](tests/Features/US4-Stable.feature)

### 🟦 Règle : les températures sont constantes

- 🟩 L’exemple où la température reste à 6 : `6 6 6` → STABLE
- 🟩 L’exemple où la température reste à 10 : `10 10 10` → STABLE
- 🟩 L’exemple où la température reste à 3 : `3 3 3` → STABLE
- 🟩 L’exemple où la température reste à 15 : `15 15 15` → STABLE
- 🟩 L’exemple où la température reste à 8 : `8 8 8` → STABLE
- 🟩 L’exemple où la température monte : `6 8 10` → pas STABLE

### 🟦 Règle : les températures sont positives

- 🟩 L’exemple où la température reste juste positive : `1 1 1` → STABLE
- 🟩 L’exemple où la température reste à 0 : `0 0 0` → pas STABLE

### 🟪 Questions tranchées

- Une température élevée commence-t-elle à 6 ? → **Non** : la zone est active dès que ses températures sont positives ; `1 1 1` est STABLE.
- Une zone active qui oscille un peu, comme `6 7 6`, est-elle STABLE ? → **Oui, mais par défaut** : ce n’est pas cette règle qui la reconnaît, c’est l’US6.

## 🟨 US5 — Alerter en cas de danger

> **En tant que** lutin en première ligne\
> **Je veux** être alerté lors d’une chute brutale de température\
> **Afin de** déclencher une procédure d’urgence

Gherkin : [US5-Danger.feature](tests/Features/US5-Danger.feature)

### 🟦 Règle : la première température est positive

- 🟩 L’exemple où la température chute de 6 à -6 : `6 0 -6` → DANGER
- 🟩 L’exemple où la température chute de 9 à -1 : `9 5 -1` → DANGER
- 🟩 L’exemple où la température chute de 7 à -5 : `7 2 -5` → DANGER
- 🟩 L’exemple où la chute part de 0 : `0 -3 -6` → pas DANGER
- 🟩 L’exemple du jour 08 où la température monte depuis 0 puis chute : `0 6 -6` → pas DANGER

### 🟦 Règle : la dernière température est inférieure d’au moins 6 à la première

- 🟩 L’exemple où la température chute de 12 à -2 : `12 6 -2` → DANGER
- 🟩 L’exemple où la température chute de 10 à 0 : `10 5 0` → DANGER
- 🟩 L’exemple où la chute atteint juste le seuil de chute brutale : `6 3 0` → DANGER
- 🟩 L’exemple où la chute reste juste sous le seuil de chute brutale : `6 3 1` → pas DANGER

### 🟦 Règle : la température du milieu ne compte pas

- 🟩 L’exemple où la température monte avant de chuter : `6 10 0` → DANGER
- 🟩 L’exemple où la température plonge au milieu puis remonte : `9 -20 5` → pas DANGER

### 🟪 Questions tranchées

- Une chute depuis une température élevée, sans montée avant, comme `6 0 -6`, est-elle un DANGER ? → **Oui** : la règle ne demande ni montée ni palier avant la chute.
- Une chute brutale se mesure-t-elle sur une variation ou sur toute la séquence ? → **Sur toute la séquence** : entre la première et la dernière température, quelle que soit celle du milieu.
- Une chute brutale commence-t-elle à 12 ? → **Non, à 6** : la dernière température est inférieure ou égale à la première moins 6.
- Faut-il un palier élevé avant la chute ? → **Non** : il faut seulement une première température positive.
- Une première température de 0 est-elle positive ? → **Non** : 0 est négatif, comme pour la frontière entre DORMANT et STABLE ; `0 -3 -6` n’est pas un DANGER.

## 🟨 US6 — Classer toutes les séquences

> **En tant que** lutin analyste\
> **Je veux** que chaque séquence reçoive un état\
> **Afin que** le comptage couvre toutes les zones surveillées

Gherkin : [US6-DefaultState.feature](tests/Features/US6-DefaultState.feature)

### 🟦 Règle : une séquence qu’aucune règle ne reconnaît est STABLE par défaut

- 🟩 L’exemple où la température baisse sans chute brutale : `4 2 0` → STABLE
- 🟩 L’exemple où la chute part d’une température négative : `0 -3 -6` → STABLE
- 🟩 L’exemple où la température baisse puis remonte plus haut : `8 2 10` → STABLE
- 🟩 L’exemple où la température baisse puis remonte en restant négative : `-2 -5 -2` → STABLE
- 🟩 L’exemple où la température marque un palier avant de monter : `1 1 5` → STABLE
- 🟩 L’exemple où la température monte puis marque un palier : `1 5 5` → STABLE
- 🟩 L’exemple où la chute reste juste sous la chute brutale : `6 3 1` → STABLE
- 🟩 L’exemple du jour 08 où une zone active oscille : `6 7 6` → STABLE
- 🟩 L’exemple du jour 08 où une zone froide monte puis redescend : `-12 -8 -10` → STABLE

### 🟪 Questions tranchées

- Quel état donner à une séquence qui ne suit aucune règle ? → **STABLE** : « Si ces règles ne suffisent pas, on déclare l’état STABLE par défaut ».
- STABLE signifie « zone active mais constante » : une séquence ni active ni constante, comme `-2 -5 -2`, doit-elle vraiment être STABLE ? → **Oui** : la règle par défaut de l’énoncé prime sur le sens du mot.

## Outcome

### Règles affinées

| État | Règle |
|------|-------|
| DORMANT | températures constantes et négatives |
| RÉVEIL | croissance dont le delta ne dépasse pas le seuil critique |
| OUVERTURE | croissance dont le delta dépasse le seuil critique |
| STABLE | températures constantes et positives |
| DANGER | chute brutale depuis une première température positive |
| STABLE par défaut | aucune des règles précédentes |

### Exemples clés

| Séquence | État | Pourquoi |
|----------|------|----------|
| `0 0 0` | DORMANT | constantes, 0 est négatif |
| `1 1 1` | STABLE | constantes, 1 est positif |
| `-4 0 6` | RÉVEIL | delta 10, ne dépasse pas le seuil critique |
| `0 5 11` | OUVERTURE | delta 11, dépasse le seuil critique |
| `1 1 5` | STABLE | palier, donc pas une croissance |
| `6 10 0` | DANGER | la chute se mesure entre la première et la dernière |
| `6 3 1` | STABLE | chute de 5, sous la chute brutale |
| `0 -3 -6` | STABLE | chute depuis 0, qui n’est pas positif |
| `-2 -5 -2` | STABLE | aucune règle, donc STABLE par défaut |

### Compréhension partagée

- Les règles ne se recouvrent pas : des températures constantes ne montent ni ne chutent, et une croissance finit plus haut qu’elle ne commence. L’ordre dans lequel on les essaie ne change pas l’état.
- Une seule frontière sépare la zone inactive de la zone active : 0 est négatif. DORMANT, STABLE et DANGER s’appuient tous sur elle.
- Deux seuils portent les ampleurs : le seuil critique (10, à dépasser) et la chute brutale (6, à atteindre).
- Chaque état combine des règles plus petites, et certaines sont partagées : « constantes » pour DORMANT et STABLE, « croissance stricte » pour RÉVEIL et OUVERTURE.
- Toute séquence reçoit un état : ce que les règles ne reconnaissent pas est STABLE.

### Du jour 08 au jour 09

| Deviné au jour 08 | Établi au jour 09 |
|-------------------|-------------------|
| Température élevée à partir de 6 | zone active dès qu’une température est positive (> 0) |
| Écart total = dernière − première | delta = maximale − minimale |
| Seuil critique de 10, atteint | seuil critique de 10, dépassé |
| Chute brutale d’au moins 12, après une montée | chute d’au moins 6 depuis une première température positive |
| Séquence sans règle : question ouverte | STABLE par défaut |
| `-4 0 6` → OUVERTURE | `-4 0 6` → RÉVEIL |
| `0 6 -6` → DANGER | `0 6 -6` → STABLE |

### À faire confirmer par les lutins

Plus rien : toutes les questions du jour 08 ont trouvé leur réponse, dans l’énoncé, auprès des lutins ou dans nos décisions sur le langage commun.