# Compte-rendu — Le portail inversé

Le portail affiche un champ de mot de passe et valide la saisie entièrement côté client, dans `validator.min.js`. Toute la vérité est donc dans le navigateur : il suffit de lire ce code pour comprendre ce qu'il attend.

## Démarche

1. Ouvrir `index.html` dans Chrome, puis les DevTools.
2. Dans l'onglet Sources, afficher `validator.min.js` avec le bouton de mise en forme (« Pretty-print », `{}`), qui ré-indente le code minifié et le rend lisible.
3. Repérer la fonction de validation (`validate`) et lire ses contraintes :
   - le mot de passe fait **6 caractères** ;
   - il n'utilise qu'un **jeu de caractères alphanumérique précis**.
4. Faire l'hypothèse d'un mot de passe « classique » tiré de l'univers de la saga : `vecna`, le grand antagoniste.
5. Comme il manque un caractère pour atteindre 6, essayer le nom suivi d'un chiffre.

## Résultat

Le mot de passe est **`vecna1`** : `vecna` + un chiffre. La validation l'accepte directement.

## Leçon

Une validation côté client se **lit** : le code livré au navigateur est, par nature, accessible à l'utilisateur. Rien de secret ne peut y être caché.

De plus, un mot de passe court et deviné depuis le thème du jeu tombe en quelques essais, par simple intuition ou par attaque par dictionnaire. Un vrai portail vérifierait le mot de passe **côté serveur**, contre un secret qui ne circule jamais jusqu'au client et qui ne s'énumère pas.

## Approche exhaustive (vérification)

Le jeu de caractères et la longueur rendent la recherche complète possible : 18⁶ ≈ 34 millions de candidats. Le script `brute-force.mjs` charge le vrai `validate` du starter, parcourt tout l'espace avec un SHA-256 synchrone, puis reconfirme chaque trouvaille avec `validate` lui-même.

```bash
node day-21/brute-force.mjs day-21/validator.min.js
```

Il parcourt les 34 012 224 candidats en une vingtaine de secondes et ne trouve qu'une seule solution, `vecna1` — preuve que le mot de passe deviné était bien l'unique réponse.