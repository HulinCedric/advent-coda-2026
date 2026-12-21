// Brute force du portail du jour 21, pour l'exercice.
// Pilote la vraie fonction validate() livrée dans validator.min.js :
//   - 6 caractères
//   - jeu alphanumérique /^[acelmnov1234567890]+$/
//   - sha256(saisie) === empreinte figée
import { readFileSync } from "node:fs";
import { createHash } from "node:crypto";

const file = process.argv[2];
const code = readFileSync(file, "utf8");

// Récupère validate et PASSWORD du starter, sans exécuter la page (pas de document).
const { validate, PASSWORD } = new Function(
  `${code}\n return { validate, PASSWORD };`,
)();

const CHARSET = "acelmnov1234567890"; // les caractères autorisés par la regex
const LENGTH = 6;

const sha256 = (s) => createHash("sha256").update(s).digest("hex");

const n = CHARSET.length;
const total = n ** LENGTH;
console.log(`Espace de recherche : ${n}^${LENGTH} = ${total.toLocaleString("fr-FR")} candidats`);

const start = performance.now();
const found = [];
const buf = new Array(LENGTH);
let tried = 0;

// Parcourt tous les mots de LENGTH caractères sur CHARSET (compteur en base n).
(function rec(pos) {
  if (pos === LENGTH) {
    tried++;
    const candidate = buf.join("");
    if (sha256(candidate) === PASSWORD) found.push(candidate);
    return;
  }
  for (let i = 0; i < n; i++) {
    buf[pos] = CHARSET[i];
    rec(pos + 1);
  }
})(0);

const secs = ((performance.now() - start) / 1000).toFixed(1);
console.log(`Testé ${tried.toLocaleString("fr-FR")} candidats en ${secs} s`);
console.log(`Mot(s) de passe trouvé(s) : ${found.join(", ") || "(aucun)"}`);

// Confirme chaque trouvaille avec le vrai validate() (length + regex + sha256).
for (const pw of found) {
  console.log(`validate(${JSON.stringify(pw)}) = ${await validate(pw)}`);
}