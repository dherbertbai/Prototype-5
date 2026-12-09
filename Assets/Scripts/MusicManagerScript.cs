using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MusicManagerScript : MonoBehaviour
{
    public static MusicManagerScript Instance;
    
    [SerializeField]
    private MusicLibraryScript musicLibrary;
    [SerializeField]
    private AudioSource musicSource;
    
    public Slider volumeSlider;
    public float volume = 0.5f;
    public bool isMuted;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            volumeSlider.value = volume;
            DontDestroyOnLoad(gameObject);
            PlayMusic("Main");
        }
        musicLibrary = musicLibrary.GetComponent<MusicLibraryScript>();
    }

    public void PlayMusic(string trackName, float fadeDuration = 0.5f)
    {
        StartCoroutine(AnimateMusicCrossfade(musicLibrary.GetClipFromName(trackName), fadeDuration));
    }

    IEnumerator AnimateMusicCrossfade(AudioClip nextTrack, float fadeDuration = 0.5f)
    {
        Debug.Log(nextTrack.name);
        musicSource.clip = nextTrack;
        musicSource.Play();
        float percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1/ fadeDuration;
            musicSource.volume = Mathf.Lerp(1f, 0, percent)*volume;
            yield return null;
        }
        
        
        percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1/ fadeDuration;
            musicSource.volume = Mathf.Lerp(0, 1f, percent)*volume;
            yield return null;
        }
        yield return null;
    }
    
    public void ToggleMute(bool mute)
    {
        AudioListener.volume = mute?0:volume;
        Debug.Log("mute");
        isMuted = mute;
    }
    
    public void SetVolume(float desiredVolume)
    {
        volume = desiredVolume;
        if(isMuted)return;
        Debug.Log("volume");
        AudioListener.volume = desiredVolume;
        
    }

    public void Update()
    {
        musicSource.volume = volume;
    }
}
