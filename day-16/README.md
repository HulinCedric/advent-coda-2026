# [Chapitre 16 - Les signaux de l’Upside Down](https://codadvent.fr/?day=16)

> Les lutins commencent à comprendre que les créatures de l’Upside Down communiquent entre elles à l’aide d’un dérivé du code Morse.\
> Ces signaux ne sont pas destinés aux lutins… mais ils ont réussi à intercepter un message top secret.

## Ta mission

Les lutins te demandent de `décoder` les messages de l’`Upside Down`. Voici les différences avec le morse classique

| Morse classique | Morse de l’Upside Down |
|---|---|
| `.` (point) | `*` (flocon) |
| `-` (tiret) | `~` (grelot) |
| Séparation des lettres | `/` |
| Séparation des mots | `//` |

Les lutins ont remarqué que **certaines séquences sont corrompues**, comme si elles étaient codées pour masquer leur vrai sens.

### Alphabet

Les lutins ont réussi à créer cette table de mapping :

| Lettre | Code |
|---|---|
| A | `*~` |
| B | `~***` |
| C | `~*~*` |
| D | `~**` |
| E | `*` |
| F | `**~*` |
| G | `~~*` |
| H | `****` |
| I | `**` |
| J | `*~~~` |
| K | `~*~` |
| L | `*~**` |
| M | `~~` |
| N | `~*` |
| O | `~~~` |
| P | `*~~*` |
| Q | `~~*~` |
| R | `*~*` |
| S | `***` |
| T | `~` |
| U | `**~` |
| V | `***~` |
| W | `*~~` |
| X | `~**~` |
| Y | `~*~~` |
| Z | `~~**` |

Décode ce message :

```
*~/~/~/*~/~~*~/**~/*/~~**//*~**//*~/~/*/*~**/**/*/*~*//~**/*/***//*~**/**~/~/**/~*/***
~**/*/~/*~*/**~/**/***/*/~~**//*~**/*/***
~*/*//*~**/*~/**/***/***/*/~~**//*~~*/*/*~*/***/~~~/~*/~*/*//**~*/**~/**/*~*
***~/*/~*~*/~*/*~
```