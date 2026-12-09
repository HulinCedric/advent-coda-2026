# language: fr
Fonctionnalité: Détecter un réveil progressif
  En tant que lutin de surveillance
  Je veux reconnaître une croissance modérée de température
  Afin d’anticiper une activité imminente

  Règle: Une croissance dont le delta ne dépasse pas le seuil critique est un RÉVEIL

    Plan du scénario: Une zone qui se réchauffe doucement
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