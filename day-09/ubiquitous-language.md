# Langage commun — Le détecteur de portails

Le chapitre 9 donne les règles que le jour 08 avait dû deviner, et les lutins ont tranché les cas ambigus.
Ce fichier met à jour le [langage commun du jour 08](../day-08/example-mapping.md#langage-commun) avec ce savoir, et le relie au [code de production](src).
L’[Example Mapping du jour 09](example-mapping.md) reprend les stories du jour 08 avec ce savoir.

## Langage commun

| Terme | Définition | Code |
|-------|------------|------|
| **Séquence de températures** | 3 températures consécutives d’une zone ; une ligne du fichier de mesures | `TemperatureSequence`, `Temperatures` |
| **Interpréter** | donner son état à une séquence de températures | `TemperatureSequence.Interpret` |
| **État** | DORMANT, STABLE, RÉVEIL, OUVERTURE ou DANGER | `DormantSequence`, `StableSequence`, `AwakeningSequence`, `OpeningSequence`, `DangerSequence` |
| **Températures constantes** | les trois températures sont identiques | `AreConstant` |
| **Positives** | chaque température est positive : la zone est active | `ArePositive` |
| **Négatives** | chaque température est négative : la zone est inactive | `AreNegative` |
| **Croissance** | chaque température est strictement plus haute que la précédente | `AreRising` |
| **Delta** | température maximale − température minimale | `DeltaOf` |
| **Seuil critique** | 10 : une croissance dont le delta le dépasse est une OUVERTURE | `CriticalThreshold` |
| **Positive** | strictement supérieure à 0 | `IsPositive` |
| **Négative** | pas positive : inférieure ou égale à 0, 0 compris | `IsNegative` |
| **Chute brutale** | la première température est positive, et la dernière est inférieure ou égale à la première moins le seuil de chute brutale, quelle que soit celle du milieu | `DropSharply` |
| **Seuil de chute brutale** | 6 | `SharpDropThreshold` |
| **STABLE par défaut** | l’état d’une séquence qu’aucune règle ne reconnaît | `IfNone(new StableSequence(…))` |
| **Compter les séquences dans chaque état** | interpréter chaque ligne du fichier de mesures, puis afficher le nombre de séquences de chaque état, dans l’ordre des noms d’états | `PortalDetector.CountSequencesInEachState` |

## Règles

| État | Règle |
|------|-------|
| DORMANT | températures constantes, négatives |
| STABLE | températures constantes, positives ; ou aucune autre règle |
| RÉVEIL | croissance dont le delta ne dépasse pas le seuil critique |
| OUVERTURE | croissance dont le delta dépasse le seuil critique |
| DANGER | chute brutale |

Les règles ne se recouvrent pas : des températures constantes ne montent ni ne chutent, et une croissance finit plus haut qu’elle ne commence.
L’ordre dans lequel on les essaie ne change donc pas l’état.

## Ce qui change depuis le jour 08

| Jour 08 | Jour 09 | Source |
|---------|---------|--------|
| **Écart total** : dernière − première mesure | **Delta** : température maximale − température minimale | énoncé |
| Seuil critique de 10, atteint : `-4, 0, 6` → OUVERTURE | seuil critique de 10, dépassé : `-4 0 6` → RÉVEIL | énoncé, confirmé par les lutins |
| **Température élevée** ≥ 6, **froide** < 6 | **positives** (> 0), **négatives** (≤ 0) | énoncé |
| **Montée** strictement croissante | **Croissance**, toujours stricte : `1 1 5` et `1 5 5` → STABLE | énoncé, Gherkin du jour 08 |
| **Chute brutale** : variation descendante d’au moins 12 | **chute brutale** : de 6 au moins entre la première et la dernière température, depuis une première positive : `6 10 0` → DANGER | énoncé |
| **Inversion brutale** : chute après une montée ou une valeur élevée constante | remplacée par la chute brutale, sans montée ni palier avant | énoncé |
| **Variation** entre deux mesures consécutives | plus utilisée | — |
| Une séquence qui ne suit aucune règle : question ouverte | **STABLE par défaut** : `4 2 0`, `8 2 10`, `6 7 6` | énoncé |
| — | **Positive** : strictement supérieure à 0, donc `0 -3 -6` → STABLE | choisi pendant le TDD |

## Gherkin

Les Gherkin du jour 08, réécrits avec ce langage commun, s’exécutent avec Reqnroll dans [tests/Features](tests/Features) : une fonctionnalité par user story, avec son besoin, puis une règle par carte bleue de l’[Example Mapping](example-mapping.md), illustrée par ses exemples et ses contre-exemples.
Les tests de [ATemperatureSequenceShould](tests/ATemperatureSequenceShould.cs) gardent les exemples de l’énoncé, regroupés par état.
La règle par défaut, nouvelle au jour 09, devient l’US6 « Classer toutes les séquences ».