# [Chapitre 17 - Le signal sous la tempête](https://codadvent.fr/?day=17)

> Hier, les lutins ont compris l’impensable :\
> Le Mind Flayer n’est pas une force chaotique.\
> Il est contrôlé par une intelligence structurée… un être connu sous le nom de Vecna.

Les messages codés interceptés dans l’`Upside Down` ont révélé sa signature. Chaque anomalie répétitive, chaque séquence étrange, chaque erreur passée sous le radar n’est pas du hasard.

> Le chaos semble… **organisé**.

Les lutins ont créé un système chargé de détecter les signaux du Mind Flayer. Ce système est critique : s’il se trompe, l’entité pourrait traverser la *"frontière"*.

Il est complexe mais couvert à `100% par les tests`.

Pourtant… le Mind Flayer n'est pas toujours détectable...

## Ta mission

Les lutins te confient le cœur du système de détection.

Ton rôle :

- Comprendre le comportement du détecteur
- Vérifier la qualité réelle des tests existants
- Identifier les failles de détection
- Découvrir ce que le système **ne teste pas vraiment**

Pour cela, les lutins te disent qu'il existe une pratique appelé [Mutation Testing](https://xtrem-tdd.netlify.app/Flavours/Testing/mutation-testing) 🤔.

## Le système de détection

Voici le détecteur de signal du `Mind Flayer` :

```csharp
public bool IsMindFlayerSignal(string? signal)
{
    if (signal == null || string.IsNullOrWhiteSpace(signal))
    {
        return false;
    }

    if (!signal.StartsWith("UD-"))
    {
        return false;
    }

    string payload = signal.Substring(3);

    if (payload.Length < 6)
    {
        return false;
    }

    int energy = 0;
    bool hasAlpha = false;
    bool hasDigit = false;

    for (int i = 0; i < payload.Length; i++)
    {
        char c = payload[i];

        if (char.IsUpper(c))
        {
            hasAlpha = true;
            energy += (c - 'A' + 1);
        }
        else if (char.IsDigit(c))
        {
            hasDigit = true;
            energy += (c - '0');
        }
        else if (c == '#')
        {
            energy += 10;
        }
        else if (c == '!')
        {
            energy -= 5;
        }
        else
        {
            return false;
        }

        if (energy > 100)
        {
            return true;
        }

        if (energy < 0)
        {
            return false;
        }
    }

    if (hasAlpha && hasDigit)
    {
        return energy % 2 == 0;
    }

    if (hasDigit)
    {
        return energy > 21;
    }

    return false;
}
```

Coverage :

- 100% lignes
- 100% branches
- 100% confiance des lutins

Et pourtant…

### Code coverage

> Une métrique de couverture indiquant quelle proportion du code source (de production) est exécutée par une suite de tests, de 0 à 100%.

`Code Coverage = Lines of code executed / Total number of lines`

Ces métriques de couverture sont un `bon indicateur négatif`, mais un `mauvais indicateur positif` :

Trop peu de couverture dans ton code base (`10%` par exemple) : cela démontre que tu ne testes pas assez.

L’inverse n’est pas vrai :

- Même 100% de coverage ne garantit pas une bonne suite de tests.
- Cela mesure seulement que le code de production est traversé par les tests.
- On peut le faire sans vérifier quoi que ce soit…

> Que peut-on faire alors ?

### Mutation testing

On peut utiliser le concept de `mutation testing` pour mesurer la qualité réelle de nos tests.

> On va **tester nos tests** en introduisant des `mutants` (des fautes) dans le code de production pendant l’exécution des tests :

- Si le test échoue → c’est bien, le mutant est "tué".
- Si le test passe → il y a un problème, le mutant a "survécu".

![Stranger mutant](img/mutant.webp)

On peut introduire ces mutants :

- Manuellement (temporairement bien sûr)
- Ou via des outils qui vont calculer un **mutation score**

`Mutation Score = (Killed Mutants / Total Number of Mutants) x 100`

> Plus le pourcentage de mutants éliminés est élevé, plus tes tests sont efficaces.

À toi de jouer maintenant 😉

## Ressources

- [100% coverage is not that trivial by Mark Seemann](https://blog.ploeh.dk/2025/11/10/100-coverage-is-not-that-trivial/)
- [Mutation Testing par les Tontons Crafters](https://xtrem-tdd.netlify.app/Flavours/Testing/mutation-testing)
- [pitest (java)](https://pitest.org)
- [stryker-net](https://stryker-mutator.io/docs/stryker-net/introduction/)
- [stryker-js](https://stryker-mutator.io/docs/stryker-js/introduction/)
- [pest mutation testing (php)](https://pestphp.com/docs/mutation-testing)