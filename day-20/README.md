# [Chapitre 20 - La Panthère des Neiges](https://codadvent.fr/?day=20)

Depuis l’apparition de l’`Upside Down`, **plus aucun canal de communication n’est fiable**.

Les flux radio sont parasités. Les logs sont corrompus. Les bases de données murmurent des valeurs impossibles.

Le Père Noël avait donc confié son **message le plus critique** à leur allié le plus insaisissable : `la panthère des neiges`, gardienne silencieuse des zones encore stables du système, capable de traverser les couches gelées de l’`Upside Down` sans laisser de trace.

Un message qui ne devait jamais transiter par :

- les API,
- les bus d’événements,
- ni aucun protocole compréhensible par Vecna.

Seulement… lors d’une tempête de flocons magiques (et d’interférences dimensionnelles), **le décodeur a été perdu** dans les congères de la réalité.

Ils ont néanmoins réussi à sauver :

- **L’encodeur** : le seul programme encore considéré comme *non contaminé*.
- **Une image étrange** : `panthere.png`.

Une image apparemment banale. Mais depuis l’`Upside Down`, plus personne ne croit aux images banales.

La panthère y fixe l’horizon, immobile. Comme si elle savait que **quelque chose est caché… mais que le monde n’est plus capable de le lire.**

## Problème

Sans le décodeur :

- le message est **présent**,
- mais **invisible**,
- **indétectable par les systèmes classiques**.

Or ce message contient :

> La dernière information nécessaire pour verrouiller une faille exploitée par les créatures de l’`Upside Down`.

Autrement dit : le message existe, mais **le monde a perdu la capacité de le percevoir**.

## Principe de la stéganographie LSB

Les lutins utilisent une technique ancienne, presque archaïque, mais étonnamment résistante à l’`Upside Down` : la **stéganographie LSB** (*Least Significant Bit*).

> Quand la réalité devient instable,\
> les bits de poids faible sont souvent les derniers à rester cohérents.

## L’encodeur (artefact préservé)

```php
/**
 * Encode un message dans une image GD déjà chargée en mémoire.
 * retourne une nouvelle image GD contenant le message caché.
 *
 * @param GdImage $sourceImage Ressource GD de l'image source
 * @param string $secretMessage Message à cacher
 * @return resource
 */
static function encodeMessage(GdImage $sourceImage, string $secretMessage): GdImage
{
    $width = imagesx($sourceImage);
    $height = imagesy($sourceImage);
    $encodedImage = imagecreatetruecolor($width, $height);
    imagecopy($encodedImage, $sourceImage, 0, 0, 0, 0, $width, $height);

    self::writeBinaryLength($secretMessage, $encodedImage);
    self::writeMessage($encodedImage, self::toBinaryMessage($secretMessage), $height, $width);

    return $encodedImage;
}
```

Les scientifiques l’affirment :

> Ce code est **antérieur à la corruption**.\
> Il n’a pas été altéré.\
> Il décrit encore la vraie logique du monde.

## Ta mission

Tu es désormais le **dernier maillon non contaminé** de la chaîne.

Ta mission :

- Comprendre la **stéganographie LSB**.
- Analyser `panthere.png`.
- Recréer le **décodeur manquant**.
- Extraire le message caché.

Si tu réussis :

> le Père Noël pourra verrouiller une zone du système\
> que l’`Upside Down` n’a pas encore infectée.

Si tu échoues…

Le message restera là. Présent. Mais **à jamais invisible**.

Comme tout ce que l’`Upside Down` préfère.