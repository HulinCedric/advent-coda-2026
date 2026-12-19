
import express from "express";
import cors from "cors";
import { isPremium } from "./premium.js";
import { freeRoute, premiumRoute } from "./plans.js";

const app = express();
app.use(cors());
app.use(express.json());
const PORT = 3000;

const locations = {
  "Atelier Central": { x: 0, y: 0 },
  "Village des Lutins": { x: 3, y: 4 },
  "Forêt Boréale": { x: -4, y: 2 },
  "Montagne Glacée": { x: 5, y: -3 },
  "Port des Traîneaux": { x: -2, y: -4 }
};

const FREE_PLAN_WAIT_MS = 3000;

function wait(ms) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

function distance(a, b) {
  return Math.sqrt((a.x-b.x)**2 + (a.y-b.y)**2);
}

app.get("/api/locations", (req, res) => {
  res.json(Object.keys(locations));
});

app.post("/api/route", async (req, res) => {
  const premium = isPremium(req);
  if (!premium) await wait(FREE_PLAN_WAIT_MS);

  const { from, to } = req.body;
  if (!locations[from] || !locations[to]) {
    return res.status(400).json({ error: "Lieu inconnu" });
  }
  const km = distance(locations[from], locations[to]);
  const route = { from, to, km, minutes: Math.ceil(km.toFixed(2) * 2) };
  res.json(premium ? premiumRoute(route) : freeRoute(route));
});

app.listen(PORT, () => {
  console.log(`ElfCloud RoutePlanner API running on http://localhost:${PORT}`);
});