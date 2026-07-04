using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.U2D;

public class MasterLoader : MonoBehaviour
{
    public static MasterLoader Instance { get; private set; }

    public NoteLoader noteLoader;
    public MusicLoader musicLoader;
    public CoverLoader coverLoader;

    public bool finishLoading;

    private void Awake()
    {
        finishLoading = false;
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator Start()
    {
        string folder = SelectedBeatmap.SelectedFolderName;
        if (folder == null || folder.Length == 0)
        {
            folder = "Dance!";
        }
        // Correct file names
        string chartFile = folder + "Chart.json";
        string audioFile = folder + "Song.mp3";
        string coverFile = folder + "Cover.jpg";

        // Correct full paths
        string chartPath = Path.Combine(Application.dataPath, "Beatmaps", folder, chartFile);
        string audioPath = Path.Combine(Application.dataPath, "Beatmaps", folder, audioFile);
        string coverPath = Path.Combine(Application.dataPath, "Beatmaps", folder, coverFile);

        // Log paths
        Debug.Log("=== MASTER LOADER PATHS ===");
        Debug.Log("Selected Folder: " + folder);
        Debug.Log("Chart Path: " + chartPath);
        Debug.Log("Audio Path: " + audioPath);
        Debug.Log("Cover Path: " + coverPath);
        Debug.Log("===========================");

        // Load chart
        noteLoader.LoadBeatmapFromPath(chartPath);
        yield return null;

        // Load audio
        yield return StartCoroutine(musicLoader.LoadAudioFromPath(audioPath));

        Sprite coverSprite = coverLoader.LoadSpriteFromPath(coverPath);
        if (coverSprite != null)
            coverLoader.LoadSprite(coverSprite);
        yield return null;

        finishLoading = true;
        Debug.Log("MasterLoader: All assets loaded successfully.");
    }
}
