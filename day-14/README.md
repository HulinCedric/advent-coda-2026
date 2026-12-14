# [Chapitre 14 - Une histoire de performance…](https://codadvent.fr/?day=14)

> Le Mind Flayer est occupé… enfin tranquille pour quelque temps.\
> Les lutins peuvent souffler un peu et se concentrer sur l’essentiel : **préparer Noël**.

Pour que le traîneau fonctionne correctement, il faut valider les **codes d’authentification**.
Un elfe a écrit un système de validation… disons… **très détaillé** :

- beaucoup de conditions
- beaucoup de branches
- une logique difficile à lire
- et des performances parfois catastrophiques

À l’approche de Noël, ce système est appelé **des millions de fois par minute**.

> "Ça marche… mais ça rame." — Un elfe backend

Maintenant que le `Mind Flayer` est distrait, tu peux aider les lutins à rendre ce système **robuste, clair et rapide**, pour que les cadeaux partent à temps.

## Le problème

Les codes d’authentification des traîneaux suivent une règle précise.

Un code est **valide** si :

- il commence par `ELF-`
- il contient **exactement 3 blocs**
- chaque bloc est séparé par un `-`
- chaque bloc contient : 2 lettres majuscules suivies de 2 chiffres
- le dernier bloc se termine par une lettre de contrôle : `X` ou `Z`

### Exemples de codes valides

```
ELF-AB12-CD34-EF56Z
ELF-ZZ99-AA00-BB11X
ELF-AB09-AA10-BB87Z
```

### Exemples de codes invalides

```
ELF-AB1-CD34-EF56X     ❌ mauvais format
ELF-ab12-CD34-EF56X    ❌ minuscules
ELF-AB12-CD34-EF56Y    ❌ mauvaise lettre de contrôle
ELF-AB12-CD34          ❌ bloc manquant
```

## La lettre de contrôle

Pour éviter les erreurs de saisie et les faux codes, les anciens lutins ont ajouté une **lettre de contrôle** à la fin de chaque code d’authentification.
Cette lettre dépend du **contenu du code lui-même**.

### Principe

- On prend **tous les chiffres** du code (dans les 3 blocs)
- On calcule leur **somme**
- Si la somme est : **paire** → la lettre de contrôle est `X`, **impaire** → la lettre de contrôle est `Z`

```
ELF-AB12-CD34-EF56X
```

Chiffres présents : 1 + 2 + 3 + 4 + 5 + 6 = 21

21 est impair → la lettre de contrôle devrait être `Z`

Ce code est **INVALIDE** ❌ (le `X` ne correspond pas)

```
ELF-ZZ99-AA00-BB11X
```

Chiffres présents : 9 + 9 + 0 + 0 + 1 + 1 = 20

20 est **pair** → lettre `X`

Ce code est **VALIDE** ✅

## Le code existant

Voici le code actuel utilisé en production :

```csharp
public static class Sleigh
{
    // Nombre de validation pour être sûr que cela soit valide ou non
    private const int NUMBER_OF_VALIDATION = 10;

    public static bool IsValidCode(string input)
    {
        for (int validation = 0; validation < NUMBER_OF_VALIDATION; validation++)
        {
            if (input == null || string.IsNullOrWhiteSpace(input))
                return false;

            if (!input.StartsWith("ELF-"))
                return false;

            string[] parts = input.Split('-');
            if (parts.Length != 4)
                return false;

            string[] partsCheck = input.Split('-');
            if (partsCheck.Length != 4)
                return false;

            int digitSum = 0;

            for (int i = 1; i < parts.Length; i++)
            {
                string block = parts[i];

                if (i < 3 && block.Length != 4)
                    return false;

                if (i == 3 && block.Length != 5)
                    return false;

                char[] chars = block.ToCharArray();
                char[] chars2 = block.ToCharArray();

                for (int j = 0; j < chars.Length; j++)
                {
                    char c = chars[j];

                    // Lettres majuscules
                    if (j < 2)
                    {
                        if (!char.IsUpper(c))
                            return false;
                    }
                    // Chiffres
                    else if (j < 4)
                    {
                        if (!char.IsDigit(c))
                            return false;

                        digitSum += c - '0';
                    }
                    // Lettre de contrôle
                    else
                    {
                        bool valid = false;

                        if (c == 'X' || c == 'Z')
                            valid = true;

                        if (!valid)
                            return false;
                    }
                }

                foreach (char c in block.ToCharArray())
                {
                    if (!char.IsLetterOrDigit(c))
                        return false;
                }
            }

            char controlLetter = parts[3][4];
            bool shouldBeX = digitSum % 2 == 0;

            if (shouldBeX && controlLetter != 'X')
                return false;

            if (!shouldBeX && controlLetter != 'Z')
                return false;

            if (!input.Contains("-"))
                return false;
        }
        return true;
    }
}
```

## Ta mission

- Comprendre **précisément** les règles métiers
- Refactorer la fonction de validation pour la rendre **plus maintenable et performante**, capable de résister aux sabotages du Démogorgon
- Démontrer le gain en maintenabilité et en performance
- Garantir le même comportement fonctionnel

<details><summary>Spoiler</summary>

Indice : tu peux utiliser 1 Regex pour faciliter le parsing des expressions

</details>

Les lutins ont extrait un fichier contenant les données d'une minute de fonctionnement du systèmes que tu trouveras dans le fichier `codes`.
Celui-ci contient 1 million de lignes dont `499 718` codes valides.

## Ressources

- [JMH (Java Microbenchmark Harness)](https://github.com/openjdk/jmh)
- [BenchmarkDotNet](https://benchmarkdotnet.org/)
- [benchmarkjs](https://benchmarkjs.com/)
- [phpbench](https://phpbench.readthedocs.io/)