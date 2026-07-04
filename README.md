# Unity Rhythm Game (Pump It Up Inspired)

A PC rhythm game built in Unity and C# with a five-panel Pump It Up–style layout, folder-based custom beatmaps, and note spawning driven by the active audio clock.

## Key Features

* **Audio-synced note spawning:** Notes spawn from chart timestamps against `AudioSource.time`, so scroll speed and framerate do not decide *when* a note appears—only how early it is placed on the highway.
* **Custom beatmap loading:** Songs live as folders under `Assets/Beatmaps/`. Each folder supplies a JSON chart, MP3 audio, and cover art, loaded at runtime by `MasterLoader`.
* **Song select with previews:** The level selector scans beatmap folders, shows cover art, and plays an 8-second audio sample built from the full track.
* **Judgment and scoring:** Normal / Good / Perfect windows based on distance to the hit line, combo multiplier, miss tracking, and end-of-song ranks from F through S.

## Controls

| Screen | Input |
| --- | --- |
| Main menu | **Space** — start |
| Song select | **← / →** — change song, **Space** — play |
| Gameplay | Lane keys (configured per activator) — hit notes |

## Beatmap Format

Drop a new folder into `Assets/Beatmaps/` using this naming convention (folder name = song id):

```
Assets/Beatmaps/MySong/
  MySongChart.json
  MySongSong.mp3
  MySongCover.jpg
```

Chart JSON:

```json
{
  "notes": [
    { "direction": "c", "time": 3.08 },
    { "direction": "ul", "time": 6.12 }
  ]
}
```

| Field | Meaning |
| --- | --- |
| `direction` | Lane: `dl`, `ul`, `c`, `ur`, `dr` |
| `time` | Hit time in seconds from the start of the audio |

The song select menu picks up new folders automatically—no scene edits required.

## Tech Stack & Architecture

* **Engine:** Unity 6 (`6000.2.2f1`)
* **Language:** C#
* **Scenes:** `MainMenu` → `SongSelectionMenu` → `Main` (gameplay)
* **Patterns:** Singletons for shared managers (`GameManager`, `MasterLoader`, `PreviewsLoader`); event callback (`OnFinishedLoading`) so the song UI waits for previews before enabling navigation

### Notable scripts

| Script | Role |
| --- | --- |
| [`MasterLoader.cs`](Assets/Scripts/MasterLoader.cs) | Loads chart, audio, and cover for the selected song |
| [`NoteSpawner.cs`](Assets/Scripts/NoteSpawner.cs) | Spawns notes when `theMusic.time` reaches `note.time - travelTime` |
| [`MusicLoader.cs`](Assets/Scripts/MusicLoader.cs) | Loads full tracks and builds short preview clips from audio samples |
| [`GameManager.cs`](Assets/Scripts/GameManager.cs) | Score, multiplier, judgments, and results screen |
| [`SongSelect.cs`](Assets/Scripts/SongSelect.cs) | Folder scan, preview playback, and scene transition |
| [`NoteObject.cs`](Assets/Scripts/NoteObject.cs) | Per-note input, hit windows, and miss detection |

## Code Highlights

* **Spawn timing from the audio clock** — [`NoteSpawner.cs`](Assets/Scripts/NoteSpawner.cs) compares chart times to `GameManager.instance.theMusic.time` and accounts for travel time (`spawnY / scrollSpeed`) so notes reach the hit line on beat.
* **Preview sampling** — [`MusicLoader.cs`](Assets/Scripts/MusicLoader.cs) copies the first N seconds of PCM samples into a new `AudioClip` for the song menu without playing the full track.
* **Runtime asset pipeline** — [`MasterLoader.cs`](Assets/Scripts/MasterLoader.cs) resolves paths from `SelectedBeatmap` and loads JSON + MP3 + cover before gameplay starts.

## Gameplay Demo

*[Add a short GIF or screenshot here — a clip of song select or a full combo makes the repo much stronger for portfolios.]*

## Getting Started

1. Open the project in **Unity 6** (matching `ProjectSettings/ProjectVersion.txt`).
2. Open `Assets/Scenes/MainMenu.unity` and press Play.
3. Add your own songs under `Assets/Beatmaps/` using the format above.
