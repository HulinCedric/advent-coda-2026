
const API = "http://localhost:3000/api";
const from = document.getElementById("from");
const to = document.getElementById("to");
const out = document.getElementById("output");

fetch(`${API}/locations`)
  .then(r => r.json())
  .then(locs => {
    locs.forEach(l => {
      from.add(new Option(l, l));
      to.add(new Option(l, l));
    });
  });

document.getElementById("compute").onclick = async () => {
  out.textContent = "Calcul en cours…";
  const res = await fetch(`${API}/route`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ from: from.value, to: to.value })
  });
  out.textContent = JSON.stringify(await res.json(), null, 2);
};