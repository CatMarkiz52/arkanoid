using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    BallHitType,
    BlockCrashType
}
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioClip BallHit;
    public AudioClip BlockCrash;
    
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(SoundType soundType)
    {
        switch(soundType)
        {
            case SoundType.BallHitType:
            _audioSource.PlayOneShot(BallHit);
            break;
            case SoundType.BlockCrashType:
            _audioSource.PlayOneShot(BlockCrash);
            break;
        }
    }
}
