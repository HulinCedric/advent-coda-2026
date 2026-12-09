# language: fr
Fonctionnalité: Comprendre l’état DORMANT
  En tant que lutin analyste
  Je veux identifier quand une zone est considérée comme dormante
  Afin de savoir quand elle ne représente aucun danger immédiat

  Règle: Des températures constantes à zéro ou en dessous sont DORMANT

    Plan du scénario: Une zone inactive qui ne varie pas
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est DORMANT

      Exemples:
        | températures |
        | -12 -12 -12  |
        | 0 0 0        |
        | -5 -5 -5     |
        | -8 -8 -8     |