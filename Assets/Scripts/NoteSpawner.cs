using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class NoteSpawner : MonoBehaviour
{

    public List<NoteData> notes;

    public int noteCount;
    public float noteY = 12;
    public float spawnTime;

    public GameObject arrowC;
    public GameObject arrowDL;
    public GameObject arrowDR;
    public GameObject arrowUL;
    public GameObject arrowUR;

    private void Awake()
    {

    }
    void Start()
    {

        if (MasterLoader.Instance.noteLoader != null) notes = MasterLoader.Instance.noteLoader.beatmap.notes;

        //foreach (var note in notes)
        //{
        //    Debug.Log($"Direction: {note.direction}, Time: {note.time}");
        //}
        noteCount = 0;
        spawnTime = 12f / GameManager.instance.speed;
        //in 3s it gonna hit the line
        //w

        Debug.Log(spawnTime);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (noteCount < notes.Count)
        {
            //Debug.Log("current time:" + GameManager.instance.theMusic.time);
            //Debug.Log("note time: " + notes[0].time);

            if (GameManager.instance.theMusic.time >= (notes[noteCount].time - spawnTime))
            {
                SpawnNote(notes[noteCount]);
                noteCount++;         
            }
        }


    }

    //from loader.beatmap.notes generate the notes
    private void SpawnNote(NoteData note)
    {
        //Debug.Log("spawn note");
        var(type, noteX) = GetType(note.direction);
        //Debug.Log(type.name);
        Instantiate(type, new Vector3(noteX, 12, 0), type.transform.rotation);
    }

    private (GameObject arrow, float x) GetType(string dir)
    // Get type of the note?
    {
        switch (dir)
        {
            case "dl":
                return (arrowDL, -2);
            case "ul":
                return (arrowUL, -1);
            case "c":
                return (arrowC, -0);
            case "ur":
                return (arrowUR, 1);
            case "dr":
                return (arrowDR, 2);
        }
        return (arrowC, -4);
    }
}
