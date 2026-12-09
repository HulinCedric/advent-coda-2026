# language: fr
Fonctionnalité: Classer toutes les séquences
  En tant que lutin analyste
  Je veux que chaque séquence reçoive un état
  Afin que le comptage couvre toutes les zones surveillées

  # 🟥 Question : STABLE signifie « zone active mais constante ». Une séquence ni active ni constante, comme -2 -5 -2, doit-elle vraiment être STABLE ?

  Règle: Une séquence qu’aucune règle ne reconnaît est STABLE par défaut

    Plan du scénario: Une zone qu’aucune règle ne décrit
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est STABLE

      Exemples:
        | températures | pourquoi                                   |
        | 4 2 0        | chute de 4, sous le seuil de chute brutale |
        | 0 -3 -6      | première température pas positive          |
        | 8 2 10       | ni constante, ni croissance, ni chute      |
        | -2 -5 -2     | ni constante, ni croissance, ni chute      |
        | 1 1 5        | palier, donc pas une croissance            |
        | 1 5 5        | palier, donc pas une croissance            |
        | 6 3 1        | chute de 5, sous le seuil de chute brutale |