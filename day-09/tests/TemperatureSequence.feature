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