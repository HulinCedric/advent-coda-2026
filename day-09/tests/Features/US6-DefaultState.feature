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
        | 4 2 0        | la température baisse sans chute brutale               |
        | 0 -3 -6      | la chute part d’une température négative               |
        | 8 2 10       | la température baisse puis remonte plus haut           |
        | -2 -5 -2     | la température baisse puis remonte en restant négative |
        | 1 1 5        | la température marque un palier avant de monter        |
        | 1 5 5        | la température monte puis marque un palier             |
        | 6 3 1        | la chute reste juste sous la chute brutale             |
        | 6 7 6        | une zone active oscille (jour 08)                      |
        | -12 -8 -10   | une zone froide monte puis redescend (jour 08)         |