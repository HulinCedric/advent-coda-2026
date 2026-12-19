// A visitor is Premium when they say so with ?premium=true, the x-elf-premium: true header or the premium=true cookie
export function isPremium({ query = {}, headers = {} }) {
  return query.premium === "true"
    || headers["x-elf-premium"] === "true"
    || hasPremiumCookie(headers.cookie);
}

function hasPremiumCookie(cookieHeader = "") {
  return cookieHeader
    .split(";")
    .map(cookie => cookie.trim())
    .includes("premium=true");
}