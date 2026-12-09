# language: fr
Fonctionnalité: Identifier une ouverture imminente
  En tant que lutin de sécurité
  Je veux détecter une croissance rapide de température
  Afin de savoir qu’une ouverture est possible

  Règle: La croissance est stricte

    Plan du scénario: Une croissance stricte et rapide est une OUVERTURE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est OUVERTURE

      Exemples:
        | températures | cas                                      |
        | -10 0 5      | la température monte de -10 à 5          |
        | 5 10 20      | la température monte en restant positive |
        | -8 -2 5      | la température passe 0 en montant vite   |

    Plan du scénario: Une montée avec un palier ou un creux n’est pas une OUVERTURE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas OUVERTURE

      Exemples:
        | températures | cas                                                       |
        | -10 -10 0    | la température marque un palier avant de monter (jour 08) |
        | -10 -12 0    | la température creuse avant de monter (jour 08)           |

  Règle: Le delta dépasse le seuil critique

    Plan du scénario: Un delta au-dessus du seuil critique est une OUVERTURE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est OUVERTURE

      Exemples:
        | températures | cas                                      |
        | -4 0 8       | la température monte de -4 à 8           |
        | 0 5 11       | le delta dépasse juste le seuil critique |

    Plan du scénario: Un delta égal au seuil critique n’est pas une OUVERTURE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas OUVERTURE

      Exemples:
        | températures | cas                                          |
        | -4 0 6       | le delta atteint seulement le seuil critique |