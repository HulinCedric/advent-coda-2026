# [Chapitre 18 - Une brèche dans la réalité](https://codadvent.fr/?day=18)

Depuis quelques jours, les lutins ont remarqué un phénomène inquiétant.

À chaque fois qu’un programme **plante**, à chaque fois qu’une **exception** est levée…

… quelque chose **regarde**.

Les scientifiques du pôle Nord ont fini par comprendre : les créatures de l’`Upside Down` ne passent pas par le réseau, elles passent par les **failles logiques**.

Une exception, c’est une rupture dans le flot normal du code. Un moment où le programme *ne sait plus quoi faire*...

Et c’est **exactement là** qu’elles s’infiltrent.

> Les exceptions sont des fissures dans la réalité.\
> Et l’Upside Down exploite la moindre fissure.

Santa donne alors un ordre radical :

> Plus aucune exception ne doit traverser le système.\
> Chaque échec doit être prévu, déclaré, manipulable.

On ne subit plus les erreurs. On les **modélise**.

## Un système critique

Le système de préparation des cadeaux fonctionne ainsi :

```text
IdentifyGift -> FindManufacturedGift -> PickUpGift
```

Mais aujourd’hui, certaines étapes peuvent :

- lancer des exceptions
- retourner `null`
- ou faire planter tout le pipeline

Chaque crash est une **porte ouverte** pour ces créatures...

## Ta mission

Refactorer le système pour :

> Ne plus jamais utiliser d’exceptions pour gérer les échecs.

Chaque étape doit :

- rendre ses échecs **explicites**
- permettre un traitement **linéaire**
- ne jamais interrompre brutalement le flux

```typescript
loadGiftsInSleigh(...children: Child[]): Sleigh {
    const sleigh = new Sleigh();

    children.forEach((child) => {
        const gift = this.wishList.identifyGift(child);
        if (!gift) {
            throw new Error("Missing gift: Child wasn't nice this year!");
        }

        const manufacturedGift = this.factory.findManufacturedGift(gift);
        if (!manufacturedGift) {
            throw new Error("Missing gift: Gift wasn't manufactured!");
        }

        const finalGift = this.inventory.pickUpGift(manufacturedGift.barCode);
        if (!finalGift) {
            throw new Error("Missing gift: The gift has probably been misplaced by the elves!");
        }

        sleigh.set(child, `Gift: ${finalGift.name} has been loaded!`);
    });

    return sleigh;
}
```

## Ressources

- [How to avoid Exceptions](https://xtrem-tdd.netlify.app/Flavours/Design/avoid-exceptions)
- [Monads by Example](https://xtrem-tdd.netlify.app/Flavours/Design/monads)
- [Exercise original par Guillaume Faas](https://github.com/advent-of-craft/2024/blob/main/docs/day15/challenge.md)