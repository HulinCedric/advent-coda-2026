# [Chapitre 15 - Un service trop généreux…](https://codadvent.fr/?day=15)

> Depuis plusieurs années, les lutins ont automatisé toute la logistique de Noël.\
> Fini les cartes papier, les calculs à la main et les disputes sur le meilleur itinéraire.

Ils ont créé **ElfCloud**, une plateforme magique capable de calculer en temps réel les meilleurs trajets pour :

- les traîneaux du Père Noël
- les équipes de lutins
- les portails dimensionnels entre ateliers
- et même… certains partenaires humains

Le service est devenu **le cerveau logistique du Pôle Nord**.

## Un succès… trop parfait

ElfCloud fonctionne **trop bien** :

- rapide
- précis
- disponible 24/7
- totalement gratuit

Résultat :

- tout le monde l’utilise
- personne ne paie
- la magie est en train de devenir une charge

> On a créé le Google Maps du Pôle Nord… sans modèle économique.\
> — Responsable produit elfe

Les lutins commencent à comprendre un truc dangereux :
ElfCloud est devenu **un service critique mondial**… sans aucune source de revenus.

## L’incident étrange

Et comme si ça ne suffisait pas, un problème inédit apparaît.

Depuis quelques jours, certains calculs deviennent incohérents :

- des itinéraires **beaucoup trop longs**
- des chemins qui **apparaissent/disparaissent**
- des distances **mathématiquement impossibles**

Les logs montrent une origine inquiétante :

```
Source: dimension=UPSIDE_DOWN
Signal strength: unstable
```

> L’Upside Down est en train d’interférer avec les calculs.

Le Mind Flayer ne bloque pas ElfCloud.
Il fait pire : **il le perturbe subtilement**.

Le Père Noël commence à s’inquiéter :

> On ne peut pas maintenir une magie aussi puissante sans retour sur investissement… et maintenant, elle se fait saboter par l’upside down !

Les lutins te demandent donc de les aider à **rendre le service rentable**, tout en gardant **ElfCloud fonctionnel malgré les perturbations**.

## Le service ElfCloud

`ElfCloud RoutePlanner` permet de calculer des itinéraires entre différents lieux du Pôle Nord.

Fonctionnalités actuelles :

- calcul instantané
- résultats précis
- aucune limite d’utilisation
- aucune publicité
- API simple et ouverte

Exemple de réponse :

```json
{
  "from": "Atelier Central",
  "to": "Village des Lutins",
  "distance": "5.00 km",
  "duration": "10 minutes",
  "path": ["Atelier Central", "Village des Lutins"]
}
```

Les utilisateurs sont satisfaits. La confiance est totale… sauf quand l’upside down s’en mêle !

## Problème à résoudre

ElfCloud **ne génère aucun revenu**, et maintenant ses calculs sont parfois **perturbés**...

Les lutins refusent :

- de supprimer la version gratuite
- d’annoncer brutalement des restrictions
- de fermer l’API

> La monétisation devra être **progressive**, **justifiable**, et **résiliente face aux perturbations**.

## Ta mission

- Introduire une **offre Premium**
- Ajouter de la **publicité** sur la version gratuite
- Préserver une illusion de choix pour l’utilisateur
- Assurer la **robustesse** du calcul d’itinéraires malgré les interférences de l’upside down

> Le service doit continuer à fonctionner dans tous les cas. Tu peux être créatif et même ajouter des clins d’œil Stranger Things 😉🎅

### Contraintes techniques

- Le statut **Premium** est déterminé par : un query param (`?premium=true`), un header (`x-elf-premium: true`), ou un cookie (`premium=true`)
- La version gratuite peut : être plus lente, afficher des publicités, fournir des résultats légèrement dégradés
- La version Premium doit paraître `magiquement supérieure` et résister aux perturbations

### Lancer le service

Pour lancer le service, il te suffit de :

```bash
cd server
npm install
npm start
```

Ouvre `web/index.html` dans ton navigateur.

> Lorsque tu auras fini ce challenge, on t'invite à prendre du recul en ouvrant le fichier `.reveal/README.md`.