using UnityEngine;
using UnityEngine.U2D;

using System.IO;
public class CoverLoader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadSprite(Sprite coverSprite)
    {
        GetComponent<SpriteRenderer>().sprite = coverSprite;
    }
    public Sprite LoadSpriteFromPath(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError("Image not found: " + path);
            return null;
        }

        byte[] bytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);

        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
    }

}
