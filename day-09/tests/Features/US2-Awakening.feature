# language: fr
Fonctionnalité: Détecter un réveil progressif
  En tant que lutin de surveillance
  Je veux reconnaître une croissance modérée de température
  Afin d’anticiper une activité imminente

  Règle: La croissance est stricte

    Plan du scénario: Une croissance stricte et modérée est un RÉVEIL
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est RÉVEIL

      Exemples:
        | températures | cas                                       |
        | -12 -8 -4    | la température monte de -12 à -4          |
        | -6 -3 0      | la température monte jusqu’à 0            |
        | -3 0 3       | la température passe 0 en montant         |
        | 1 3 5        | la température monte en restant positive  |
        | -4 -2 1      | la température monte de façon irrégulière |

    Plan du scénario: Une montée avec un palier n’est pas un RÉVEIL
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas RÉVEIL

      Exemples:
        | températures | cas                                             |
        | 1 1 5        | la température marque un palier avant de monter |
        | 1 5 5        | la température monte puis marque un palier      |

  Règle: Le delta ne dépasse pas le seuil critique

    Plan du scénario: Un delta égal au seuil critique reste un RÉVEIL
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est RÉVEIL

      Exemples:
        | températures | cas                                      |
        | -4 0 6       | le delta atteint juste le seuil critique |

    Plan du scénario: Un delta au-dessus du seuil critique n’est pas un RÉVEIL
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas RÉVEIL

      Exemples:
        | températures | cas                                      |
        | 0 5 11       | le delta dépasse juste le seuil critique |