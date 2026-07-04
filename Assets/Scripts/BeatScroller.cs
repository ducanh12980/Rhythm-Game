using UnityEngine;

public class BeatScroller : MonoBehaviour
{
    // maybe make this player settings

    public float speed;

    public bool hasStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = speed / 60f;
    }

    // Update is called once per frame
    void Update()
    {
        if (hasStarted) 
        {
            transform.position -= new Vector3(0f, speed *Time.deltaTime, 0f);
        }

    }
}
