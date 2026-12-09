# language: fr
Fonctionnalité: Identifier une ouverture imminente
  En tant que lutin de sécurité
  Je veux détecter une croissance rapide de température
  Afin de savoir qu’une ouverture est possible

  Règle: Une croissance dont le delta dépasse le seuil critique est une OUVERTURE

    Plan du scénario: Une zone qui se réchauffe vite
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