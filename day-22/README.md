# [Chapitre 22 - La mémoire de l’Upside Down](https://codadvent.fr/?day=22)

Le **portail est désormais ouvert**.

Derrière l’interface d’authentification, tu n’as pas trouvé un simple serveur… Mais quelque chose de bien plus inquiétant : un système qui charge en mémoire l’intégralité des données de l’`Upside Down`.

Ce n’est pas une base de données classique. Ce n’est pas un format connu. Ce n’est même pas vraiment du code humain.

C’est une **mémoire brute**, altérée, instable, issue d’un monde qui ne suit **pas les mêmes règles logiques que le nôtre**.

Les ingénieurs qui ont observé le système sont formels :

> La mémoire est cohérente,\
> mais elle obéit à une logique interne étrangère.

## Le langage de l’Upside Down

Les données sont stockées **ligne par ligne** dans un fichier massif.

Chaque ligne représente une **opération mentale** : une transformation de valeur, un lien, une fusion, une distorsion.

Chaque ligne produit :

- soit un `résultat entier`
- soit `rien` (si la ligne est corrompue / invalide)

Aucun opérateur humain (`+ - * /`) n’existe dans ce monde. Tout passe par des `symboles inconnus`, observés directement dans la mémoire.

## Les opérateurs observés

Ces symboles ont été isolés en analysant la mémoire.

Ils ne sont pas mathématiques. Ils représentent des **mécanismes internes de l’Upside Down**.

### `@` — Amplification neuronale

La valeur est amplifiée selon un schéma propre à l’`Upside Down` : (×3 puis +1)

```
@ 4 → 13

4 x 3 + 1 → 13 
```

### `!` — Inversion traumatique

La valeur est inversée, puis subit une perte fixe (-7) :

```
! 5 → -12

Inversion : 5 → -5
Perte : -5 - 7 = -12
```

### `?` — Décision instable

Le comportement dépend de la parité :

```
? 8 → 4
? 3 → 15

Si la valeur est paire → on la divise par 2
Sinon → on la multiplie par 5
```

### `~` — Compression mentale

La mémoire perd de la précision (racine carrée, arrondie vers le bas) :

```
~ 20 → 4

√20 ≈ 4.4721...
⌊4.4721⌋ → 4
```

### `#` — Lien mémoriel

Référence une autre ligne de la mémoire :

```
# 3 → résultat de la ligne 3
```

⚠️ Si la ligne n’existe pas ou est corrompue → la mémoire se brise → ligne invalide.

### `&` — Fusion de souvenirs

Deux fragments de mémoire sont combinés :

```
4 & 3 → 25
(a × a) + (b × b)
```

## Format des lignes mémoire

### Opération unaire

`symbole valeur`

Exemples :

```
@ 6
! 10
? 7
~ 81
# 12
```

### Opération binaire

`valeur symbole valeur`

Exemples :

```
4 & 3
# 5 & 2
```

Une `valeur` peut être :

- un entier brut
- une référence mémoire (`#<ligne>`)

## Corruptions possibles

Une ligne est considérée comme **instable** si :

- elle est mal formée
- elle utilise un symbole inconnu
- une référence pointe vers une ligne inexistante
- une référence pointe vers une ligne invalide
- une compression (`~`) reçoit une valeur négative
- un calcul dépasse les limites d’un entier

Les lignes instables sont **ignorées**. La mémoire continue malgré tout.

## Ta mission

Ton programme doit :

- Charger la mémoire de l'`Upside Down`
- Interpréter chaque ligne **dans l’ordre**
- Maintenir l’état mémoire (résultats précédents)
- Additionner **toutes les valeurs valides**
- Retourner **la somme finale**

### Exemple de fragment mémoire

```
@ 4
! 3
? 8
# 1 & # 3
~ 50
# 99
```

Voici son interprétation :

```
L1 → 13
L2 → -10
L3 → 4
L4 → 185
L5 → 7
L6 → invalide
----------------
TOTAL = 199
```

> Comprendre cette mémoire est la clé pour comprendre l’Upside Down lui-même.\
> Identifier ses motifs, ses pertes et ses distorsions, c’est révéler ses faiblesses.