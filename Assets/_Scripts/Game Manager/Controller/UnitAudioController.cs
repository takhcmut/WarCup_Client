using System;
using UnityEngine;

public class UnitAudioController : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip attackClip;
    public AudioClip hitClip;
    public AudioClip deathClip;
    public AudioClip spawnClip;

    [Header("Audio Source Settings")]
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0f, 1f)] public float spatialBlend = 1f; 

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }

        _audioSource.playOnAwake = false;
        _audioSource.spatialBlend = spatialBlend;
        _audioSource.volume = volume;
    }
    
    public void PlayAttackSound()
    {
        _audioSource.clip = attackClip;
        _audioSource.Play();
    }
    public void PlayHitSound()
    {
        _audioSource.clip = hitClip;
        _audioSource.Play();
    }   
    public void PlayDeathSound()
    {
        _audioSource.clip = deathClip;
        _audioSource.Play();
    }
    public void PlaySpawnSound()
    {
        _audioSource.clip = spawnClip;
        _audioSource.Play();
    }
    public void StopSound()
    {
        if (_audioSource.isPlaying)
        {
            _audioSource.Stop();
        }
    }
}
