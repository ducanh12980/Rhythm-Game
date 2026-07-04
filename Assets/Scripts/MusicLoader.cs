using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class MusicLoader : MonoBehaviour
{
    [SerializeField] public AudioSource musicSource; // assign in inspector OR auto-get

    private void Awake()
    {
        // Auto-assign if missing
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();
    }

    public IEnumerator LoadAudioFromPath(string audioPath)
    {
        string url = "file:///" + audioPath;

        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Audio load error: " + www.error);
                yield break;
            }

            AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
            musicSource.clip = clip;

            Debug.Log("Loaded audio from: " + audioPath);
        }
    }

    public IEnumerator LoadPreviewFromPath(string audioPath, float previewSeconds, System.Action<AudioClip> callback)
    {
        string url = "file:///" + audioPath;

        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Audio load error: " + www.error);
                yield break;
            }

            AudioClip fullClip = DownloadHandlerAudioClip.GetContent(www);


            // Make sure previewSeconds doesn't exceed the clip length
            float clipLength = fullClip.length;

            // Ensure previewSeconds does not exceed clip length
            float previewLength = Mathf.Min(previewSeconds, fullClip.length);
            int sampleCount = Mathf.FloorToInt(previewLength * fullClip.frequency);

            // Create a new AudioClip for the preview
            AudioClip previewClip = AudioClip.Create(
                fullClip.name + "_preview",
                sampleCount,
                fullClip.channels,
                fullClip.frequency,
                false
            );

            // Copy only the needed samples
            float[] samples = new float[sampleCount * fullClip.channels];
            fullClip.GetData(samples, 0);
            previewClip.SetData(samples, 0);

            // Invoke the callback
            callback?.Invoke(previewClip);

        }
    }

}
    


