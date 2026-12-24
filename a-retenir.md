# Ce que je retiens de l'Avent Coda 2026

Une fiche par jour : les thèmes abordés, la démarche suivie et ce que j'en garde.

Sur `main`, chaque jour tient en un ou deux commits. Le lien « Étapes » mène à tout le cheminement.

Les questions qui aident à choisir une approche sont rassemblées dans [Heuristiques tirées de l'Avent Coda 2026](heuristiques.md).

## Retrouver un jour par thème

| Thème | Jours |
|---|---|
| `#bdd` | [09](#jour-09) |
| `#collaboration` | [08](#jour-08) |
| `#débogage` | [00](#jour-00), [07](#jour-07) |
| `#design` | [00](#jour-00), [05](#jour-05), [09](#jour-09), [11](#jour-11), [17](#jour-17), [18](#jour-18), [22](#jour-22) |
| `#devops` | [03](#jour-03), [13](#jour-13) |
| `#docker` | [03](#jour-03), [13](#jour-13), [24](#jour-24) |
| `#données` | [10](#jour-10), [23](#jour-23) |
| `#encodage` | [01](#jour-01), [16](#jour-16), [20](#jour-20) |
| `#éthique` | [15](#jour-15) |
| `#example-mapping` | [08](#jour-08) |
| `#fonctionnel` | [02](#jour-02), [06](#jour-06), [10](#jour-10), [11](#jour-11), [16](#jour-16), [17](#jour-17), [18](#jour-18), [22](#jour-22) |
| `#gestion-erreurs` | [06](#jour-06), [18](#jour-18) |
| `#git` | [19](#jour-19) |
| `#langage-métier` | [08](#jour-08), [09](#jour-09) |
| `#mutation-testing` | [17](#jour-17) |
| `#nommage` | [02](#jour-02) |
| `#parsing` | [01](#jour-01), [06](#jour-06), [16](#jour-16), [22](#jour-22) |
| `#performance` | [14](#jour-14), [23](#jour-23) |
| `#refactoring` | [00](#jour-00), [02](#jour-02), [11](#jour-11), [14](#jour-14), [17](#jour-17), [18](#jour-18) |
| `#sécurité` | [21](#jour-21) |
| `#simplicité` | [04](#jour-04), [24](#jour-24) |
| `#sql` | [05](#jour-05) |
| `#tdd` | [04](#jour-04), [09](#jour-09), [10](#jour-10), [16](#jour-16), [20](#jour-20), [22](#jour-22), [23](#jour-23) |
| `#tests` | [00](#jour-00), [01](#jour-01), [03](#jour-03), [05](#jour-05), [06](#jour-06), [07](#jour-07), [14](#jour-14), [17](#jour-17), [18](#jour-18) |
| `#web` | [12](#jour-12), [15](#jour-15), [21](#jour-21) |

## Les fiches

### Jour 00

**Avant que tout commence** · `#débogage` `#tests` `#refactoring` `#design`

**Le défi :** trouver pourquoi deux chaussettes identiques ne forment pas une paire.

**La démarche :** écrire un test par règle métier, sans déboguer le code. Une fois toutes les règles vérifiées, il ne restait qu'un endroit possible pour le bug.

**À retenir :**
- Tester chaque règle séparément localise un bug sans avoir à lire tout le code.
- Des tests nommés comme des phrases servent aussi de documentation.
- Une classe par règle se justifie quand chaque règle a son propre poids.

[Énoncé](day-00/README.md) · [Code](day-00/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day00)

### Jour 01

**Le message sous la surface** · `#tests` `#encodage` `#parsing`

**Le défi :** décoder un message écrit en binaire.

**La démarche :** commencer par un caractère, puis une suite, puis le vrai message, dont le résultat est approuvé avec Verify.

**À retenir :**
- Séparer la lecture du décodage : une entrée mal formée échoue dès le départ.
- Un snapshot approuvé suffit pour vérifier un long résultat.
- Les petits tests du début peuvent disparaître quand un test plus large les remplace.

[Énoncé](day-01/README.md) · [Code](day-01/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day01)

### Jour 02

**Le registre corrompu** · `#nommage` `#refactoring` `#fonctionnel`

**Le défi :** redonner du sens à un code illisible, sans changer ce qu'il fait.

**La démarche :** renommer par petites étapes avec les tests au vert, puis faire apparaître les concepts cachés derrière les caractères.

**À retenir :**
- Renommer est déjà un refactoring : le métier devient visible avant même de toucher à la structure.
- Nommer une valeur magique évite d'avoir à écrire un commentaire.
- Avec `Option` et `Traverse`, la règle « tout est valide, ou rien » s'écrit en une ligne.

[Énoncé](day-02/README.md) · [Code](day-02/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day02)

### Jour 03

**Une histoire de sauvegarde** · `#devops` `#docker` `#tests`

**Le défi :** lancer une sauvegarde tous les jours à 6 h UTC.

**La démarche :** tester le vrai cron sur un vrai serveur Linux, dans un conteneur dont l'horloge est réglée juste avant 6 h.

**À retenir :**
- Une planification se teste pour de vrai : relire la ligne cron ne prouve pas qu'elle se déclenche.
- Le fuseau horaire doit être explicite. Toutes les versions de cron ne comprennent pas `CRON_TZ`.
- Livrer un script d'installation est plus sûr que décrire une procédure.

[Énoncé](day-03/README.md) · [Script](day-03/install-backup.sh) · [Tests](day-03/tests) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/pull/4/commits) · [Suite](https://github.com/HulinCedric/advent-coda-2026/pull/5/commits)

### Jour 04

**Un rythme instable** · `#tdd` `#simplicité`

**Le défi :** produire le son de 10 000 clochettes selon trois règles.

**La démarche :** garder en boucle externe l'enregistrement complet, et ajouter les règles une par une en boucle interne.

**À retenir :**
- La double boucle donne à la fois un objectif global et des petits pas.
- Des règles aussi simples ne méritent pas une interface et une classe chacune.
- Vérifier aussi les cas où la règle ne s'applique pas.

[Énoncé](day-04/README.md) · [Code](day-04/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day04)

### Jour 05

**Un classement sous influence** · `#sql` `#tests` `#design`

**Le défi :** classer les trois meilleurs elfes de chaque atelier avec une requête SQL.

**La démarche :** faire évoluer la requête par étapes, testée directement sur la base fournie, puis l'isoler derrière un port.

**À retenir :**
- Une requête SQL se teste comme du code, sur une vraie base.
- `rank()` peut renvoyer plus de trois elfes en cas d'égalité ; `row_number()` en garde exactement trois.
- Regrouper par identifiant, jamais par nom.

[Énoncé](day-05/README.md) · [Code](day-05/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day05)

### Jour 06

**Un système trop fragile…** · `#gestion-erreurs` `#fonctionnel` `#parsing` `#tests`

**Le défi :** calculer une moyenne malgré des lignes corrompues, et signaler ces lignes.

**La démarche :** faire renvoyer une `Option` à la lecture, puis construire un rapport qui sépare les valeurs valides des lignes à réparer.

**À retenir :**
- Une donnée invalide est un cas normal à modéliser, pas un accident.
- Signaler le numéro et le contenu de la ligne permet de la réparer.
- `Math.Pow` calcule en virgule flottante : sur de grands nombres, le résultat n'est plus exact.

[Énoncé](day-06/README.md) · [Code](day-06/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day06)

### Jour 07

**Une disparition ?** · `#débogage` `#tests`

**Le défi :** comprendre pourquoi un lutin semble s'être déconnecté avant de s'être connecté.

**La démarche :** écrire un test sur l'ordre des événements, puis donner une seule horloge à tout le code.

**À retenir :**
- Mélanger heure locale et heure UTC suffit à casser une chronologie.
- Injecter l'horloge avec `TimeProvider` rend le temps testable.
- Un test sur les dates peut passer sur une machine et rater le bug sur une autre : il faut fixer le fuseau.

[Énoncé](day-07/README.md) · [Code](day-07/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day07)

### Jour 08

**Les températures fracturées** · `#example-mapping` `#collaboration` `#langage-métier`

**Le défi :** trouver les règles qui relient une suite de températures à l'état d'une zone, sans écrire de code.

**La démarche :** partir des exemples connus, écrire une règle à la fois, puis chercher les exemples qui la délimitent.

**À retenir :**
- Un exemple juste sous le seuil (`-9, -5, 0`) en apprend plus sur une règle qu'un exemple évident.
- Une hypothèse n'est pas une règle : mieux vaut la noter comme question ouverte que la laisser passer pour un fait.
- Mettre un nom sur les choses, comme « montée » ou « seuil critique », raccourcit toutes les règles.

[Énoncé](day-08/README.md) · [Résultat](day-08/example-mapping.md) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day08)

### Jour 09

**Le détecteur de portails** · `#tdd` `#bdd` `#langage-métier` `#design`

**Le défi :** transformer les règles du jour 8 en programme.

**La démarche :** écrire les tests état par état, puis rapprocher le code, les scénarios Gherkin et le glossaire jusqu'à parler la même langue.

**À retenir :**
- Quand un exemple contredit la règle écrite, il faut poser la question. Ici, c'est l'énoncé qui a été corrigé.
- Coder fait ressortir les cas que l'atelier d'exemples avait laissés ouverts.
- Chaque type de séquence sait se reconnaître lui-même : ajouter un état ne bouscule pas les autres.

[Énoncé](day-09/README.md) · [Code](day-09/src) · [Glossaire](day-09/ubiquitous-language.md) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day09)

### Jour 10

**La traque** · `#tdd` `#fonctionnel` `#données`

**Le défi :** analyser un journal de surveillance. L'énoncé demandait des commandes Unix ; j'ai choisi des fonctions pures en C#.

**La démarche :** avancer une question à la fois, d'abord avec une réponse en dur, puis avec un second exemple qui oblige à écrire le vrai code.

**À retenir :**
- Un enchaînement de commandes Unix et une chaîne LINQ racontent la même chose : filtrer, regrouper, compter.
- Commencer par une réponse en dur évite d'écrire plus de code que nécessaire.
- L'ordre des lignes n'est pas l'ordre du temps : il faut comparer les dates.

[Énoncé](day-10/README.md) · [Code](day-10/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day10)

### Jour 11

**Wall-U** · `#refactoring` `#fonctionnel` `#design`

**Le défi :** rendre un rover prévisible, alors que le lire suffisait à le faire bouger.

**La démarche :** corriger la lecture avec un test, puis avancer par petits refactorings jusqu'à un rover immuable.

**À retenir :**
- Une lecture ne doit jamais modifier l'état.
- Avec un objet immuable, le même départ et les mêmes commandes donnent toujours le même résultat.
- Une hiérarchie fermée de commandes et de directions remplace les `switch` dispersés.

[Énoncé](day-11/README.md) · [Code](day-11/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day11)

### Jour 12

**404 : Mind Flayer not found** · `#web`

**Le défi :** créer une page 404 qui occupe le Mind Flayer sans rien lui apprendre.

**La démarche :** construire un Web Component autonome : un petit rover à piloter, dans une page qui ne contient aucun lien.

**À retenir :**
- Un Web Component fonctionne sans framework, avec les standards du navigateur.
- Le Shadow DOM fermé isole le composant du reste de la page.
- Une page d'erreur ne doit rien révéler, pas même l'adresse demandée.

[Énoncé](day-12/README.md) · [Page](day-12/404.html) · [Composant](day-12/lost-rover.js) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day12)

### Jour 13

**The Upside Rover** · `#docker` `#devops`

**Le défi :** livrer le rover dans l'image Docker la plus légère possible.

**La démarche :** essayer plusieurs images de base, puis regrouper l'application en un seul fichier exécuté sur une image distroless.

**À retenir :**
- Compiler dans une première étape et ne livrer que le résultat allège l'image.
- Une image distroless n'a ni shell ni gestionnaire de paquets : il y a moins à attaquer.
- La plus petite image n'est pas forcément la meilleure : j'ai préféré une base propre à une solution trop bricolée.

[Énoncé](day-13/README.md) · [Dockerfile](day-13/Dockerfile) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day13)

### Jour 14

**Une histoire de performance…** · `#performance` `#refactoring` `#tests`

**Le défi :** rendre la validation des codes du traîneau plus lisible et plus rapide, sans changer son comportement.

**La démarche :** garder l'original, écrire deux versions à côté, et les soumettre toutes aux mêmes tests et au même benchmark.

**À retenir :**
- Un contrat de tests commun prouve que plusieurs versions se comportent pareil.
- Mesurer d'abord : de 1 250 ms à 200 ms avec une regex, puis à 14 ms sans allocation avec `ReadOnlySpan`.
- Préciser les règles révèle des cas oubliés, comme les lettres accentuées ou les caractères invisibles.

[Énoncé](day-14/README.md) · [Code](day-14/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day14)

### Jour 15

**Un service trop généreux…** · `#web` `#éthique`

**Le défi :** dégrader volontairement un service gratuit pour vendre une version Premium.

**La démarche :** ajouter un procédé trompeur par commit, puis en dresser la liste.

**À retenir :**
- Construire ces procédés soi-même apprend à les reconnaître : fausse urgence, culpabilisation, case déjà cochée…
- Le Premium n'améliore rien : c'est la version gratuite qu'on abîme.
- Chaque étape paraît anodine. C'est leur accumulation qui rend le service pénible.

[Énoncé](day-15/README.md) · [Compte rendu](day-15/compte-rendu.md) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day15)

### Jour 16

**Les signaux de l’Upside Down** · `#tdd` `#encodage` `#parsing` `#fonctionnel`

**Le défi :** décoder un message en morse de l'Upside Down.

**La démarche :** découper le message en lignes, en mots puis en lettres, avec un test pour chaque niveau.

**À retenir :**
- Suivre la structure des données donne naturellement la structure du code.
- Une chaîne de petites fonctions bien nommées se lit comme l'énoncé.
- Un alphabet est une donnée : une table est plus claire qu'un long `switch`.

[Énoncé](day-16/README.md) · [Code](day-16/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day16)

### Jour 17

**Le signal sous la tempête** · `#mutation-testing` `#tests` `#refactoring` `#design` `#fonctionnel`

**Le défi :** évaluer les tests d'un détecteur couvert à 100 %, qui laisse pourtant passer des signaux.

**La démarche :** introduire des erreurs dans le code, avec Stryker puis à la main, et ajouter un test pour chaque erreur que personne ne remarque. Refactorer ensuite, protégé par ces tests.

**À retenir :**
- La couverture dit quel code est exécuté, pas s'il est vérifié.
- Un outil ne trouve pas tout : des erreurs introduites à la main ont survécu alors que Stryker était satisfait.
- Chercher ces erreurs a révélé de vrais défauts : le détecteur acceptait des lettres et des chiffres non prévus, comme `É`.

[Énoncé](day-17/README.md) · [Code](day-17/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day17)

### Jour 18

**Une brèche dans la réalité** · `#gestion-erreurs` `#refactoring` `#fonctionnel` `#design` `#tests`

**Le défi :** charger les cadeaux dans le traîneau sans utiliser d'exceptions pour signaler les échecs.

**La démarche :** faire renvoyer un `Either` à chaque étape, une dépendance à la fois, en gardant les tests au vert.

**À retenir :**
- Avec `Either`, la signature annonce que l'opération peut échouer : l'appelant ne peut plus l'ignorer.
- Les étapes s'enchaînent en ligne droite, et la première erreur arrête la suite.
- Avant de refactorer, vérifier que les tests couvrent vraiment le comportement : aucun ne chargeait plusieurs enfants à la fois.

[Énoncé](day-18/README.md) · [Code](day-18/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day18)

### Jour 19

**Une ligne du temps corrompue...** · `#git`

**Le défi :** reconstruire le changelog d'un projet à partir de son seul historique Git.

**La démarche :** partir de la configuration par défaut de git-cliff, puis changer un réglage par commit en régénérant le résultat.

**À retenir :**
- Des messages de commit réguliers deviennent une documentation qu'on peut générer.
- Les dates d'un historique peuvent être fausses : l'ordre fiable est celui du graphe Git.
- Choisir l'outil selon le besoin : générer un changelog n'est pas publier une version.

[Énoncé](day-19/README.md) · [Changelog](day-19/CHANGELOG.md) · [Compte rendu](day-19/compte-rendu.md) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day19)

### Jour 20

**La Panthère des Neiges** · `#tdd` `#encodage`

**Le défi :** recréer le décodeur d'un message caché dans une image.

**La démarche :** partir de l'encodeur existant et avancer par cas : message vide, une lettre, plusieurs, puis la vraie image.

**À retenir :**
- Un message peut se cacher dans le bit le plus faible de chaque couleur sans que l'œil le voie.
- L'encodeur sert de spécification : le décodeur doit lire exactement dans le même ordre.
- Un test qui passe du premier coup doit être mis à l'épreuve, en cassant le code un instant.

[Énoncé](day-20/README.md) · [Code](day-20/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day20)

### Jour 21

**Le portail inversé** · `#sécurité` `#web`

**Le défi :** ouvrir un portail dont le mot de passe est vérifié dans le navigateur.

**La démarche :** lire le code minifié et deviner le mot de passe, puis confirmer par force brute et avec une base d'empreintes connue.

**À retenir :**
- Ce qui s'exécute dans le navigateur est public : un mot de passe se vérifie côté serveur.
- Minifier un code ne le protège pas.
- SHA-256 est trop rapide pour des mots de passe : il faut un algorithme lent, avec un sel.

[Énoncé](day-21/README.md) · [Compte rendu](day-21/compte-rendu.md) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day21)

### Jour 22

**La mémoire de l’Upside Down** · `#tdd` `#parsing` `#design` `#fonctionnel`

**Le défi :** interpréter une mémoire ligne par ligne, malgré ses corruptions, et additionner ses valeurs valides.

**La démarche :** traiter une opération à la fois, puis laisser chaque opération lire sa propre ligne.

**À retenir :**
- Une opération qui sait se lire et se calculer garde ses règles au même endroit.
- Les limites d'un entier font partie des règles : un dépassement doit être détecté.
- Ne tester que les formes présentes dans l'énoncé ou les données, sans inventer de cas.

[Énoncé](day-22/README.md) · [Code](day-22/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day22)

### Jour 23

**Trouver la faille** · `#tdd` `#données` `#performance`

**Le défi :** explorer une mémoire de 50 000 objets pour y trouver son cœur, sa faiblesse et sa faille.

**La démarche :** répondre à une question par test sur un petit exemple, puis sur le vrai fichier.

**À retenir :**
- « L'entité liée aux plus d'autres entités » se lit de deux façons, et chacune donne une réponse différente.
- Mesurer avant de choisir : les objets typés étaient plus rapides à interroger et plus légers que le JSON brut.
- Des questions métier posées sous forme de méthodes rendent les requêtes lisibles.

[Énoncé](day-23/README.md) · [Code](day-23/src) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day23)

### Jour 24

**Hello World** · `#docker` `#simplicité`

**Le défi :** afficher `HELLO WORLD` en COBOL.

**La démarche :** écrire le programme le plus court possible, compilé et lancé dans Docker.

**À retenir :**
- Docker permet d'essayer un langage sans rien installer.
- En COBOL, la position des colonnes compte encore dans le format historique.
- Savoir s'arrêter : une image plus légère était possible, mais inutile ici.

[Énoncé](day-24/README.md) · [Programme](day-24/hello-world.cob) · [Étapes](https://github.com/HulinCedric/advent-coda-2026/commits/day24)