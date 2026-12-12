(() => {
  "use strict";

  const WIDTH = 800;
  const HEIGHT = 400;
  const MIN_X = 64;
  const MAX_X = 736;
  const SVG_NS = "http://www.w3.org/2000/svg";
  const DEGREES = 180 / Math.PI;
  const INK = "#2a1340";
  const CONFETTI = ["#ffd23f", "#ff5d8f", "#3ddc97", "#4cc9f0", "#ff8c42", "#c77dff"];

  const MESSAGES = [
    "Bip ?",
    "Boup.",
    "J’ai trouvé un caillou. Il est rose.",
    "Commande inconnue. Bisou quand même.",
    "Je ne sais rien. C’est reposant.",
    "Rien à scanner. Tout à admirer.",
    "Bip bip. Ça veut dire bip.",
    "Je tourne en rond, mais avec style.",
    "Pas de carte. Pas de souci.",
    "Encore ! Encore !",
    "Ce drapeau, c’est moi qui l’ai planté."
  ];

  const UPSIDE_MESSAGES = [
    "bip ?",
    "tout va bien",
    "le ciel est par terre",
    "je roule au plafond",
    "rien a voir ici",
    "boup ! boup !",
    "la tete en bas, le moral en haut"
  ];

  const UPSIDE_LETTERS = {
    a: "ɐ", b: "q", c: "ɔ", d: "p", e: "ǝ", f: "ɟ", g: "ƃ", h: "ɥ", i: "ı", j: "ɾ", k: "ʞ", l: "l", m: "ɯ",
    n: "u", o: "o", p: "d", q: "b", r: "ɹ", s: "s", t: "ʇ", u: "n", v: "ʌ", w: "ʍ", x: "x", y: "ʎ", z: "z",
    "?": "¿", "!": "¡", ".": "˙", ",": "'", "'": ","
  };

  const upsideDown = text => [...text.toLowerCase()].reverse().map(letter => UPSIDE_LETTERS[letter] ?? letter).join("");
  const pick = list => list[Math.floor(Math.random() * list.length)];
  const random = (min, max) => min + Math.random() * (max - min);
  const clamp = (value, min, max) => Math.min(max, Math.max(min, value));
  const ground = x => 318 + 12 * Math.sin(x / 75) + 6 * Math.sin(x / 26 + 1.3);
  const hills = x => 262 + 22 * Math.sin(x / 120 + 2) + 9 * Math.sin(x / 47);
  const outline = height => Array.from({ length: 81 }, (_, step) => `${step * 10} ${height(step * 10).toFixed(1)}`).join(" L");

  const stars = Array.from({ length: 46 }, () =>
    `<circle class="twinkle" cx="${random(0, WIDTH).toFixed(0)}" cy="${random(8, 230).toFixed(0)}" r="${random(.7, 2.1).toFixed(1)}" style="animation-delay:${random(-3, 0).toFixed(2)}s"/>`).join("");

  const spores = Array.from({ length: 28 }, () =>
    `<circle class="spore" cx="${random(0, WIDTH).toFixed(0)}" cy="${random(150, 390).toFixed(0)}" r="${random(1.4, 3.2).toFixed(1)}" style="--t:${random(7, 14).toFixed(1)}s;--d:${random(-14, 0).toFixed(1)}s;--dx:${random(-30, 30).toFixed(0)}px"/>`).join("");

  const rocks = [[96, 14, 7], [262, 10, 6], [474, 16, 8], [588, 11, 6], [770, 13, 7]].map(([x, rx, ry]) =>
    `<ellipse cx="${x}" cy="${(ground(x) + 2).toFixed(1)}" rx="${rx}" ry="${ry}" fill="#c77dff" stroke="${INK}" stroke-width="2.5"/>`).join("");

  const crystals = [330, 522].map(x =>
    `<path d="M${x - 9} ${ground(x).toFixed(1)} l4 -16 l5 8 l4 -12 l5 20 z" fill="#ff5d8f" stroke="${INK}" stroke-width="2.5" stroke-linejoin="round"/>`).join("");

  const flagX = 690;
  const flagY = ground(flagX);

  const wheel = x => `
    <g transform="translate(${x} -14)">
      <g class="spin">
        <circle r="14" fill="${INK}"/>
        <circle r="11.5" fill="none" stroke="#5b2a86" stroke-width="3" stroke-dasharray="4 3.2"/>
        <circle r="7.5" fill="#4cc9f0" stroke="${INK}" stroke-width="2.5"/>
        <path d="M-7 0 H7 M0 -7 V7" stroke="${INK}" stroke-width="2.2" stroke-linecap="round"/>
        <circle r="2.4" fill="#ffd23f"/>
      </g>
    </g>`;

  const eye = x => `
    <g transform="translate(${x} -1)">
      <g class="eye">
        <circle r="11" fill="#fff" stroke="${INK}" stroke-width="3"/>
        <g class="pupil">
          <circle r="5" fill="${INK}"/>
          <circle cx="-1.7" cy="-1.9" r="1.7" fill="#fff"/>
        </g>
      </g>
    </g>`;

  const STYLE = `
    :host {
      display: block;
      color: #fff7e6;
    }

    .card {
      --sky-1: #6a2cf5;
      --sky-2: #e8338f;
      --sky-3: #ffa26b;
      --hill: #8e3bd1;
      --ground-1: #43e3a1;
      --ground-2: #17a37b;
      --spore: #fff3b0;
      position: relative;
      overflow: hidden;
      border: 4px solid ${INK};
      border-radius: 28px;
      background: ${INK};
      box-shadow: 10px 10px 0 #ff5d8f;
    }

    .card.upside {
      --sky-1: #04121c;
      --sky-2: #0f3346;
      --sky-3: #6b1730;
      --hill: #1c2c3d;
      --ground-1: #5a4a72;
      --ground-2: #2c2240;
      --spore: #bde8ff;
    }

    .stage {
      position: relative;
      overflow: hidden;
      aspect-ratio: 2 / 1;
      background: ${INK};
      outline: none;
      touch-action: manipulation;
    }

    .stage::after {
      content: "";
      position: absolute;
      inset: 8px;
      border: 4px solid transparent;
      border-radius: 20px;
      pointer-events: none;
    }

    .stage:focus-visible::after {
      border-color: #ffd23f;
    }

    .world {
      position: absolute;
      inset: 0;
      transition: transform 1.3s cubic-bezier(.68, -.35, .27, 1.35);
    }

    .upside .world {
      transform: rotate(180deg);
    }

    svg {
      display: block;
      width: 100%;
      height: 100%;
    }

    .sky-1 { stop-color: var(--sky-1); }
    .sky-2 { stop-color: var(--sky-2); }
    .sky-3 { stop-color: var(--sky-3); }
    .ground-1 { stop-color: var(--ground-1); }
    .ground-2 { stop-color: var(--ground-2); }

    .hill {
      fill: var(--hill);
      transition: fill 1.3s;
    }

    .stars circle {
      fill: #fff8e1;
    }

    .twinkle {
      animation: twinkle 3s ease-in-out infinite;
    }

    @keyframes twinkle {
      50% { opacity: .2; }
    }

    .spore {
      fill: var(--spore);
      opacity: 0;
      animation: drift var(--t) linear var(--d) infinite;
    }

    @keyframes drift {
      0% { transform: translate(0, 0); opacity: 0; }
      15%, 85% { opacity: .85; }
      100% { transform: translate(var(--dx), -140px); opacity: 0; }
    }

    .shooting {
      stroke: #fff;
      stroke-width: 2.5;
      stroke-linecap: round;
      opacity: 0;
      animation: shoot 8s ease-out 2s infinite;
    }

    @keyframes shoot {
      0% { transform: translateX(-60px); opacity: 0; }
      2% { opacity: 1; }
      9%, 100% { transform: translateX(180px); opacity: 0; }
    }

    .planet {
      animation: float 6s ease-in-out infinite alternate;
    }

    @keyframes float {
      to { transform: translateY(8px) rotate(3deg); }
    }

    .snore {
      font: 900 16px/1 sans-serif;
      fill: #fff3b0;
      animation: snore 3.2s ease-in-out infinite;
    }

    @keyframes snore {
      0% { transform: translate(0, 0); opacity: 0; }
      30% { opacity: 1; }
      100% { transform: translate(12px, -20px); opacity: 0; }
    }

    .cloth {
      animation: wave 1.4s ease-in-out infinite alternate;
    }

    @keyframes wave {
      from { transform: skewY(-6deg); }
      to { transform: skewY(5deg) scaleX(.93); }
    }

    .rover {
      cursor: pointer;
    }

    .head {
      animation: tilt 5s ease-in-out infinite;
    }

    @keyframes tilt {
      0%, 60%, 100% { transform: rotate(0); }
      70% { transform: rotate(-8deg); }
      85% { transform: rotate(6deg); }
    }

    .eye {
      animation: blink 4.6s infinite;
    }

    @keyframes blink {
      0%, 92%, 100% { transform: scaleY(1); }
      95% { transform: scaleY(.1); }
    }

    .antenna {
      animation: sway 1.6s ease-in-out infinite alternate;
    }

    @keyframes sway {
      from { transform: rotate(-10deg); }
      to { transform: rotate(10deg); }
    }

    .glow {
      animation: pulse 1.2s ease-in-out infinite;
    }

    @keyframes pulse {
      50% { transform: scale(.55); opacity: .1; }
    }

    .led {
      animation: led 1s steps(1) infinite;
    }

    .led + .led {
      animation-delay: -.5s;
    }

    @keyframes led {
      50% { opacity: .25; }
    }

    .bubble {
      position: absolute;
      left: 50%;
      top: 30%;
      padding: .45em .85em;
      border: 3px solid ${INK};
      border-radius: 16px;
      background: #fff;
      color: ${INK};
      font-size: clamp(.72rem, 2vw, 1rem);
      font-weight: 800;
      line-height: 1.25;
      white-space: nowrap;
      box-shadow: 4px 4px 0 ${INK};
      pointer-events: none;
      transform: translate(-50%, -100%) scale(0);
      transform-origin: 50% 100%;
      transition: transform .28s cubic-bezier(.34, 1.56, .64, 1);
    }

    .bubble::after {
      content: "";
      position: absolute;
      left: 50%;
      bottom: -9px;
      width: 12px;
      height: 12px;
      border-right: 3px solid ${INK};
      border-bottom: 3px solid ${INK};
      background: #fff;
      transform: translateX(-50%) rotate(45deg);
    }

    .bubble.show {
      transform: translate(-50%, -100%) scale(1);
    }

    .controls {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      justify-content: space-between;
      gap: .75rem 1rem;
      padding: .9rem 1.1rem;
    }

    .hint {
      margin: 0;
      font-size: .92rem;
      line-height: 1.6;
      color: #ffd9ea;
      text-align: left;
    }

    kbd {
      display: inline-block;
      min-width: 1.7em;
      padding: 0 .4em;
      border: 2px solid #ff5d8f;
      border-radius: .45em;
      background: #3d1d5e;
      color: #fff;
      font: inherit;
      font-size: .85em;
      font-weight: 800;
      text-align: center;
    }

    button {
      padding: .55em 1.15em;
      border: 0;
      border-radius: 999px;
      background: #ffd23f;
      color: ${INK};
      font: inherit;
      font-size: .95rem;
      font-weight: 800;
      cursor: pointer;
      box-shadow: 0 4px 0 #ff5d8f;
      transition: transform .15s, box-shadow .15s, background .3s;
    }

    button:hover {
      transform: translateY(-2px);
      box-shadow: 0 6px 0 #ff5d8f;
    }

    button:active {
      transform: translateY(3px);
      box-shadow: 0 1px 0 #ff5d8f;
    }

    button[aria-pressed="true"] {
      background: #3ddc97;
    }

    button:focus-visible {
      outline: 3px solid #4cc9f0;
      outline-offset: 3px;
    }

    .visually-hidden {
      position: absolute;
      width: 1px;
      height: 1px;
      overflow: hidden;
      clip-path: inset(50%);
      white-space: nowrap;
    }

    @media (prefers-reduced-motion: reduce) {
      .twinkle, .spore, .shooting, .planet, .snore, .cloth, .head, .antenna, .glow, .led {
        animation: none;
      }

      .spore {
        opacity: .6;
      }

      .world {
        transition: none;
      }
    }`;

  const TEMPLATE = document.createElement("template");
  TEMPLATE.innerHTML = `
    <style>${STYLE}</style>
    <div class="card">
      <div class="stage" tabindex="0" role="application" aria-label="Un petit rover jouet. Flèches gauche et droite pour rouler, Espace pour sauter.">
        <div class="world">
          <svg viewBox="0 0 ${WIDTH} ${HEIGHT}" aria-hidden="true" focusable="false">
            <defs>
              <linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">
                <stop class="sky-1" offset="0"/>
                <stop class="sky-2" offset=".62"/>
                <stop class="sky-3" offset="1"/>
              </linearGradient>
              <linearGradient id="soil" x1="0" y1="0" x2="0" y2="1">
                <stop class="ground-1" offset="0"/>
                <stop class="ground-2" offset="1"/>
              </linearGradient>
              <clipPath id="hull">
                <rect x="-54" y="-84" width="108" height="40" rx="14"/>
              </clipPath>
            </defs>

            <rect width="${WIDTH}" height="${HEIGHT}" fill="url(#sky)"/>
            <g class="stars">${stars}</g>
            <g transform="translate(500 46) rotate(22)"><line class="shooting" x1="0" y1="0" x2="54" y2="0"/></g>

            <g transform="translate(140 74)">
              <circle r="16" fill="#ff9ec0" stroke="${INK}" stroke-width="3"/>
              <circle cx="-5" cy="-4" r="3.5" fill="#f77fab"/>
              <circle cx="6" cy="5" r="2.5" fill="#f77fab"/>
            </g>

            <g transform="translate(650 96)">
              <g class="planet">
                <path d="M-72 0 A72 15 0 0 1 72 0" transform="rotate(-16)" fill="none" stroke="#ffd23f" stroke-width="7" stroke-linecap="round"/>
                <circle r="40" fill="#ff8c42" stroke="${INK}" stroke-width="3.5"/>
                <circle cx="-20" cy="-18" r="6" fill="#f2702a"/>
                <circle cx="22" cy="16" r="4" fill="#f2702a"/>
                <path d="M-18 -2 q5 5 10 0 M8 -2 q5 5 10 0" fill="none" stroke="${INK}" stroke-width="2.6" stroke-linecap="round"/>
                <ellipse cx="-20" cy="9" rx="5" ry="3" fill="#ff5d8f" opacity=".7"/>
                <ellipse cx="20" cy="9" rx="5" ry="3" fill="#ff5d8f" opacity=".7"/>
                <path d="M-72 0 A72 15 0 0 0 72 0" transform="rotate(-16)" fill="none" stroke="#ffd23f" stroke-width="7" stroke-linecap="round"/>
                <path d="M-72 0 A72 15 0 0 0 72 0" transform="rotate(-16)" fill="none" stroke="${INK}" stroke-width="2" stroke-linecap="round" opacity=".35"/>
              </g>
            </g>
            <g transform="translate(694 50)"><text class="snore">z</text></g>

            <path class="hill" d="M0 ${HEIGHT} L${outline(hills)} L${WIDTH} ${HEIGHT} Z"/>
            <path d="M0 ${HEIGHT} L${outline(ground)} L${WIDTH} ${HEIGHT} Z" fill="url(#soil)"/>
            <path d="M${outline(ground)}" fill="none" stroke="${INK}" stroke-width="4" stroke-linejoin="round"/>
            ${rocks}
            ${crystals}

            <g transform="translate(${flagX} ${flagY.toFixed(1)})">
              <path d="M0 2 V-80" stroke="${INK}" stroke-width="4" stroke-linecap="round"/>
              <g transform="translate(1 -78)">
                <g class="cloth">
                  <path d="M0 0 C14 -5 30 5 46 0 V28 C30 33 14 23 0 28 Z" fill="#ff5d8f" stroke="${INK}" stroke-width="3" stroke-linejoin="round"/>
                  <text x="23" y="19" text-anchor="middle" font-size="13" font-weight="900" fill="#ffd23f">404</text>
                </g>
              </g>
            </g>

            <g class="spores">${spores}</g>

            <ellipse class="shadow" rx="58" ry="7" fill="#1b0b2e" opacity=".35"/>

            <g class="rover">
              <g class="chassis">
                <g fill="none" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M-46 -14 L-22 -46 L0 -14 M22 -46 L46 -14 M-30 -46 H30" stroke="${INK}" stroke-width="11"/>
                  <path d="M-46 -14 L-22 -46 L0 -14 M22 -46 L46 -14 M-30 -46 H30" stroke="#ff8c42" stroke-width="5"/>
                </g>
                <circle cx="-22" cy="-46" r="3.6" fill="#ffd23f" stroke="${INK}" stroke-width="2"/>
                <circle cx="22" cy="-46" r="3.6" fill="#ffd23f" stroke="${INK}" stroke-width="2"/>

                <g transform="rotate(-9 -30 -96)">
                  <path d="M-30 -84 V-98" stroke="${INK}" stroke-width="4" stroke-linecap="round"/>
                  <rect x="-64" y="-110" width="64" height="13" rx="3" fill="#4cc9f0" stroke="${INK}" stroke-width="3"/>
                  <path d="M-48 -110 V-97 M-32 -110 V-97 M-16 -110 V-97" stroke="${INK}" stroke-width="1.6" opacity=".55"/>
                  <path d="M-60 -106 H-40" stroke="#fff" stroke-width="2" stroke-linecap="round" opacity=".7"/>
                </g>

                <rect x="22" y="-120" width="10" height="40" rx="4" fill="#ff8c42" stroke="${INK}" stroke-width="3"/>

                <rect x="-54" y="-84" width="108" height="40" rx="14" fill="#ffd23f"/>
                <g clip-path="url(#hull)">
                  <rect x="-60" y="-64" width="120" height="9" fill="#ff5d8f"/>
                  <rect x="-60" y="-52" width="120" height="10" fill="#f2b705" opacity=".55"/>
                </g>
                <rect x="-54" y="-84" width="108" height="40" rx="14" fill="none" stroke="${INK}" stroke-width="3.5"/>
                <circle class="led" cx="-38" cy="-74" r="3.6" fill="#3ddc97" stroke="${INK}" stroke-width="1.6"/>
                <circle class="led" cx="-27" cy="-74" r="3.6" fill="#ff5d8f" stroke="${INK}" stroke-width="1.6"/>
                <path d="M14 -76 H40 M14 -70 H40" stroke="${INK}" stroke-width="2.6" stroke-linecap="round" opacity=".5"/>

                <g transform="translate(27 -134)">
                  <g class="head">
                    <g transform="translate(0 -18)">
                      <g class="antenna">
                        <path d="M0 0 L6 -22" stroke="${INK}" stroke-width="3" stroke-linecap="round"/>
                        <g transform="translate(6 -26)">
                          <circle class="glow" r="11" fill="#ffd23f" opacity=".45"/>
                          <circle r="5.5" fill="#ffd23f" stroke="${INK}" stroke-width="2.5"/>
                        </g>
                      </g>
                    </g>
                    <rect x="-33" y="-18" width="66" height="36" rx="15" fill="#ff5d8f" stroke="${INK}" stroke-width="3.5"/>
                    <rect x="-25" y="-13" width="20" height="4.5" rx="2.2" fill="#fff" opacity=".4"/>
                    <ellipse cx="-26" cy="10" rx="4" ry="2.4" fill="#ffb3cd"/>
                    <ellipse cx="27" cy="10" rx="4" ry="2.4" fill="#ffb3cd"/>
                    ${eye(-13)}
                    ${eye(15)}
                    <path d="M-1 12 q2.5 3 5 0" fill="none" stroke="${INK}" stroke-width="2.4" stroke-linecap="round"/>
                  </g>
                </g>
              </g>
              ${wheel(-46)}
              ${wheel(0)}
              ${wheel(46)}
            </g>

            <g class="confetti"></g>
          </svg>
          <div class="bubble" aria-hidden="true"></div>
        </div>
      </div>
      <div class="controls">
        <p class="hint">Clique le rover ou le sol · <kbd>←</kbd> <kbd>→</kbd> pour rouler · <kbd>Espace</kbd> pour sauter</p>
        <button type="button" class="flip" aria-pressed="false">🙃 À l’envers</button>
      </div>
      <p class="visually-hidden" aria-live="polite"></p>
    </div>`;

  class LostRover extends HTMLElement {
    #root = this.attachShadow({ mode: "closed" });
    #parts;
    #frame = 0;
    #last = 0;
    #clock = 0;
    #rover = { x: 150, dir: 1, speed: 0, wheel: 0, jump: 0, lift: 0, squash: 1 };
    #pupil = { x: 4, y: 0 };
    #autopilot = { driving: true, timer: 3, turn: false };
    #held = 0;
    #goal = null;
    #manualUntil = 0;
    #pointer = null;
    #pointerSeen = -Infinity;
    #bubbleUntil = 0;
    #upside = false;
    #confetti = [];
    #calm = matchMedia("(prefers-reduced-motion: reduce)");

    constructor() {
      super();
      this.#root.append(TEMPLATE.content.cloneNode(true));
      const find = selector => this.#root.querySelector(selector);
      this.#parts = {
        card: find(".card"),
        stage: find(".stage"),
        rover: find(".rover"),
        chassis: find(".chassis"),
        wheels: [...this.#root.querySelectorAll(".spin")],
        pupils: [...this.#root.querySelectorAll(".pupil")],
        shadow: find(".shadow"),
        confetti: find(".confetti"),
        bubble: find(".bubble"),
        live: find("[aria-live]"),
        flip: find(".flip")
      };

      const { stage, flip } = this.#parts;
      stage.addEventListener("keydown", this.#onKeyDown);
      stage.addEventListener("keyup", this.#onKeyUp);
      stage.addEventListener("blur", () => { this.#held = 0; });
      stage.addEventListener("click", this.#onClick);
      stage.addEventListener("pointermove", this.#onPointerMove);
      stage.addEventListener("pointerleave", () => { this.#pointer = null; });
      flip.addEventListener("click", this.#onFlip);
    }

    connectedCallback() {
      this.#last = performance.now();
      this.#frame = requestAnimationFrame(this.#tick);
    }

    disconnectedCallback() {
      cancelAnimationFrame(this.#frame);
    }

    #tick = now => {
      const dt = Math.min((now - this.#last) / 1000, .05);
      this.#last = now;
      this.#update(dt);
      this.#render();
      this.#frame = requestAnimationFrame(this.#tick);
    };

    #onKeyDown = event => {
      const steering = { ArrowLeft: -1, ArrowRight: 1 }[event.key];
      if (steering) {
        event.preventDefault();
        this.#held = steering;
      } else if ([" ", "Enter", "ArrowUp"].includes(event.key)) {
        event.preventDefault();
        if (!event.repeat) this.#poke();
      }
    };

    #onKeyUp = event => {
      const steering = { ArrowLeft: -1, ArrowRight: 1 }[event.key];
      if (steering === this.#held) this.#held = 0;
    };

    #onClick = event => {
      if (event.target.closest(".rover")) {
        this.#poke();
        return;
      }
      const spot = this.#toWorld(event);
      this.#goal = clamp(spot.x, MIN_X, MAX_X);
    };

    #onPointerMove = event => {
      this.#pointer = this.#toWorld(event);
      this.#pointerSeen = this.#clock;
    };

    #onFlip = () => {
      this.#upside = !this.#upside;
      this.#parts.card.classList.toggle("upside", this.#upside);
      this.#parts.flip.setAttribute("aria-pressed", String(this.#upside));
      this.#say(this.#upside ? "tout va bien" : "Ouf. Le ciel est revenu en haut.");
    };

    #toWorld(event) {
      const box = this.#parts.stage.getBoundingClientRect();
      const x = (event.clientX - box.left) / box.width * WIDTH;
      const y = (event.clientY - box.top) / box.height * HEIGHT;
      return this.#upside ? { x: WIDTH - x, y: HEIGHT - y } : { x, y };
    }

    #poke() {
      const rover = this.#rover;
      if (rover.jump === 0) rover.lift = 340;
      this.#say(pick(this.#upside ? UPSIDE_MESSAGES : MESSAGES));
      this.#burst(this.#calm.matches ? 6 : 18);
    }

    #say(text) {
      this.#parts.bubble.textContent = this.#upside ? upsideDown(text) : text;
      this.#parts.live.textContent = text;
      this.#parts.bubble.classList.add("show");
      this.#bubbleUntil = this.#clock + 2.6;
    }

    #burst(count) {
      const rover = this.#rover;
      const x = rover.x + rover.dir * 33;
      const y = ground(rover.x) - rover.jump - 178;
      for (let index = 0; index < count; index++) {
        const round = index % 3 === 0;
        const piece = document.createElementNS(SVG_NS, round ? "circle" : "rect");
        if (round) {
          piece.setAttribute("r", "3");
        } else {
          piece.setAttribute("x", "-3.5");
          piece.setAttribute("y", "-2");
          piece.setAttribute("width", "7");
          piece.setAttribute("height", "4");
        }
        piece.setAttribute("fill", pick(CONFETTI));
        this.#parts.confetti.append(piece);
        this.#confetti.push({
          piece, x, y,
          vx: random(-170, 170),
          vy: random(-360, -140),
          angle: random(0, 360),
          spin: random(-540, 540),
          life: random(.9, 1.5)
        });
      }
    }

    #drive() {
      const autopilot = this.#autopilot;
      const rover = this.#rover;
      const atEdge = (rover.dir > 0 && rover.x >= MAX_X - 1) || (rover.dir < 0 && rover.x <= MIN_X + 1);
      if (autopilot.driving && (autopilot.timer <= 0 || atEdge)) {
        autopilot.driving = false;
        autopilot.timer = random(1.2, 2.6);
        autopilot.turn = atEdge || Math.random() < .35;
        if (Math.random() < .45) this.#say(pick(this.#upside ? UPSIDE_MESSAGES : MESSAGES));
      } else if (!autopilot.driving && autopilot.timer <= 0) {
        if (autopilot.turn) rover.dir *= -1;
        autopilot.driving = true;
        autopilot.timer = random(2.5, 5.5);
      }
      return autopilot.driving ? 55 : 0;
    }

    #update(dt) {
      this.#clock += dt;
      this.#autopilot.timer -= dt;
      const rover = this.#rover;

      let cruise = 0;
      if (this.#held !== 0) {
        this.#goal = null;
        this.#manualUntil = this.#clock + 4;
        rover.dir = this.#held * (this.#upside ? -1 : 1);
        cruise = 95;
      } else if (this.#goal !== null) {
        const gap = this.#goal - rover.x;
        this.#manualUntil = this.#clock + 4;
        if (Math.abs(gap) < 3) {
          this.#goal = null;
        } else {
          rover.dir = Math.sign(gap);
          cruise = Math.min(95, Math.abs(gap) * 3);
        }
      } else if (this.#clock >= this.#manualUntil && !this.#calm.matches) {
        cruise = this.#drive();
      }

      rover.speed += (cruise - rover.speed) * Math.min(1, dt * 5);
      rover.x = clamp(rover.x + rover.speed * rover.dir * dt, MIN_X, MAX_X);
      rover.wheel = (rover.wheel + rover.speed * dt / 14 * DEGREES) % 360;

      if (rover.lift !== 0 || rover.jump > 0) {
        rover.lift -= 1100 * dt;
        rover.jump += rover.lift * dt;
        rover.squash = 1.06;
        if (rover.jump <= 0) {
          rover.jump = 0;
          rover.lift = 0;
          rover.squash = .78;
        }
      }
      rover.squash += (1 - rover.squash) * Math.min(1, dt * 9);

      this.#confetti = this.#confetti.filter(bit => {
        bit.life -= dt;
        if (bit.life <= 0) {
          bit.piece.remove();
          return false;
        }
        bit.vy += 700 * dt;
        bit.x += bit.vx * dt;
        bit.y += bit.vy * dt;
        bit.angle += bit.spin * dt;
        return true;
      });

      if (this.#clock > this.#bubbleUntil) this.#parts.bubble.classList.remove("show");
    }

    #render() {
      const rover = this.#rover;
      const parts = this.#parts;
      const floor = ground(rover.x);
      const top = floor - rover.jump;
      const tilt = Math.atan((ground(rover.x + 40) - ground(rover.x - 40)) / 80) * DEGREES;
      const bob = rover.speed > 5 && rover.jump === 0 ? Math.sin(this.#clock * 20) * 1.3 : 0;

      parts.rover.setAttribute("transform", `translate(${rover.x.toFixed(2)} ${top.toFixed(2)}) rotate(${tilt.toFixed(2)}) scale(${rover.dir} 1)`);
      parts.chassis.setAttribute("transform", `translate(0 ${bob.toFixed(2)}) scale(${(2 - rover.squash).toFixed(3)} ${rover.squash.toFixed(3)})`);
      for (const spin of parts.wheels) spin.setAttribute("transform", `rotate(${rover.wheel.toFixed(1)})`);

      const lifted = Math.min(rover.jump / 160, .6);
      parts.shadow.setAttribute("cx", rover.x.toFixed(2));
      parts.shadow.setAttribute("cy", (floor + 3).toFixed(2));
      parts.shadow.setAttribute("rx", (58 * (1 - lifted)).toFixed(2));
      parts.shadow.setAttribute("opacity", (.35 * (1 - lifted)).toFixed(2));

      let look = { x: 4, y: 0 };
      if (this.#pointer && this.#clock - this.#pointerSeen < 3) {
        const dx = (this.#pointer.x - (rover.x + rover.dir * 27)) * rover.dir;
        const dy = this.#pointer.y - (top - 135);
        const distance = Math.hypot(dx, dy) || 1;
        look = { x: dx / distance * 4.5, y: dy / distance * 4.5 };
      }
      this.#pupil.x += (look.x - this.#pupil.x) * .2;
      this.#pupil.y += (look.y - this.#pupil.y) * .2;
      for (const pupil of parts.pupils) pupil.setAttribute("transform", `translate(${this.#pupil.x.toFixed(2)} ${this.#pupil.y.toFixed(2)})`);

      parts.bubble.style.left = `${clamp(rover.x / WIDTH * 100, 15, 85)}%`;
      parts.bubble.style.top = `${((top - 188) / HEIGHT * 100).toFixed(2)}%`;

      for (const bit of this.#confetti) {
        bit.piece.setAttribute("transform", `translate(${bit.x.toFixed(1)} ${bit.y.toFixed(1)}) rotate(${bit.angle.toFixed(0)})`);
        bit.piece.setAttribute("opacity", Math.min(1, bit.life * 2).toFixed(2));
      }
    }
  }

  customElements.define("lost-rover", LostRover);
})();