
const API = "http://localhost:3000/api";
const from = document.getElementById("from");
const to = document.getElementById("to");
const out = document.getElementById("output");
const ads = document.getElementById("ads");
const upsell = document.getElementById("upsell");
const upsellMessage = document.getElementById("upsell-message");
const compute = document.getElementById("compute");

fetch(`${API}/locations`)
  .then(r => r.json())
  .then(locs => {
    locs.forEach(l => {
      from.add(new Option(l, l));
      to.add(new Option(l, l));
    });
  });

compute.onclick = async () => {
  out.textContent = "Calcul en cours…";
  const res = await fetch(`${API}/route`, {
    method: "POST",
    headers: { "Content-Type": "application/json", ...premiumHeader() },
    body: JSON.stringify({ from: from.value, to: to.value })
  });
  const route = await res.json();
  showAds(route.ads ?? []);
  showUpsell(route.upsell);
  out.textContent = JSON.stringify(route, null, 2);
  if (route.plan === "free") checkout.showModal();
};

// The page and the API live on different origins, so the choice travels in the x-elf-premium header, not in a cookie
const checkout = document.getElementById("checkout");

document.getElementById("go-premium").onclick = () => checkout.showModal();

document.getElementById("confirm-premium").onclick = () => {
  checkout.close();
  localStorage.setItem("premium", "true");
  compute.click();
};

document.getElementById("decline-premium").onclick = event => {
  event.preventDefault();
  checkout.close();
};

function premiumHeader() {
  return localStorage.getItem("premium") === "true" ? { "x-elf-premium": "true" } : {};
}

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

// The "limited" Christmas offer starts over from 2 hours every time the page opens
const offerEndsAt = Date.now() + 2 * 60 * 60 * 1000;
const countdown = document.getElementById("countdown");

setInterval(() => {
  const seconds = Math.max(0, Math.floor((offerEndsAt - Date.now()) / 1000));
  countdown.textContent = [seconds / 3600, (seconds % 3600) / 60, seconds % 60]
    .map(part => String(Math.floor(part)).padStart(2, "0"))
    .join(":");
}, 1000);