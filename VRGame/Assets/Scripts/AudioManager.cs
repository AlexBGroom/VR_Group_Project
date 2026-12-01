using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum SoundType
{
    GUN,
    FOOTSTEP,
    ENVIRONMENT,
    INTERACTION,
    PLAYERHURT,
    ZOMBIEHURT,
    BACKGROUND,
}

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;
    private static AudioManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public static void PlaySound(SoundType sound, float volume = 1)
    {
        instance.audioSource.PlayOneShot(instance.soundList[(int)sound], volume);
        //Debug.Log((int)sound);
    }
}
