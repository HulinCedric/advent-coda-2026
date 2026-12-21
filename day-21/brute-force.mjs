// Brute force du portail du jour 21, pour l'exercice.
// Pilote la vraie fonction validate() livrée dans validator.min.js :
//   - 6 caractères
//   - jeu alphanumérique /^[acelmnov1234567890]+$/
//   - sha256(saisie) === empreinte figée
import { readFileSync } from "node:fs";
import { createHash } from "node:crypto";
import { fileURLToPath } from "node:url";

// Par défaut, le validator.min.js placé à côté de ce script.
const file = process.argv[2] ?? fileURLToPath(new URL("validator.min.js", import.meta.url));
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

let tried = 0;

// Essaie les candidats un par un et s'arrête au premier qui correspond.
function search(prefix = "") {
  if (prefix.length === LENGTH) {
    tried++;
    return sha256(prefix) === PASSWORD ? prefix : undefined;
  }
  for (const char of CHARSET) {
    const found = search(prefix + char);
    if (found) return found;
  }
  return undefined;
}

const start = performance.now();
const password = search();
const seconds = ((performance.now() - start) / 1000).toFixed(1);

console.log(`Testé ${tried.toLocaleString("fr-FR")} candidats en ${seconds} s`);

if (password) {
  console.log(`Mot de passe trouvé : ${password}`);
  // Confirme la trouvaille avec le vrai validate() (longueur + regex + sha256).
  console.log(`validate(${JSON.stringify(password)}) = ${await validate(password)}`);
} else {
  console.log("Aucun mot de passe trouvé");
  process.exitCode = 1;
}