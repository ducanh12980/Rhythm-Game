using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NoteData
{
    public string direction;
    public float time;
}

[System.Serializable]
public class Beatmap
{
    public List<NoteData> notes;
}

[System.Serializable]
public class BeatmapPreview
{
    public AudioClip previewClip;
    public string coverPath;
}