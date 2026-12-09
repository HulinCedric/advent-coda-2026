# language: fr
Fonctionnalité: Classer toutes les séquences
  En tant que lutin analyste
  Je veux que chaque séquence reçoive un état
  Afin que le comptage couvre toutes les zones surveillées

  Règle: Une séquence qu’aucune règle ne reconnaît est STABLE par défaut

    Plan du scénario: Une séquence qu’aucune règle ne décrit est STABLE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est STABLE

      Exemples:
        | températures | cas                                                    |
        | 8 2 10       | la température baisse puis remonte plus haut           |
        | -2 -5 -2     | la température baisse puis remonte en restant négative |
        | 6 7 6        | une zone active oscille (jour 08)                      |

    Plan du scénario: Une séquence qu’une autre règle reconnaît n’est pas STABLE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas STABLE

      Exemples:
        | températures | cas                                   |
        | -12 -8 -4    | une autre règle reconnaît la séquence |