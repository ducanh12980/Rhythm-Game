using UnityEngine;

public class FloatText : MonoBehaviour
{
    public float amplitude;
    public float frequency;

    private RectTransform rect;
    private Vector3 startPos;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        startPos = rect.anchoredPosition;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * frequency) * amplitude;
        rect.anchoredPosition = startPos + new Vector3(0, y, 0);
    }
}