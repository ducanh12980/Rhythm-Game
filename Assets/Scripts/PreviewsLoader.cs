using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PreviewsLoader : MonoBehaviour
{
    // Singleton instance
    public static PreviewsLoader Instance { get; private set; }

    public MusicLoader musicLoader;

    public Dictionary<string, BeatmapPreview> previews = new();

    public event System.Action OnFinishedLoading;
    public bool finishLoading;

    private void Awake()
    {
        finishLoading = false;
        // Ensure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private IEnumerator Start()
    {
        // Step 1: Load all songs
        LoadAllSongs();

        // Step 2: Wait for previews to finish loading
        yield return new WaitForSeconds(1f);

        // Step 3: Log everything
        LogPreviews();

        DoneLoading();
    }

    void LoadAllSongs()
    {
        string beatsFolder = Path.Combine(Application.dataPath, "Beatmaps");
        string[] folders = Directory.GetDirectories(beatsFolder);

        foreach (string folder in folders)
        {
            string folderName = Path.GetFileName(folder); // e.g., "Dance!"

            string coverFile = folderName + "Cover.jpg";
            string audioFile = folderName + "Song.mp3";

            // Correct full paths
            string coverPath = Path.Combine(Application.dataPath, "Beatmaps", folder, coverFile);
            string audioPath = Path.Combine(Application.dataPath, "Beatmaps", folder, audioFile);

            var preview = new BeatmapPreview();
            preview.coverPath = coverPath;

            StartCoroutine(musicLoader.LoadPreviewFromPath(audioPath, 8f, (previewClip) =>
            {
                preview.previewClip = previewClip;
            }));

            previews.Add(folderName, preview);
        }
    }

    public void LogPreviews()
    {
        Debug.Log("=== PREVIEW DICTIONARY CONTENTS ===");

        foreach (var kvp in previews)
        {
            string folderName = kvp.Key;
            BeatmapPreview preview = kvp.Value;

            string coverInfo = preview.coverPath ?? "No cover path";
            string clipInfo = preview.previewClip != null
                ? $"Clip loaded ({preview.previewClip.length:F2}s)"
                : "No preview clip";

            Debug.Log($"Folder: {folderName}");
            Debug.Log("Cover: " + coverInfo);
            Debug.Log("Preview: " + clipInfo);
        }

        Debug.Log("=== END OF PREVIEWS ===");
    }

    void DoneLoading()
    {
        finishLoading = true;
        OnFinishedLoading?.Invoke();   
    }

}
