# Langage commun — Le détecteur de portails

Le chapitre 9 donne les règles que le jour 08 avait dû deviner, et les lutins ont tranché les cas ambigus.
Ce fichier met à jour le [langage commun du jour 08](../day-08/example-mapping.md#langage-commun) avec ce savoir, et le relie au [code de production](src).

## Langage commun

| Terme | Définition | Code |
|-------|------------|------|
| **Séquence de températures** | 3 températures consécutives d’une zone ; une ligne du fichier de mesures | `TemperatureSequence`, `Temperatures` |
| **Interpréter** | donner son état à une séquence de températures | `TemperatureSequence.Interpret` |
| **État** | DORMANT, STABLE, RÉVEIL, OUVERTURE ou DANGER | `DormantSequence`, `StableSequence`, `AwakeningSequence`, `OpeningSequence`, `DangerSequence` |
| **Températures constantes** | les trois températures sont identiques | `AreConstant` |
| **À zéro ou en dessous** | chaque température est ≤ 0 : la zone est inactive | `AreAtOrBelowZero` |
| **Au-dessus de zéro** | chaque température est > 0 : la zone est active | `AreAboveZero` |
| **Croissance** | chaque température est strictement plus haute que la précédente | `AreRising` |
| **Delta** | température maximale − température minimale | `DeltaOf` |
| **Seuil critique** | 10 : une croissance dont le delta le dépasse est une OUVERTURE | `CriticalThreshold` |
| **Positive** | strictement supérieure à 0 | `first > 0` |
| **Chute brutale** | la première température est positive, et la dernière est inférieure ou égale à la première moins le seuil de chute brutale, quelle que soit celle du milieu | `DropSharply` |
| **Seuil de chute brutale** | 6 | `SharpDropThreshold` |
| **STABLE par défaut** | l’état d’une séquence qu’aucune règle ne reconnaît | `IfNone(new StableSequence(…))` |
| **Compter les séquences dans chaque état** | interpréter chaque ligne du fichier de mesures, puis afficher le nombre de séquences de chaque état, dans l’ordre des noms d’états | `PortalDetector.CountSequencesInEachState` |

## Règles

| État | Règle |
|------|-------|
| DORMANT | températures constantes, à zéro ou en dessous |
| STABLE | températures constantes, au-dessus de zéro ; ou aucune autre règle |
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
| **Température élevée** ≥ 6, **froide** < 6 | **au-dessus de zéro** (> 0), **à zéro ou en dessous** (≤ 0) | énoncé |
| **Montée** strictement croissante | **Croissance**, toujours stricte : `1 1 5` et `1 5 5` → STABLE | énoncé, Gherkin du jour 08 |
| **Chute brutale** : variation descendante d’au moins 12 | **chute brutale** : de 6 au moins entre la première et la dernière température, depuis une première positive : `6 10 0` → DANGER | énoncé |
| **Inversion brutale** : chute après une montée ou une valeur élevée constante | remplacée par la chute brutale, sans montée ni palier avant | énoncé |
| **Variation** entre deux mesures consécutives | plus utilisée | — |
| Une séquence qui ne suit aucune règle : question ouverte | **STABLE par défaut** : `4 2 0`, `8 2 10`, `6 7 6` | énoncé |
| — | **Positive** : strictement supérieure à 0, donc `0 -3 -6` → STABLE | choisi pendant le TDD |

## Gherkin

Les Gherkin du jour 08 réécrits avec ce langage commun.
Chaque plan du scénario correspond à un test de [ATemperatureSequenceShould](tests/ATemperatureSequenceShould.cs), avec les mêmes exemples, et le dernier scénario au test de l’exemple de [PortalDetectorShould](tests/PortalDetectorShould.cs).

```gherkin
# language: fr
Fonctionnalité: Détecter l’état des zones surveillées

  # US1 — Comprendre l’état DORMANT
  Plan du scénario: Des températures constantes à zéro ou en dessous sont DORMANT
    Étant donné la séquence de températures <températures>
    Quand on l’interprète
    Alors son état est DORMANT

    Exemples:
      | températures |
      | -12 -12 -12  |
      | 0 0 0        |
      | -5 -5 -5     |
      | -8 -8 -8     |

  # US2 — Détecter un réveil progressif
  Plan du scénario: Une croissance dont le delta ne dépasse pas le seuil critique est un RÉVEIL
    Étant donné la séquence de températures <températures>
    Quand on l’interprète
    Alors son état est RÉVEIL

    Exemples:
      | températures | delta |
      | -12 -8 -4    | 8     |
      | -6 -3 0      | 6     |
      | -3 0 3       | 6     |
      | 1 3 5        | 4     |
      | -4 -2 1      | 5     |
      | -4 0 6       | 10    |

  # US3 — Identifier une ouverture imminente
  Plan du scénario: Une croissance dont le delta dépasse le seuil critique est une OUVERTURE
    Étant donné la séquence de températures <températures>
    Quand on l’interprète
    Alors son état est OUVERTURE

    Exemples:
      | températures | delta |
      | -4 0 8       | 12    |
      | -10 0 5      | 15    |
      | 5 10 20      | 15    |
      | -8 -2 5      | 13    |
      | 0 5 11       | 11    |

  # US4 — Reconnaître une stabilité active
  Plan du scénario: Des températures constantes au-dessus de zéro sont STABLE
    Étant donné la séquence de températures <températures>
    Quand on l’interprète
    Alors son état est STABLE

    Exemples:
      | températures |
      | 6 6 6        |
      | 10 10 10     |
      | 3 3 3        |
      | 15 15 15     |
      | 8 8 8        |
      | 1 1 1        |

  # US5 — Alerter en cas de danger
  Plan du scénario: Une chute brutale depuis une première température positive est un DANGER
    Étant donné la séquence de températures <températures>
    Quand on l’interprète
    Alors son état est DANGER

    Exemples:
      | températures | chute |
      | 6 0 -6       | 12    |
      | 9 5 -1       | 10    |
      | 10 5 0       | 10    |
      | 7 2 -5       | 12    |
      | 12 6 -2      | 14    |
      | 6 10 0       | 6     |

  # Nouveau au jour 09 : l’état par défaut
  Plan du scénario: Une séquence qu’aucune règle ne reconnaît est STABLE par défaut
    Étant donné la séquence de températures <températures>
    Quand on l’interprète
    Alors son état est STABLE

    Exemples:
      | températures | pourquoi                                    |
      | 4 2 0        | chute de 4, sous le seuil de chute brutale  |
      | 0 -3 -6      | première température pas positive           |
      | 8 2 10       | ni constante, ni croissance, ni chute       |
      | -2 -5 -2     | ni constante, ni croissance, ni chute       |
      | 1 1 5        | palier, donc pas une croissance             |
      | 1 5 5        | palier, donc pas une croissance             |
      | 6 3 1        | chute de 5, sous le seuil de chute brutale  |

  # Nouveau au jour 09 : la mission
  Scénario: Compter les séquences dans chaque état
    Étant donné le fichier de mesures
      """
      -12 -12 -12
      -12 -8 -4
      -4 0 6
      6 6 6
      6 0 -6
      0 0 0
      -6 -6 -6
      -8 -4 0
      4 2 0
      -2 4 10
      """
    Quand on compte les séquences dans chaque état
    Alors le détecteur affiche
      """
      DANGER: 1
      DORMANT: 3
      OUVERTURE: 1
      RÉVEIL: 3
      STABLE: 2
      """
```