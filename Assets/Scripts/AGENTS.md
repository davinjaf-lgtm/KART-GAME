# AGENTS.md

## Game
Top-down kart game in Unity 6 (2D). One track, one lap. Win by crossing the finish line before the timer runs out. Lose by hitting a Barrier or timing out. R restarts at any time.

## Files
- Assets/Scripts/KartController.cs: kart movement, ResetToStart()
- Assets/Scripts/GameManager.cs: timer, win, lose, restart
- Assets/Scripts/FinishLine.cs and Checkpoint.cs: lap detection
- Assets/Scripts/Tuning.cs: every number lives here
- Assets/Tests/EditMode: EditMode tests (BarrierLoseTest, RestartTest)

## Rules for the agent
- All numbers go in Tuning.cs.
- Do not change how the kart moves unless I ask.
- Unity uses C# 9, so no file-scoped namespaces.
- No new packages.
- Edit only the files named in the prompt.
- Use the Unity MCP tools. Never run dotnet or the Unity command line.
- Never edit a test just to make it pass. Fix the code, or explain why the expected value was wrong.
- Plan first, then wait for my approval before Act.