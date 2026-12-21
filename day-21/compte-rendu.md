# Compte-rendu — Le portail inversé

Le portail affiche un champ de mot de passe et valide la saisie entièrement côté client, dans `validator.min.js`. Toute la vérité est donc dans le navigateur : il suffit de lire ce code pour comprendre ce qu'il attend.

## Démarche

1. Ouvrir `index.html` dans Chrome, puis les DevTools.
2. Dans l'onglet Sources, afficher `validator.min.js` avec le bouton de mise en forme (« Pretty-print », `{}`), qui ré-indente le code minifié et le rend lisible.
3. Repérer la fonction de validation (`validate`) et lire ses contraintes :
   - le mot de passe fait **6 caractères** ;
   - il n'utilise qu'un **jeu de caractères précis** ;
   - l'empreinte **SHA-256** de la saisie doit égaler une valeur figée dans le code.
4. Faire l'hypothèse d'un mot de passe « classique » tiré de l'univers de la saga : `vecna`, le grand antagoniste.
5. Comme il manque un caractère pour atteindre 6, essayer le nom suivi d'un chiffre.

## Résultat

Le mot de passe est **`vecna1`** : `vecna` + un chiffre. La validation l'accepte directement.

## Ce que le code révèle vraiment

Le mot de passe **n'est pas en clair** dans le code. On n'y trouve que son empreinte SHA-256. Une empreinte n'est pas réversible : on ne remonte pas d'un hash à son texte. Deux détails rendent pourtant le mot de passe trouvable.

- **Le jeu de caractères trahit l'espace de recherche.** La validation n'accepte que la longueur 6 et un jeu de 18 caractères (les lettres `a c e l m n o v` et les chiffres). Soit 18⁶ ≈ 34 millions de candidats. Mieux : ces lettres sont exactement celles qui écrivent `vecna` (plus `l`, `m`, `o`), ce qui désigne presque le mot de passe. Avec un jeu complet (lettres majuscules et minuscules et chiffres), il y aurait environ 57 milliards de candidats, soit près de 9 heures de calcul au lieu de quelques secondes.
- **SHA-256 est trop rapide pour un mot de passe.** C'est une empreinte conçue pour être calculée vite : on en teste des millions par seconde. Essayer tout l'espace devient donc une affaire de secondes.

## Vérification par force brute

Le script `brute-force.mjs` charge le vrai `validate` du starter, essaie les candidats un par un avec un SHA-256 synchrone, s'arrête au premier qui correspond, puis le confirme avec `validate` lui-même.

```bash
node day-21/brute-force.mjs
```

Il trouve `vecna1` en moins de 10 secondes, après 13 444 389 candidats. Une première version, qui parcourait tout l'espace, n'avait trouvé aucune autre solution.

## D'autres approches

La force brute n'est qu'une façon de faire. Selon l'outil et l'effort :

- **Deviner, par dictionnaire thématique.** Lire la regex, puis essayer les mots probables de l'univers suivis d'un chiffre. Dix essais au lieu de 13 millions. C'est la démarche suivie ici, et la plus rapide quand l'auteur a choisi un mot « parlant ».
- **Chercher l’empreinte en ligne.** Le SHA-256 d’une chaîne courte et courante est souvent déjà répertorié dans des bases publiques d’empreintes. Collée dans [CrackStation](https://crackstation.net/), la valeur figée renvoie `vecna1` instantanément, sans aucun calcul local — ces services comparent l’empreinte à d’immenses tables pré-calculées issues de dictionnaires et de fuites.
- **Un casseur dédié, comme hashcat ou John the Ripper.** On lui donne l'empreinte, le type (SHA-256) et un masque (6 caractères, le jeu de la regex) ; il attaque sur GPU, bien plus vite qu'un script. C'est l'outil standard, mais surdimensionné ici.

![Résultat CrackStation pour l’empreinte du portail](img/crackstation.png)

*CrackStation identifie l’empreinte comme du SHA-256 et renvoie `vecna1`, en correspondance exacte.*

## Leçon

Une validation côté client se **lit** : le code livré au navigateur est, par nature, accessible à l'utilisateur. Cacher une empreinte plutôt que le mot de passe n'y change rien tant que le secret reste court et énumérable.

Un vrai portail vérifierait le mot de passe **côté serveur**, contre une empreinte qui ne circule jamais jusqu'au client. Et il utiliserait un hash **lent et salé**, comme Argon2 ou bcrypt, conçu pour rendre chaque essai coûteux : la force brute qui a cassé ce portail en secondes y deviendrait inabordable.