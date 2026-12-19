// The free plan still works... with a few "partner" adjustments
const SPONSORED_STOP = "Boutique ElfExpress™ (arrêt sponsorisé)";
const SPONSORED_DETOUR_MINUTES = 7;

const ADS = [
  "🛷 ElfExpress™ : livraison en 1 nuit, même au Pôle Sud !",
  "🍪 Biscuits de Mère Noël : -20 % avec le code ELFCLOUD",
  "🔦 Hawkins Lab Pass : voyez enfin ce que les autres ne voient pas",
  "🎁 OFFRE LIMITÉE : vos jouets sponsorisés livrés en priorité",
  "🧇 Gaufres Eggo : le carburant officiel des traîneaux"
];

export function premiumRoute({ from, to, km, minutes }) {
  return {
    plan: "premium",
    from,
    to,
    distance: `${km.toFixed(2)} km`,
    duration: `${minutes} minutes`,
    path: [from, to]
  };
}

export function freeRoute({ from, to, km, minutes }) {
  return {
    plan: "free",
    queue: `File d’attente gratuite : ${elvesAhead()} lutins devant vous… Premium = calcul prioritaire ⚡`,
    from,
    to,
    distance: `~${Math.round(km)} km`,
    duration: `${minutes + SPONSORED_DETOUR_MINUTES} minutes`,
    path: [from, SPONSORED_STOP, to],
    ads: pickAds(2),
    upsell: `Avec ElfCloud Premium ✨, ce trajet aurait pris ${SPONSORED_DETOUR_MINUTES} minutes de moins.`
  };
}

function elvesAhead() {
  return 2 + Math.floor(Math.random() * 5);
}

function pickAds(count) {
  return [...ADS].sort(() => Math.random() - 0.5).slice(0, count);
}