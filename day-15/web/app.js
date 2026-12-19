
const API = "http://localhost:3000/api";
const from = document.getElementById("from");
const to = document.getElementById("to");
const out = document.getElementById("output");
const ads = document.getElementById("ads");
const upsell = document.getElementById("upsell");
const upsellMessage = document.getElementById("upsell-message");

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
  const route = await res.json();
  showAds(route.ads ?? []);
  showUpsell(route.upsell);
  out.textContent = JSON.stringify(route, null, 2);
};

function showAds(messages) {
  ads.replaceChildren(...messages.map(message => {
    const ad = document.createElement("p");
    ad.textContent = message;
    return ad;
  }));
  ads.hidden = messages.length === 0;
}

function showUpsell(message) {
  upsellMessage.textContent = message ?? "";
  upsell.hidden = !message;
}