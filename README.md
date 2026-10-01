# NieR_Automate_Hack

> Un mini-jeu de hack inspiré des séquences de piratage de **9S** dans *NieR: Automata*.  
> Développé avec **Unity 2022.3** — 3D Core.

## Aperçu

| Menu principal | En jeu |
|:--------------:|:------:|
| <img src=".github/images/menu.png" width="400"> | <img src=".github/images/ingame.png" width="400"> |

---

## Description

**NieR : HACK** recrée l'expérience des mini-jeux de hack du jeu *NieR: Automata*.  
Le joueur incarne une unité de combat qui doit détruire des vagues d'ennemis avant que le temps ne soit écoulé.  
Le jeu se compose de **3 niveaux** de difficulté croissante, chacun avec ses propres vagues d'ennemis.

---

## Installation et lancement

### Prérequis
- **Unity 2022.3** (ou version ultérieure)
- **Git** installé sur votre machine

### Cloner le projet

```bash
git clone https://github.com/SSlita/NieR_Automate_Hack.git
```

### Ouvrir dans Unity

1. Lancez **Unity Hub**
2. Cliquez sur **Open** → **Add project from disk**
3. Sélectionnez le dossier `NieR_Automate_Hack`
4. Unity charge automatiquement le projet

### Lancer le jeu

1. Dans Unity, ouvrez la scène **`MenuPrincipal`** (`Assets/Scenes/MenuPrincipal`)
2. Cliquez sur le bouton **Play** ▶ en haut de l'éditeur
3. Ou compilez le jeu via **File → Build Settings → Build**

---

## Contrôles
| Action | Touche |
|:------:|--------|
| Se déplacer | `Z` `Q` `S` `D` ou flèches directionnelles |
| Viser | Souris |
| Tirer | Clic gauche |

---

## Objectif

- Détruire tous les ennemis de la vague avant que le **timer** n'arrive à zéro
- Survivre avec vos **3 points de vie**
- Compléter les **3 niveaux** pour terminer le hack

---

## Ennemis

| Ennemi | Description |
|:------:|-------------|
| **Ennemi de base** | Se déplace vers le joueur et tire des rafales de boules oranges |
| **Ennemi statique** | Ne bouge pas mais tire des boules noires **indestructibles** |
| **Ennemi blindé** | Protégé par un bouclier blanc — vulnérable uniquement **par derrière** |

---


