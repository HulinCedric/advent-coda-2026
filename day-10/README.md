# [Chapitre 10 - La traque](https://codadvent.fr/?day=10)

`06:21` : Salle de contrôle, Pôle Nord

Les scientifiques lutins ont désormais compris comment **reconnaître une ouverture de portail**.

Ils ont tenté d’analyser les journaux avec leurs outils habituels. Cela n’a pas duré longtemps...

> À chaque fois qu’on lance un programme complexe… les mesures se dégradent.\
> Les processus se figent. Les résultats divergent.\
> L’Upside Down réagit.

Les portails perturbent plus que l’espace.

Ils perturbent : la mémoire, les processus persistants, les interpréteurs et tout ce qui **maintient un état interne**

Les scripts, les applications, les langages de haut niveau deviennent **instables** :

- exécutions non déterministes
- résultats incohérents
- blocages inexpliqués

> Plus un outil garde de contexte, plus l’Upside Down s’y accroche.

### Ce qui reste fiable

Une chose seulement continue de fonctionner **sans dérive** : les `commandes Unix` simples comme `grep`, `cut`, `sort`, `uniq`, `wc`, `head`, `tail`.

Pourquoi ?

- elles sont **stateless**
- elles lisent → transforment → écrivent → disparaissent
- aucune mémoire persistante
- aucun processus long
- aucun effet de bord exploitable

> Des outils "anciens".\
> Insensibles aux distorsions.

## Ta mission (sous contrainte)

Tu dois aider les lutins à **localiser**, **quantifier** et **comprendre** les portails sans jamais donner prise à l’`Upside Down`.

> Aucun programme.\
> Aucun script.\
> Aucun outil complexe.\
> Juste des commandes Unix !!!

Mets-leur à disposition les commandes permettant de :

- **Identifier** les ouvertures de portail (`DANGER`)
- **Localiser** les zones impactées : même une zone touchée une seule fois est une menace potentielle
- **Mesurer** l’ampleur : quantifier précisément le phénomène en comptant le nombre total d’ouvertures et leur répartition par zone
- **Comprendre** la chronologie : malgré les distorsions temporelles, identifier la première et la dernière apparition d’un portail ainsi que les zones les plus instables dans le temps

## Journaux de surveillance

Les capteurs écrivent continuellement dans des fichiers de log.

Chaque ligne est une observation brute, non filtrée.

```text
2024-12-08T06:42:01Z ZONE-A STABLE
2024-12-08T06:42:02Z ZONE-B ACTIF
2024-12-08T06:42:03Z ZONE-C DANGER
2024-12-08T06:42:04Z ZONE-A STABLE
2024-12-08T06:42:05Z ZONE-D ACTIF
2024-12-08T06:42:06Z ZONE-B DANGER
```

> Les portails ne sont pas isolés.\
> Ils communiquent.\
> Et ils savent qu’on les observe.