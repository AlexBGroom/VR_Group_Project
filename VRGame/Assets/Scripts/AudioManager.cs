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
    CARDSCAN
}

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;

    [Header("Footstep Variations")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;

    private static AudioManager instance;
    private AudioSource audioSource;
    private int lastFootstepIndex = -1;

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
        if (sound == SoundType.FOOTSTEP && instance.footstepClips != null && instance.footstepClips.Length > 0)
        {
            int index = Random.Range(0, instance.footstepClips.Length);

            // Prevent playing the exact same clip twice in a row (when 2+ clips exist)
            if (instance.footstepClips.Length > 1 && index == instance.lastFootstepIndex)
            {
                index = (index + 1) % instance.footstepClips.Length;
            }

            instance.lastFootstepIndex = index;
            instance.audioSource.pitch = Random.Range(instance.minPitch, instance.maxPitch);
            instance.audioSource.PlayOneShot(instance.footstepClips[index], volume);
            return;
        }

        // Reset pitch to normal for all other sounds (gunshots, UI, etc.)
        instance.audioSource.pitch = 1f;
        instance.audioSource.PlayOneShot(instance.soundList[(int)sound], volume);
    }
}