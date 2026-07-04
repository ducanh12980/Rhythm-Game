using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class NoteLoader : MonoBehaviour
{
    /// <summary>
    /// Load CSV file into note data class
    /// </summary>
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public TextAsset beatmapFile; // drag your JSON file here in the Inspector
    public Beatmap beatmap;

    void Awake()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void LoadBeatmapFromPath(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("Beatmap file not found: " + filePath);
            return;
        }

        string json = File.ReadAllText(filePath);
        beatmap = JsonUtility.FromJson<Beatmap>(json);

        Debug.Log($"Loaded {beatmap.notes.Count} notes from: {filePath}");
    }


}
