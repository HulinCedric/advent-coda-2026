# language: fr
Fonctionnalité: Reconnaître une stabilité active
  En tant que responsable de l’atelier
  Je veux différencier une zone stable froide d’une zone stable active
  Afin de ne pas confondre sécurité et activité contrôlée

  Règle: Les températures sont constantes

    Plan du scénario: Des températures positives qui ne varient pas sont STABLE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est STABLE

      Exemples:
        | températures | cas                       |
        | 6 6 6        | la température reste à 6  |
        | 10 10 10     | la température reste à 10 |
        | 3 3 3        | la température reste à 3  |
        | 15 15 15     | la température reste à 15 |
        | 8 8 8        | la température reste à 8  |

    Plan du scénario: Des températures qui montent ne sont pas STABLE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas STABLE

      Exemples:
        | températures | cas                  |
        | 6 8 10       | la température monte |

  Règle: Les températures sont positives

    Plan du scénario: Des températures constantes juste positives sont STABLE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état est STABLE

      Exemples:
        | températures | cas                                 |
        | 1 1 1        | la température reste juste positive |

    Plan du scénario: Des températures constantes à 0 ne sont pas STABLE
      Étant donné la séquence de températures <températures>
      Quand on l’interprète
      Alors son état n’est pas STABLE

      Exemples:
        | températures | cas                      |
        | 0 0 0        | la température reste à 0 |