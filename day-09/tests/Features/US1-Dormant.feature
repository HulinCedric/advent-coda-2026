# language: fr
Fonctionnalité: Comprendre l’état DORMANT
  En tant que lutin analyste
  Je veux identifier quand une zone est considérée comme dormante
  Afin de savoir quand elle ne représente aucun danger immédiat

  Règle: Les températures sont constantes

    Plan du scénario: Des températures négatives qui ne varient pas sont DORMANT
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est DORMANT

      Exemples:
        | températures | cas                        |
        | -12 -12 -12  | la température reste à -12 |
        | -5 -5 -5     | la température reste à -5  |
        | -8 -8 -8     | la température reste à -8  |

    Plan du scénario: Des températures qui varient ne sont pas DORMANT
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas DORMANT

      Exemples:
        | températures | cas                  |
        | -12 -8 -4    | la température monte |

  Règle: Les températures sont négatives, 0 compris

    Plan du scénario: Des températures constantes à 0 ou en dessous sont DORMANT
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est DORMANT

      Exemples:
        | températures | cas                      |
        | 0 0 0        | la température reste à 0 |

    Plan du scénario: Des températures constantes et positives ne sont pas DORMANT
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas DORMANT

      Exemples:
        | températures | cas                                 |
        | 1 1 1        | la température reste juste positive |