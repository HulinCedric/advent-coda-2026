# language: fr
Fonctionnalité: Alerter en cas de danger
  En tant que lutin en première ligne
  Je veux être alerté lors d’une chute brutale de température
  Afin de déclencher une procédure d’urgence

  Règle: La première température est positive

    Plan du scénario: Une chute brutale depuis une température positive est un DANGER
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est DANGER

      Exemples:
        | températures | cas                            |
        | 6 0 -6       | la température chute de 6 à -6 |
        | 9 5 -1       | la température chute de 9 à -1 |
        | 7 2 -5       | la température chute de 7 à -5 |

    Plan du scénario: Une chute depuis 0 n’est pas un DANGER
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas DANGER

      Exemples:
        | températures | cas                                                |
        | 0 -3 -6      | la chute part de 0                                 |
        | 0 6 -6       | la température monte depuis 0 puis chute (jour 08) |

  Règle: La dernière température est inférieure d’au moins 6 à la première

    Plan du scénario: Une chute d’au moins 6 est un DANGER
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est DANGER

      Exemples:
        | températures | cas                                              |
        | 12 6 -2      | la température chute de 12 à -2                  |
        | 10 5 0       | la température chute de 10 à 0                   |
        | 6 3 0        | la chute atteint juste le seuil de chute brutale |

    Plan du scénario: Une chute de moins de 6 n’est pas un DANGER
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas DANGER

      Exemples:
        | températures | cas                                                 |
        | 6 3 1        | la chute reste juste sous le seuil de chute brutale |

  Règle: La température du milieu ne compte pas

    Plan du scénario: Une chute brutale après une montée est un DANGER
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est DANGER

      Exemples:
        | températures | cas                                  |
        | 6 10 0       | la température monte avant de chuter |

    Plan du scénario: Une plongée au milieu n’est pas un DANGER
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas DANGER

      Exemples:
        | températures | cas                                          |
        | 9 -20 5      | la température plonge au milieu puis remonte |