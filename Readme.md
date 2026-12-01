**⚠️ AI Disclaimer:** Generative AI was used to assist with creating the 3D model, textures, sounds, and C# codebase for this mod.

# 🌊 Leviathan SSGN (v1.2.0)

**Framework:** BepInEx 5.4.x
**Game:** Nuclear Option

## 📖 Overview

**Leviathan** adds a playable 192 m heavy missile submarine to Nuclear Option. Spawn it from carriers or coastal bases, dive under the waves to hunt ships with torpedoes, then surface and empty 30 vertical silos at targets hundreds of kilometres away — all from a detailed control room with live working displays.

Price: **$820m**. Full specs and weapon data are in `Leviathan_Documentation.pdf`.

## ⚙️ Features

* **Surface / dive** — gear up = surfaced (deck clear of the water, all weapons free), gear down = submerged (no radar return, torpedoes only).
* **Real depth control** — 18 to 320 m, the keel stays clear of the sea bed, obstacles ahead are reported.
* **30 deck silos in three blocks of 10** — each block takes its own missile type. One trigger press opens one door; quick presses queue doors and the rounds leave one by one.
* **6 fictional silo weapons** — BR-30 Barracuda cruise missile, MR-80 Marlin and SF-22 Swordfish (hypersonic) anti-ship missiles, PD-39 Poseidon ballistic missile, AB-48 Albatross long-range SAM, PR-6 Piranha loitering munition.
* **8 bow torpedo tubes** — MK-53 Mako (70 kn) and OC-65 Orca (heavy, 40 km). Torpedoes avoid rocks and the bottom and rise to hit at the waterline; 2–3 hits sink a warship.
* **Sail SAM launcher** — GL-9 Gull IR missiles for self-defence.
* **Stores and reloads** — 16 reserve torpedoes and 12 SAMs reload at sea; silos reload only at your base or next to a friendly ship.
* **Missiles follow terrain and the sea**, keep the launcher's momentum, and use lead pursuit in the terminal phase.
* **Weapon camera** — chase view of your weapons in flight on the helm monitor (speed, Mach, altitude/depth, range, time to go, target box); arrow buttons switch between weapons.
* **Control room** — helm, ballast, sonar, combat and engineering stations; live attitude, depth, propulsion, silo, tactical and navigation displays. The game HUD hides in the cockpit.
* **Sound** — screws, sea wash, interior hum, sonar ping, door hydraulics, torpedo and missile launches.
* **Safe ejection** — an abandoned boat stays afloat; hangar spawn on keel blocks; top-view map icon.

## 🎮 Controls

| Key | Action |
|---|---|
| **G** (gear up / down) | Surface / dive |
| **Q / E** (hold) | Rise / go deeper |
| **A / D** | Rudder (game yaw/roll axes also work) |
| **Throttle / Brake** | Speed / astern |
| **Fire** | Open the next silo door / fire a tube |
| **LMB on arrows** under the weapon-camera monitor | Previous / next weapon in flight |

Keys and options can be changed in `BepInEx/config/ddsd.leviathan.cfg` (DepthRate, SpeedScale, TorpedoPower, HideHudInCockpit…).

## 📥 Installation

1. Install **BepInEx 5.4.x** for Nuclear Option (if you haven't already).
2. Download `Leviathan_v1.2.0.zip` from Releases.
3. Copy `Leviathan.dll` into `Nuclear Option/BepInEx/plugins/` (do not leave the zip inside `plugins`).
4. Start the game — the Leviathan appears in carrier and naval base hangars.

## 🔗 Links

* **Releases:** https://github.com/nonze-inz8/Leviathan/releases/tag/v1.2.0

## 📝 Credits

* Control-panel knobs and switches: "Aircraft Knobs and Dials" by StratoArt (CC-BY-4.0).
* Fictional vessel and weapons; real-world classes are referenced for inspiration only.

---

💬 **Feedback:** found a bug or have an idea? Open an issue and attach `BepInEx/LogOutput.log` — it helps a lot.
