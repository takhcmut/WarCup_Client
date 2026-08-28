using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class BackgroundMusicList
{
    public BackgroundMusicState state;
    public AudioClip[] clips;
}

public class GlobalAudioManager : MonoBehaviour
{
    public static GlobalAudioManager Instance { get; private set; }
    
    [SerializeField] private List<BackgroundMusicList> musicPlaylistsData;

    private Dictionary<BackgroundMusicState, AudioClip[]> _musicPlaylists;
    private AudioSource _musicSource;
    private Coroutine _currentFadeCoroutine;
    private BackgroundMusicState _currentMusicState;
    
    public AudioSource MusicSource => _musicSource;
    public float CurrentMaxBGMVolume { get; set; }
    
    public BackgroundMusicState CurrentMusicState => _currentMusicState;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        _musicSource = gameObject.GetComponent<AudioSource>();
        _musicSource.playOnAwake = false;
        
        _musicPlaylists = new Dictionary<BackgroundMusicState, AudioClip[]>();
        foreach (var playlistData in musicPlaylistsData)
        {
            _musicPlaylists.Add(playlistData.state, playlistData.clips);
        }

        CurrentMaxBGMVolume = 1;
    }
 
    public void PlayMusic(BackgroundMusicState newState)
    {
        if (_currentMusicState == newState) return;
    
        if (_musicPlaylists.ContainsKey(newState) && _musicPlaylists[newState].Length > 0)
        {
            if (_currentFadeCoroutine != null)
            {
                StopCoroutine(_currentFadeCoroutine);
            }
            
            _currentFadeCoroutine = StartCoroutine(PlaySequentiallyAndLoop(_musicPlaylists[newState]));
            _currentMusicState = newState;
        }
    }
    
    private IEnumerator PlaySequentiallyAndLoop(AudioClip[] playlist)
    {
        if (_musicSource.isPlaying && _currentMusicState != BackgroundMusicState.None)
        {
            yield return StartCoroutine(FadeOutMusic(_musicSource, 0.5f));
        }
        
        int currentClipIndex = 0;

        while (true)
        {
            if (playlist.Length == 0)
            {
                yield break;
            }
            
            _musicSource.clip = playlist[currentClipIndex];
            
            _musicSource.Play();
            yield return StartCoroutine(FadeInMusic(_musicSource, 0.5f));
            
            yield return new WaitForSeconds(_musicSource.clip.length);
            
            currentClipIndex++;
            
            if (currentClipIndex >= playlist.Length)
            {
                currentClipIndex = 0;
            }
        }
    }
    
    private IEnumerator FadeOutMusic(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float timer = 0;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0, timer / duration);
            yield return null;
        }

        source.volume = 0;
        source.Stop();
    }

    private IEnumerator FadeInMusic(AudioSource source, float duration)
    {
        source.volume = 0;
        source.Play();

        float startVolume = 0;
        float timer = 0;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, CurrentMaxBGMVolume, timer / duration);
            yield return null;
        }

        source.volume = 1;
    }
}