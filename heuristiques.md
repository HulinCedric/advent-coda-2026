# Heuristiques tirées de l'Avent Coda 2026

Une heuristique, ici, est une question à se poser devant un exercice. La réponse dépend du contexte et oriente vers une approche plutôt qu'une autre : ce n'est pas une règle à appliquer partout.

Chaque jour cité renvoie à sa fiche dans [Ce que je retiens de l'Avent Coda 2026](a-retenir.md).

## Est-ce que je sais ce que le code doit faire ?

| Réponse | Approche | Exemple |
|---|---|---|
| Oui | Example-guided development (TDD, BDD…) : des exemples du comportement attendu guident le code | [Jour 04](a-retenir.md#jour-04) : les règles et les 10 000 sons attendus étaient fournis |
| Pas vraiment | Exploratoire : je pose des questions au code, je les rassemble, puis je les pose aux personnes qui peuvent y répondre | [Jour 14](a-retenir.md#jour-14) : le code acceptait des lettres comme `É`. Était-ce voulu ? |

Pour explorer, je peux écrire des tests qui décrivent ce que fait le code aujourd'hui, ou utiliser du property-based testing.

Le code dit ce qu'il fait, pas ce qu'il devrait faire. Une fois la réponse connue, elle devient un exemple, et je repasse à la première ligne.

## Cette suite de tests est-elle honnête ?

| Contexte | Approche |
|---|---|
| J'arrive dans une équipe et je découvre ses tests | Un outil de mutation testing, pour un premier avis rapide |
| Je commence à travailler sur une partie de ce code | Des mutations à la main sur cette partie, en me faisant l'avocat du diable |
| L'équipe a écrit ces tests et connaît leur honnêteté | Rien de plus, ce n'est pas forcément utile |

Se faire [l'avocat du diable](https://blog.ploeh.dk/2019/10/07/devils-advocate/), selon Mark Seemann, c'est suivre les tests à la lettre en introduisant exprès un défaut. Si tout reste vert, il manque un cas. Il faut pour cela bien comprendre le métier.

Au [jour 17](a-retenir.md#jour-17), Stryker est monté à 100 %. Compter le `!` comme un chiffre ne faisait pourtant échouer aucun test : l'outil modifie le code sans connaître les règles.

## Modifier le code, ou écrire à côté ?

**La question :** ai-je besoin que l'ancienne et la nouvelle version existent en même temps ?

| Réponse | Approche | Exemple |
|---|---|---|
| Non | Modifier sur place, par petits pas | [Jour 11](a-retenir.md#jour-11) : le rover, transformé peu à peu |
| Oui, le temps de la transition | Écrire à côté, puis supprimer l'ancienne version | [Jour 18](a-retenir.md#jour-18) : le passage des exceptions à `Either` |
| Oui, pour les comparer | Écrire à côté et tout garder, avec les mêmes tests | [Jour 14](a-retenir.md#jour-14) : la validation des codes, trois versions mesurées |

## Extraire un type, ou rester à plat ?

**La question :** ce cas a-t-il un comportement à lui, ou est-ce que je transforme seulement une donnée ?

| Réponse | Approche | Exemple |
|---|---|---|
| Je transforme une donnée | Rester à plat, avec des fonctions qui s'enchaînent | [Jour 16](a-retenir.md#jour-16) : un message en morse découpé en lignes, en mots, puis en lettres |
| Le cas a ses propres règles | Extraire un type qui les garde pour lui | [Jour 22](a-retenir.md#jour-22) : chaque opération sait se lire et se calculer |

Un type qui ne fait que donner un nom est souvent de trop : au [jour 17](a-retenir.md#jour-17), j'ai écarté une version qui en avait trop.