# language: fr
Fonctionnalité: Reconnaître une stabilité active
  En tant que responsable de l’atelier
  Je veux différencier une zone stable froide d’une zone stable active
  Afin de ne pas confondre sécurité et activité contrôlée

  Règle: Des températures constantes au-dessus de zéro sont STABLE

    Plan du scénario: Une zone active qui ne varie pas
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