using UnityEngine;

public class GameSoundManager : MonoBehaviour
{
    [Header("References")]
    public LensController lensController;
    public AudioSource bgmSource;
    public AudioSource lensSource;
    public AudioLowPassFilter bgmFilter;

    [Header("Settings")]
    public float fadeSpeed = 3f;
    public float normalFreq = 22000f;
    public float muffledFreq = 800f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!bgmSource.isPlaying)
            bgmSource.Play();
        if(!lensSource.isPlaying)
            lensSource.Play();
        lensSource.volume = 0f;
        bgmFilter.cutoffFrequency = normalFreq;
    }

    // Update is called once per frame
    void Update()
    {
        if(lensController == null) return;

        if (lensController.isLensActive)
        {
            bgmFilter.cutoffFrequency = Mathf.Lerp(bgmFilter.cutoffFrequency, muffledFreq, Time.deltaTime * fadeSpeed);
            lensSource.volume = Mathf.Lerp(lensSource.volume, 1f, Time.deltaTime * fadeSpeed);
        }
        else
        {
            bgmFilter.cutoffFrequency = Mathf.Lerp(bgmFilter.cutoffFrequency, normalFreq, Time.deltaTime * fadeSpeed);
            lensSource.volume = Mathf.Lerp(lensSource.volume, 0f, Time.deltaTime * fadeSpeed);
        }
    }
}
