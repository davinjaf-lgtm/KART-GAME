# [KART GAME]:

A top-down karting game with one track, one kart, and a lap against a countdown timer.
Built in Unity 6 as the W14 final project for Applied AI.

## Starting point
My own game. Game briefing: [Moment 1 document]

## How to run
1. Install Unity Hub and Unity 6 ([exact version, from Unity Hub > Installs]).
2. Clone this repo: `git clone [repo URL]`
3. In Unity Hub choose Add > Add project from disk, and pick the cloned folder.
4. Wait for the first import to finish, then open `Assets/SampleScene (Level1).unity`.
5. Press Play in the Game tab.

## Controls
- Arrow keys or WASD: accelerate, brake and steer
- R: restart at any time

## How to play
Cross the finish line before the timer runs out to win.
Hitting a track limit or running out of time loses. Press R to try again.

## Agent-built system
Barrier, finish and restart logic (GameManager, FinishLine, KartController), built with Cline.
Agent type: reflex. It reacts to what it senses right now (touching a barrier, touching the finish,
time reaching zero) with fixed rules. It has no memory of past laps and does not plan ahead.

## Tests
EditMode tests are in `Assets/Tests/EditMode`. Run them in Window > General > Test Runner > EditMode.
- BarrierLoseTest: hitting a barrier triggers the lose state.
- RestartTest: restart puts the kart back at the start position.

Proof that a test can fail: I changed StartPosition X to 5 in Tuning.cs and the restart test went red.
After I restored it, the test went green again. Screenshots are in `evidence/`.

## AI tools
- Code: Cline in VS Code, model nvidia/nemotron-3.5-super-vl
- Images: [image tool and model]
- Logs: Image_log.pdf, Vibe_coding_log.pdf, AI_chat_log.pdf

## Placeholders (not built or rough)
- No sound
- No menus or title screen
- One track only
- No opponent karts or opponent AI
- No career mode, assists or tuning
- No coach or braking feedback (planned, not built)
- Barrier colliders are invisible shapes placed by hand along the track edges

