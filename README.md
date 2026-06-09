# Patrons Collab

A Unity 6 third-person 3D game project set up for team collaboration via GitHub.

## Requirements

| Tool | Version |
|------|---------|
| Unity | **6000.0.39f1** (install via Unity Hub) |
| Git | 2.x |
| Git LFS | Latest ([git-lfs.com](https://git-lfs.com/)) |

## First-time setup (every collaborator)

1. **Clone the repo** (after you connect GitHub):
   ```bash
   git clone <your-repo-url>
   cd patrons-collab
   ```

2. **Install Git LFS** (one-time per machine):
   ```bash
   git lfs install
   git lfs pull
   ```

3. **Open in Unity Hub** → Add → select this folder → open with **Unity 6000.0.39f1**.

4. **Create the playground scene** (first open only):
   - Menu: **Patrons Collab → Create Playground Scene**
   - This builds `Assets/_Project/Scenes/Main.unity` with a player, ground, camera, and lighting.

5. **Press Play** — move with WASD / left stick, look with mouse / right stick, jump with Space / A (South), sprint with Shift / left-stick press.

## Project structure

```
Assets/
  _Project/
    Animations/     # Humanoid animation clips & controllers
    Art/            # Models, textures, environment art
    Audio/          # Music & SFX
    Input/          # Input Actions (gamepad + keyboard)
    Materials/      # Shared materials
    Prefabs/        # Reusable prefabs (player, props, etc.)
    Scenes/         # Game scenes (Main.unity created via menu)
    Scripts/
      Bootstrap/    # Scene wiring
      Input/        # Input reading
      Player/       # Movement & camera
      Editor/       # Editor utilities
```

## Gamepad controls

| Action | Keyboard | Gamepad |
|--------|----------|---------|
| Move | WASD | Left stick |
| Look | Mouse | Right stick |
| Jump | Space | A / South |
| Sprint | Left Shift | Left stick press |

## GitHub collaboration tips

- **Always commit `.meta` files** alongside assets (Unity relies on GUIDs).
- **Use Git LFS** for binary assets — already configured in `.gitattributes`.
- **Avoid editing the same scene/prefab simultaneously** — use scene partitioning or prefab workflows to reduce merge conflicts.
- **Never commit** `Library/`, `Temp/`, `Logs/`, or `UserSettings/` (ignored via `.gitignore`).
- **Branch workflow**: feature branches → pull request → review → merge to `main`.

## Connecting to GitHub

When ready, create a repo on GitHub and run:

```bash
git remote add origin https://github.com/<org>/patrons-collab.git
git add .
git commit -m "Initial Unity project setup"
git push -u origin main
```

Ensure all collaborators run `git lfs install` before their first push/pull.

## Next steps

1. Import or create a humanoid model (FBX with rig) into `Assets/_Project/Art/`.
2. Add an Animator Controller in `Assets/_Project/Animations/`.
3. Replace the capsule placeholder with your humanoid prefab in `Assets/_Project/Prefabs/`.
4. Tune movement values on the `ThirdPersonMotor` component.
