using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class SongSelect : MonoBehaviour
{
    List<string> folders = new List<string>();

    int i = 0;
    public string currentBeatmap;
    public AudioSource currentSong;
    public string lastPlayedBeatmap = string.Empty;

    public Sprite coverSprite;
    public CoverLoader coverLoader;

    public TMP_Text songName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SongLoader();
        //Debug.Log("Current beatmap is: " + currentBeatmap);
        currentSong.loop = true;

        PreviewsLoader.Instance.OnFinishedLoading += OnLoadDone;

    }

    // Update is called once per frame
    void Update()
    { 
        if (PreviewsLoader.Instance.finishLoading)
        {
            //how to change song


            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                i++;
                if (i > folders.Count - 1)
                {
                    i = 0;
                }
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                i--;
                if (i < 0)
                {
                    i = folders.Count - 1;
                }   
            }
            currentBeatmap = folders[i];
            Debug.Log("Current Index is: " + i);


            //what happen when song changed
            if (currentBeatmap != lastPlayedBeatmap)
            {
                if (PreviewsLoader.Instance.previews.TryGetValue(currentBeatmap, out var preview))
                {
                    if (preview.previewClip != null)
                    {
                        currentSong.clip = preview.previewClip;
                        currentSong.Play();
                        songName.text = currentBeatmap;

                        coverSprite = coverLoader.LoadSpriteFromPath(preview.coverPath);
                        if (coverSprite != null)
                            coverLoader.LoadSprite(coverSprite);

                        lastPlayedBeatmap = currentBeatmap;
                        Debug.Log($"Playing preview for {currentBeatmap}");
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SelectedBeatmap.SelectedFolderName = currentBeatmap;
                SceneManager.LoadSceneAsync(2);
            }
        }
    }

    private void SongLoader()
    {
        string path = Path.Combine(Application.dataPath, "Beatmaps");
        string[] fullPaths = Directory.GetDirectories(path);

        foreach (string folder in fullPaths) 
        {
            string folderName = Path.GetFileName(folder); // e.g., "Dance!"
            folders.Add(folderName);
            Debug.Log("Loaded the beatmap: " + folder);
        }

    }
    
    void OnLoadDone()
    {
        songName.gameObject.SetActive(true);
        // Put your 1-time logic here
    }


}
