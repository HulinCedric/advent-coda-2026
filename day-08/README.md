# [Chapitre 8 - Les températures fracturées](https://codadvent.fr/?day=08)

Les capteurs thermiques de l’atelier enregistrent des **variations de température impossibles**.
Ce ne sont pas des valeurs isolées, mais des **séquences**.

Les lutins remarquent une chose troublante :

- **la température brute importe peu**.
- **c’est son évolution qui semble porteuse de sens**.

## Données observées

Les capteurs remontent des séries de trois mesures successives :

```
-12, -12, -12
-12, -8, -4
-4,  0,  6
 6,  6,  6
 6,  0, -6
```

À chaque séquence correspond un **état supposé** de la zone :

| Séquence | État observé |
|----------|--------------|
| stable | DORMANT |
| en hausse | RÉVEIL |
| forte hausse | OUVERTURE |
| stable élevée | STABLE |
| inversion brutale | DANGER |

Ces états ne sont **pas confirmés**.
Ils sont **déduits**.

## Ta mission

Les lutins ne te demandent pas d’écrire un programme.

Ils te demandent de les aider à **comprendre les règles** qui relient :

- une **évolution de températures**
- à un **état de l’autre monde**

Ton rôle est de **formaliser ces règles** en utilisant une technique nommée l’`Example Mapping`.

L’Example Mapping est une technique de découverte des règles métier basée sur :

- des `exemples concrets`
- des `questions ouvertes`
- des `zones d’incertitude`

Dans ce challenge, cela signifie :

- partir des `User Stories` fournies
- identifier ce qui fait varier l’état
- regrouper les séquences par comportement
- exprimer les règles `sans coder`

Tu peux utiliser ce template [`miro`](https://miro.com/app/board/uXjVGR0bRhU=/?share_link_id=45653864671) ou faire celà en `markdown` comme tu préfères.

![Example Mapping : Températures fracturées](img/example-mapping-temperatures-fracturees.webp)

## User Story 1 — Comprendre l’état DORMANT

**En tant que** lutin analyste

**Je veux** identifier quand une zone est considérée comme dormante

**Afin de** savoir quand elle ne représente aucun danger immédiat

```gherkin
Étant donné une séquence de températures identiques
Quand aucune variation n’est observée
Alors l’état déduit est DORMANT
```

## User Story 2 — Détecter un réveil progressif

**En tant que** lutin de surveillance

**Je veux** reconnaître une montée progressive de température

**Afin d'** anticiper une activité imminente

```gherkin
Étant donné une séquence de températures strictement croissantes
Quand l’augmentation est modérée
Alors l’état déduit est RÉVEIL
```

## User Story 3 — Identifier une ouverture imminente

**En tant que** lutin de sécurité

**Je veux** détecter une hausse rapide et continue de température

**Afin de** savoir qu’une ouverture est possible

```gherkin
Étant donné une séquence de températures fortement croissantes
Quand l’écart total dépasse un seuil critique
Alors l’état déduit est OUVERTURE
```

## User Story 4 — Reconnaître une stabilité active

**En tant que** responsable de l’atelier

**Je veux** différencier une zone stable froide d’une zone stable active

**Afin de** ne pas confondre sécurité et activité contrôlée

```gherkin
Étant donné une séquence de températures élevées et constantes
Quand aucune variation n’est détectée
Alors l’état déduit est STABLE
```

## User Story 5 — Alerter en cas de danger

**En tant que** lutin en première ligne

**Je veux** être alerté lors d’une inversion brutale de température

**Afin de** déclencher une procédure d’urgence

```gherkin
Étant donné une séquence avec une variation ascendante suivie d’une chute brutale
Quand la tendance s’inverse fortement
Alors l’état déduit est DANGER
```

> Demain, tu n’observeras plus.\
> Ce sera à toi d'agir.

## Ressources

- [Qu'est-ce que l'Example Mapping par les Tontons Crafters ?](https://xtrem-tdd.netlify.app/Flavours/Practices/example-mapping)
- [Example Mapping Introduction](https://cucumber.io/blog/bdd/example-mapping-introduction/)