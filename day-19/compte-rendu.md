# Compte rendu

## Ce qui a été fait

Le [`CHANGELOG.md`](CHANGELOG.md) est généré par [git-cliff](https://git-cliff.org) à partir de l’historique du dépôt `christmas-systems`, avec la configuration [`cliff.toml`](cliff.toml). Elle part de la configuration par défaut de git-cliff, puis change une chose par commit, le changelog régénéré à chaque fois :

- le titre « Systèmes de Noël » de l’exemple de l’énoncé ;
- les sections de l’exemple (Features, Fixes, Refactor, Tests), puis Documentation et Chores pour garder toutes les mutations ;
- chaque changement sous sa section, avec sa seule description et son numéro (`#181`), sans le préfixe `feat:` ou `fix:` ;
- une ligne vide entre les versions, et `[Unreleased]` pour ce qui suit le dernier tag, comme dans [Keep a Changelog](https://keepachangelog.com) ;
- les versions et les commits rangés selon le graphe Git (`topo_order`, `topo_order_commits`), car les dates de cet historique sont fausses : 1970 pour le premier commit, puis les jours de décembre qui tournent en boucle. Les dates affichées sont celles des commits tagués, à titre indicatif.

Vérifié contre Git : `0.1.0` contient ses 41 commits, `0.2.0` ses 40 et `[Unreleased]` les 31 derniers, 112 sur 112, dans l’ordre de l’historique.

## Générer le changelog

Décompresser le dépôt de départ dans `day-19/christmas-systems/`, ignoré par Git :

```bash
unzip day-19/christmas-systems.zip -d day-19/christmas-systems -x '__MACOSX/*' '*.DS_Store'
```

Installer git-cliff (`brew install git-cliff`), puis lancer, depuis la racine du dépôt :

```bash
git cliff --config day-19/cliff.toml --repository day-19/christmas-systems -o day-19/CHANGELOG.md
```

## Comparatif des outils

Les quatre outils lisent un historique en Conventional Commits, mais pas pour le même usage : générer un changelog, préparer une livraison, ou livrer sans humain.

| Outil | Changelog | Version et tag | Publication | Où ça tourne |
|---|---|---|---|---|
| [git-cliff](https://git-cliff.org) | ✅ | ❌ | ❌ | binaire autonome, tout langage |
| [conventional-changelog](https://github.com/conventional-changelog/conventional-changelog) | ✅ | ❌ | ❌ | CLI Node |
| [commit-and-tag-version](https://github.com/absolute-version/commit-and-tag-version) | ✅ (via conventional-changelog) | ✅ | ❌ | CLI Node, en local |
| [semantic-release](https://github.com/semantic-release/semantic-release) | ✅ | ✅ | ✅ | en CI, sans humain |
| [Versionize](https://github.com/versionize/versionize) | ✅ | ✅ | ❌ | dotnet tool, en local |

- **git-cliff** génère seulement le changelog, entièrement configurable avec un `cliff.toml` (groupes, ordre, gabarit). Il garde tous les types et suit le graphe Git : le bon choix ici.
- **conventional-changelog** génère seulement le changelog, avec des presets. Essayé avec le preset `conventionalcommits` : seulement `feat` et `fix` (32 changements sur 112), lignes triées par ordre alphabétique et non chronologique, liens cassés sans URL de dépôt, section non livrée titrée `## []`.
- **commit-and-tag-version** (successeur de `standard-version`) prépare une livraison : il déduit la version des commits (`fix` → patch, `feat` → mineure, `!` → majeure), met à jour le changelog, committe et tague. Il ne pousse pas.
- **semantic-release** fait de même en CI, puis publie (npm, release GitHub…) : personne ne décide de la version.
- **Versionize**, l’équivalent .NET, prépare la prochaine livraison sans reconstruire l’historique. Essayé : une `0.3.0` calculée seule et datée du jour, avec seulement les commits après `v0.2.0`, seulement `feat` et `fix`, triés par ordre alphabétique ; il voulait aussi committer et taguer.

Les outils qui préparent ou publient une livraison créeraient de nouveaux tags et commits, alors que la mission est de reconstituer l’historique tel qu’il est : seul un générateur de changelog convient, et git-cliff est le seul des deux à tout garder sans réécrire de preset.