# AI-Animation-Studio

Turn a script into a short animated film inside Unity.

## Features
- Stock characters & locations (plug your prefabs)
- Reads `Assets/StreamingAssets/script.json`
- Loads voice files from `Assets/Resources/Voices/Character_index.wav`
- Cinemachine camera pans/zooms
- Oculus LipSync compatible (add components to prefabs)
- Unity Recorder auto-exports `FinalFilm.mp4`

## Quick Start
1. Create a new Unity **3D Core** project.
2. Copy these folders into your project.
3. Open `Assets/Scenes/MainScene.unity`.
4. Assign characters & locations in **MasterDirector**.
5. Add voices to `Resources/Voices/`.
6. Press **Play** → Recorder saves `FinalFilm.mp4`.

## GitHub Upload
```bash
git init
git add .
git commit -m "Initial AI Animation Studio"
git branch -M main
git remote add origin https://github.com/<YOUR-USER>/AI-Animation-Studio.git
git push -u origin main
