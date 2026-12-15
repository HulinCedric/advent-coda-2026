
import express from "express";
import cors from "cors";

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

function distance(a, b) {
  return Math.sqrt((a.x-b.x)**2 + (a.y-b.y)**2);
}

app.get("/api/locations", (req, res) => {
  res.json(Object.keys(locations));
});

app.post("/api/route", (req, res) => {
  const { from, to } = req.body;
  if (!locations[from] || !locations[to]) {
    return res.status(400).json({ error: "Lieu inconnu" });
  }
  const dist = distance(locations[from], locations[to]).toFixed(2);
  res.json({
    from,
    to,
    distance: `${dist} km`,
    duration: `${Math.ceil(dist * 2)} minutes`,
    path: [from, to]
  });
});

app.listen(PORT, () => {
  console.log(`ElfCloud RoutePlanner API running on http://localhost:${PORT}`);
});