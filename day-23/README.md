# [Chapitre 23 - Trouver la faille](https://codadvent.fr/?day=23)

Grâce au travail de la veille, nous avons réussi à déchiffrer le contenu de la mémoire. Celle-ci contient toute la connaissance de l’`Upside Down`.

Des millions d’objets. Des entités, des événements, des connexions, des pensées. Tout ce que le Mind Flayer sait. Tout ce que Vecna a vu. Tout ce que l’Upside Down a enregistré.

Mais cette mémoire est `brute`. Non structurée. Chaotique. Comme si quelqu’un avait vidé un univers entier dans un tas d’objets.

## Un savoir trop vaste

Les lutins ont tenté d’analyser la structure.

Ils ont découvert que :

- Chaque élément est un `objet en mémoire`
- Les objets sont reliés entre eux par des `références`
- Certaines entités apparaissent des `milliers de fois`
- D’autres semblent `cachées volontairement`

Il existe des **zones aveugles**. Des objets présents en mémoire… …mais **jamais accessibles normalement**.

Comme si l’Upside Down lui-même cherchait à **cacher quelque chose**.

## Ta mission

Tu dois explorer cette `mémoire gigantesque`.

Concrètement, tu dois :

- Parcourir une **énorme collection d’objets en mémoire**
- Comprendre comment ils sont **liés entre eux**

Puis, tu dois :

- Cartographier les entités critiques : toutes les entités de type `ENTITY`
- Trouver le cœur du système : l'entité liée aux `plus d’autres entités` ?
- Identifier les faiblesses : les entités contenant `weakness: true` ?
- Trouver une potentielle `faille` et la comprendre : une entité dont le nom évoque une faille (`flaw`) ?
- Identifier ce qui peut activer cette `faille`

```json
{
  "system": "Upside Down Global Memory",
  "version": "21.0.0",
  "entities": [
    {
      "id": "UD-CORE",
      "type": "CORE",
      "name": "Upside Down Core",
      "links": [
        "VECNA",
        "MIND-FLAYER",
        "MEM-FAIL"
      ],
      "attributes": {
        "description": "Central consciousness of the Upside Down",
        "instability": 0.99
      }
    },
...
}
```

> Tu ne peux pas détruire ce monde de l’extérieur.\
> Tu dois le faire s’effondrer de l’intérieur.\
> En utilisant sa propre mémoire contre lui.

## Ressources

- [Serialization](https://en.wikipedia.org/wiki/Serialization)
- [Understanding Data Serialization and Deserialization: A Comprehensive Guide](https://algocademy.com/blog/understanding-data-serialization-and-deserialization-a-comprehensive-guide/)