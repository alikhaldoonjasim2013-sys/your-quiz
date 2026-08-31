# Retro Quiz

A pixel-art retro-styled trivia quiz game built in Unity. Players log in, pick a stage from the lobby, and answer multiple-choice questions under a lives system, earning coins and score along the way.

## Gameplay

- **Login** – tap to start, then sign in via Apple / Google / Guest, or create an account with an email + password form (mock auth, no backend).
- **Lobby** – view profile, browse the market, check rank, adjust settings, and pick one of 3 stages before starting a run.
- **Quiz** – answer 4-choice questions with a pixel reveal transition between them. Stages scale question count (5 / 8 / 12).
  - Start with 3 lives; a wrong answer costs a life, a correct one earns +100 score and +10 coins.
  - Run ends in a **Results** screen (all questions answered) or a **Fail** screen (lives depleted).
- **Lifelines** (available from the pause menu, one use each per run):
  - **Auto Answer** – instantly answers the current question correctly.
  - **Change Question** – swaps the current question for a fresh one.
  - **50/50** – removes two incorrect choices.
- **Hints** – tapping a tile on the pixel reveal overlay spends a gem to help uncover the question early.
- Coins, gems, best score, player name, and selected stage persist between sessions via `PlayerPrefs`.

## Project structure

```
Assets/
  Retro Quiz/
    Scene/               Game scenes: 01_coverLogin, 02_Lobby, 03_GamePlay
    PNG, SVG, Font, cover, preview   Art assets and mockups
  Scenes/                Unity's default sample scene (unused by the game)
  scripts/
    Runtime/
      Core/              GameSession (persistent state), scene routing, pixel reveal & score popup FX
      Login/             LoginController
      Lobby/              LobbyController
      Gameplay/          QuizManager, QuizQuestion, QuizDatabase, AnswerButton, LifelineButton
    Editor/               Scene setup/wiring editor scripts (QuizSceneSetup*)
    QuizDatabase.asset    Question data asset
```

Scene routes (`Assets/scripts/Runtime/Core/SceneRoutes.cs`): `01_coverLogin` → `02_Lobby` → `03_GamePlay`.

## Requirements

- Unity **6000.3.19f1** (Unity 6)
- TextMesh Pro, Universal Render Pipeline, and the Input System package (all already declared in `Packages/manifest.json`)

## Getting started

1. Open the project folder in Unity Hub with editor version `6000.3.19f1`.
2. Open `Assets/Retro Quiz/Scene/01_coverLogin.unity` and press Play — this is the entry point.
3. Question content lives in `Assets/scripts/QuizDatabase.asset` — edit it in the Inspector to add/change quiz questions.

## License

No license specified.
