# [Chapitre 9 - Le détecteur de portails](https://codadvent.fr/?day=09)

Hier, ton travail a permis aux lutins de **comprendre les séquences de températures** et de commencer à **prévoir l’activité des zones critiques**.

C’est grâce à toi qu’ils peuvent désormais mettre en place un **détecteur de portail** pour surveiller l’`Upside Down`.

Les lutins te regardent maintenant avec espoir :

> “Si nous ne détectons pas rapidement les ouvertures, Noël pourrait être compromis…”

## Les zones et leurs états

Grâce à l’analyse d’hier, les lutins ont clarifié les règles associées aux cinq **états** observés pour chaque séquence de température (3 mesures par zone) :

| État | Signification | Exemples précis |
|------|---------------|-----------------|
| **DORMANT** | Zone inactive, aucune variation | `-12 -12 -12`, `0 0 0`, `-5 -5 -5`, `-8 -8 -8` |
| **RÉVEIL** | Montée modérée, activité qui commence | `-12 -8 -4`, `-6 -3 0`, `-3 0 3`, `1 3 5`, `-4 -2 1`, `-4 0 6` |
| **OUVERTURE** | Croissance rapide → portail potentiel | `-4 0 8`, `-10 0 5`, `5 10 20`, `-8 -2 5` |
| **STABLE** | Zone active mais constante | `6 6 6`, `10 10 10`, `3 3 3`, `15 15 15`, `8 8 8` |
| **DANGER** | Chute brutale après activité → alerte immédiate | `6 0 -6`, `9 5 -1`, `10 5 0`, `7 2 -5`, `12 6 -2` |

Comment interpréter chaque séquence ?

- **Calculer l'écart** : `delta` = `valeur maximale` − `valeur minimale`
- `Constante` : si **toutes les valeurs ≤ 0** → `DORMANT`, si **toutes les valeurs > 0** → `STABLE`
- **Croissance détectée** : si **delta ≤ 10** → `RÉVEIL`, si **delta > 10** → `OUVERTURE`
- **Chute brutale** : si la **première valeur** est **positive** et que la **dernière valeur** ≤ **première valeur − 6** → `DANGER`

> Si ces règles ne suffisent pas, on déclare l'état `STABLE` par défaut

## Le flux de données

Les capteurs envoient des **milliers de séquences**, chaque ligne représentant **une zone à un instant donné**.
Exemple :

```
-12 -12 -12   # DORMANT
-4 0 6        # RÉVEIL
6 6 6         # STABLE
4 2 0         # STABLE
6 0 -6        # DANGER
-12 -8 -4     # RÉVEIL
8 2 10        # STABLE
```

Les lutins te préviennent : le fichier d'entrée simule le recueil de données et contient toutes sortes de séquences.

## Ta mission

Tu dois aider les lutins à **transformer leur savoir en un programme concret** :

- Lire un fichier contenant des séquences de température
- Détecter l’état de chaque séquence selon les règles établies ci-dessus
- Afficher **le nombre de séquences dans chaque état**

### Exemple

Pour cette entrée :

```
-12 -12 -12
-12 -8 -4
-4 0 6
6 6 6
6 0 -6
0 0 0
-6 -6 -6
-8 -4 0
4 2 0
-2 4 10
```

Voici le résultat attendu :

```
DANGER: 1
DORMANT: 3
OUVERTURE: 1
RÉVEIL: 3
STABLE: 2
```

Les lutins veulent surveiller les séquences **en temps réel** et pouvoir déclencher des alertes.

Chaque ouverture détectée pourrait signifier **un portail vers l’Upside Down prêt à s’ouvrir**

> Ton code sera la première ligne de défense pour protéger Noël et l’atelier !!!