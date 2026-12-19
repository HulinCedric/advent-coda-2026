// The free plan still works... with a few "partner" adjustments
const SPONSORED_STOP = "Boutique ElfExpress™ (arrêt sponsorisé)";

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
    from,
    to,
    distance: `~${Math.round(km)} km`,
    duration: `${minutes} minutes`,
    path: [from, SPONSORED_STOP, to]
  };
}