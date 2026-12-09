# language: fr
Fonctionnalité: Alerter en cas de danger
  En tant que lutin en première ligne
  Je veux être alerté lors d’une chute brutale de température
  Afin de déclencher une procédure d’urgence

  Règle: Une chute brutale depuis une première température positive est un DANGER

    Plan du scénario: Une zone active qui se refroidit brutalement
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