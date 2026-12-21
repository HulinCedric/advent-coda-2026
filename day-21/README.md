# [Chapitre 21 - Le portail inversé](https://codadvent.fr/?day=21)

> Vous pensiez avoir observé l’Upside Down.\
> En réalité… c’est lui qui vous observait.\
> \
> Pendant que vous tentiez de le comprendre,\
> il a appris à se protéger.\
> \
> Pas avec des murs.\
> Pas avec des créatures.\
> \
> Avec du **code**.

Depuis peu, une **interface étrange** est apparue dans les systèmes du Père Noël. Un portail de connexion, sans origine connue, sans documentation, sans auteur.

Les lutins l’appellent simplement : `le Portail`.

## Une protection venue d’ailleurs

En inspectant les fichiers chargés par la page, les lutins ont découvert quelque chose d’encore plus inquiétant : le mécanisme de sécurité est écrit en `TypeScript minifié`.

Le code est là. Sous vos yeux.

Mais il est :

- compressé
- illisible
- obscur

Impossible de savoir ce qu’il attend… sans le comprendre.

Toute la vérité est **dans le navigateur**.

## Ta mission

Tu dois forcer l’ouverture du portail de l’`Upside Down`.

![pwd-upside-down.webp](img/pwd-upside-down.webp)

Pour cela, tu dois :

- Explorer le code
- Retrouver la **fonction de validation**
- Comprendre comment cette validation fonctionne
- Cracker le `mot de passe`