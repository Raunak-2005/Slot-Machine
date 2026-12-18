# Slot Machine (Unity)

▶ Play in browser: (https://raunak-2005.github.io/Slot-Machine/Builds/WebGL/)

## Game Overview

A classic slot machine built in Unity 6 (6000.3).

- Pick a bet (10 / 20 / 50 / 100) in the panel on the right to spin the lever which animates on every spin.
- Bets you can't afford are greyed out.
- Win when all three slots show the same symbol.
- Payout = bet × symbol multiplier.

| Symbol | Weight (chance per item) | Payout |
| ------ | ------------------------ | ------ |
| Seven  | 10%                      | 100×   |
| BAR    | 20%                      | 25×    |
| Bell   | 30%                      | 10×    |
| Cherry | 40%                      | 6×     |

Simulated over 100,000 spins (Slot > Simulate 100,000 Spins): hit rate = 9.89%, RTP = 95.75%

## How to Run the WebGL Build

1. Clone the repo.
2. Browsers block WebGL from local files, so serve the folder:
   `cd Build/WebGL` then `python -m http.server 8000`
3. Open http://localhost:8000
   (Or open the project in Unity 6000.3, open Assets/Scenes/MainGame, press Play.)

## Bonus Features

- Paytable popup generated from symbol data (always matches the payouts)
- Lever animation and win pulse animation
- Seedable RNG and an editor simulator to verify fairness (hit rate / RTP)
- Refill when the player runs out of credits
- Quit button hidden on Web Build
- Custom Font used from Google (https://www.dafont.com/minecraft.font)

## Approach

- **Result first, animation second.**
  SpinResultGenerator picks the outcome with weighted RNG before the slots actually move so only that result is visualised keeping logic fair, testable, and independent of frame rate or animation.
- **Separation of parts.**
  - SymbolData (ScriptableObject): symbol config, easily changable without code
  - SpinResultGenerator / WinEvaluator / Wallet: pure C# logic, no Unity visuals
  - ReelController: animation only
  - SlotMachineController: conducts the spin
  - SlotUIView / PaytablePopup: mainly for presentation and is driven by events
- **Slot animation.**
  Each slot is a masked strip of 4 recycled symbols (no runtime allocation while spinning).
  It accelerates, spins at constant speed, then eases out
  with a small overshoot. The stop duration is calculated so the slowdown starts at exactly the spin speed, and the final position snaps to the grid.
- **Fairness.**
  Weighted random selection with System.Random is used.
  A fixed seed can be enabled for reproducible testing.
  Weights and payouts were tuned with the simulator.

## Project Structure

Assets/Scripts (Editor/ for tool for simulator to tune parameters)
Assets/Prefabs
Assets/Animations
Assets/UI
Assets/Data
Assets/Scenes
Assets/TextMesh Pro
Assets/Settings
Builds/WebGL
