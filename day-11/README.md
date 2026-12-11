# [Chapitre 11 - Wall-U](https://codadvent.fr/?day=11)

Les lutins mettent enfin un nom sur ce qui infiltre leurs systèmes.

Le `Mind Flayer` n’est pas une créature physique comme le Démogorgon.

C’est une **entité de contrôle**, née de l’`Upside Down`.

Il n’attaque pas frontalement.
Il :

- s’infiltre dans les **états persistants**
- exploite les **effets de bord**
- adore les systèmes qui **se souviennent**
- manipule les logiciels qui mélangent **action et observation**

> Tout ce qui garde une mémoire peut être influencé.\
> Plus un programme est complexe, implicite, mutable… plus le Mind Flayer y trouve prise.

## Le rover d’exploration

Pour observer l’`Upside Down` sans exposer l’atelier, les lutins ont envoyé **un rover** à travers une brèche stabilisée.

Le rover se déplace sur une **grille infinie** et reçoit une suite de commandes.

### Commandes disponibles

| Commande | Effet |
|----------|-------|
| `L` | Tourner à gauche |
| `R` | Tourner à droite |
| `M` | Avancer d’une case |
| `B` | Reculer d’une case |
| `S` | Scanner la zone |
| `T` | Téléporter le rover à l’origine `(0,0)` |
| `X` | Exécuter une routine interne |

## Symptôme observé

Le comportement du rover devient **non déterministe**.

> Les mêmes commandes donnent parfois des résultats différents.

Certains tests échouent "aléatoirement".
D’autres passent… jusqu’à ce qu’on en ajoute un nouveau.

Le Mind Flayer est à l’œuvre.

## Ta mission

Avant toute chose, tu dois **comprendre d’où peut venir le problème**.

Observe attentivement le code et les tests :

- certaines actions semblent influencer des opérations qui devraient être neutres
- des lectures modifient parfois ce qui sera observé plus tard
- l’ordre d’exécution a un impact inattendu sur le résultat

Une fois l’origine du problème identifiée, ta mission est de **refactorer le code afin de le “purifier”** :

- Rendre le comportement du rover : prévisible, reproductible
- Faire en sorte que : `même état initial + mêmes commandes ⇒ même résultat`

> Quand plus aucune lecture n’influence le futur, le Mind Flayer n’a plus rien à manipuler.

```ts
export class Rover {
    x = 0;
    y = 0;
    direction: string = "N";

    execute(commands: string) {
        let lastResult: string | null = null;

        for (const command of commands) {
            if (command === "L") lastResult = this.turnLeft();
            if (command === "R") lastResult = this.turnRight();
            if (command === "M") lastResult = this.moveForward();
            if (command === "B") lastResult = this.moveBackward();
            if (command === "S") lastResult = this.scan();
            if (command === "T") lastResult = this.teleport();
        }

        return {
            position: this.getPosition(),
            direction: this.direction,
            lastScan: lastResult,
        };
    }

    turnLeft(): string {
        const order: string[] = ["N", "W", "S", "E"];
        this.direction = order[(order.indexOf(this.direction) + 1) % 4];
        return this.scan();
    }

    turnRight(): string {
        const order: string[] = ["N", "E", "S", "W"];
        this.direction = order[(order.indexOf(this.direction) + 1) % 4];
        return this.scan();
    }

    moveForward(): string {
        if (this.direction === "N") this.y++;
        if (this.direction === "S") this.y--;
        if (this.direction === "E") this.x++;
        if (this.direction === "W") this.x--;
        return this.scan();
    }

    moveBackward(): string {
        if (this.direction === "N") this.y--;
        if (this.direction === "S") this.y++;
        if (this.direction === "E") this.x--;
        if (this.direction === "W") this.x++;
        return this.scan();
    }

    scan(): string {
        if ((this.x + this.y) % 4 !== 0) {
            return "DANGER";
        } else {
            return "SAFE";
        }
    }

    teleport(): string {
        this.x = 0;
        this.y = 0;
        return this.scan();
    }

    getPosition() {
        if (!(this.x === 0 && this.y === 0) && (this.x + this.y) % 4 === 0) {
            this.x++;
        }
        return {x: this.x, y: this.y};
    }
}
```

## Ressources

- [Pure Function](https://en.wikipedia.org/wiki/Pure_function)
- [Bertrand Meyer — Command-Query Separation](https://en.wikipedia.org/wiki/Command%E2%80%93query_separation)
- [Martin Fowler — *Command Query Responsibility Segregation](https://martinfowler.com/bliki/CommandQuerySeparation.html)
- [Command Query Separation (CQS): A Guide to Better Software Design](https://dev.to/wallacefreitas/command-query-separation-cqs-a-guide-to-better-software-design-2jab)