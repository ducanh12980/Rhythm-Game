using UnityEngine;
using System.Collections;

public class MusicFadeIn : MonoBehaviour
{
    public AudioSource musicSource;
    public float fadeInDuration;
    public float maxVolume;

    void Start()
    {
        musicSource.volume = 0f;
        musicSource.Play();
        StartCoroutine(FadeInMusic());
    }

    IEnumerator FadeInMusic()
    {
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Clamp01(elapsed / fadeInDuration) * maxVolume;
            yield return null;
        }
        musicSource.volume = maxVolume;
    }
}
