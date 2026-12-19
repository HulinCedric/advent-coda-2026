# Compte rendu

La version gratuite reste disponible, mais se dégrade un peu à chaque étape, une étape par commit. Le statut Premium vient du query param, du header `x-elf-premium` ou du cookie `premium` ([`server/premium.js`](server/premium.js)).

| Dark pattern | Ce que voit l’utilisateur gratuit | Où |
|---|---|---|
| Résultats dégradés | Une distance arrondie (`~5 km`) | [`server/plans.js`](server/plans.js) |
| Contenu sponsorisé | Un arrêt imposé à la « Boutique ElfExpress™ » dans le chemin | [`server/plans.js`](server/plans.js) |
| Détour facturé en temps | 7 minutes de plus sur la durée | [`server/plans.js`](server/plans.js) |
| Publicité | 2 pubs tirées au hasard, affichées dans un bandeau | [`server/plans.js`](server/plans.js), [`web/app.js`](web/app.js) |
| Upsell | « Avec ElfCloud Premium ✨, ce trajet aurait pris 7 minutes de moins », avec un gros bouton doré « Passer Premium ✨ » | [`server/plans.js`](server/plans.js), [`web/index.html`](web/index.html) |
| Lenteur artificielle | 3 secondes d’attente avant chaque itinéraire | [`server/server.js`](server/server.js) |
| Fausse justification | « File d’attente gratuite : N lutins devant vous… » | [`server/plans.js`](server/plans.js) |
| Nag screen | Le popup Premium s’ouvre tout seul après chaque itinéraire gratuit | [`web/app.js`](web/app.js) |
| Confirmshaming | Refuser, c’est cliquer sur « Non merci, je préfère les trajets lents et les pubs », minuscule et gris | [`web/index.html`](web/index.html) |
| Consentement pré-coché | « J’accepte de partager mes trajets avec nos partenaires », déjà cochée | [`web/index.html`](web/index.html) |
| Fausse urgence | « 🔥 Offre de Noël : plus que 01:59:59 », qui repart de 2 h à chaque visite | [`web/app.js`](web/app.js) |

Le Premium, lui, reste exactement le service d’origine : rapide, précis, sans publicité. L’illusion de choix tient au fait que rien n’est retiré : on peut toujours refuser… à condition de supporter tout le reste.

Pour lancer le service, voir [Lancer le service](README.md#lancer-le-service). Pour passer Premium sans payer : `?premium=true`, le header `x-elf-premium: true`, ou `localStorage.setItem("premium", "true")` dans la console du navigateur.