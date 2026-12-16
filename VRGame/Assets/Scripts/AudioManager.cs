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
    CARDSCAN,
    SCANERROR,
    MELEEWHOOSH,
    ZOMBIEDEATH
}

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;

    [Header("Footstep Variations")]
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float footstepMinPitch = 0.92f;
    [SerializeField] private float footstepMaxPitch = 1.08f;

    [Header("Melee Whoosh Variations")]
    [SerializeField] private AudioClip[] whooshClips;
    [SerializeField] private float whooshMinPitch = 0.90f;
    [SerializeField] private float whooshMaxPitch = 1.12f;

    private static AudioManager instance;
    private AudioSource audioSource;
    private int lastFootstepIndex = -1;
    private int lastWhooshIndex = -1;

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
            instance.PlayRandomClip(instance.footstepClips, ref instance.lastFootstepIndex, instance.footstepMinPitch, instance.footstepMaxPitch, volume);
            return;
        }

        if (sound == SoundType.MELEEWHOOSH && instance.whooshClips != null && instance.whooshClips.Length > 0)
        {
            instance.PlayRandomClip(instance.whooshClips, ref instance.lastWhooshIndex, instance.whooshMinPitch, instance.whooshMaxPitch, volume);
            return;
        }

        // Reset pitch to normal for all single-clip sounds
        instance.audioSource.pitch = 1f;
        instance.audioSource.PlayOneShot(instance.soundList[(int)sound], volume);
    }

    private void PlayRandomClip(AudioClip[] clips, ref int lastIndex, float minPitch, float maxPitch, float volume)
    {
        int index = Random.Range(0, clips.Length);

        if (clips.Length > 1 && index == lastIndex)
        {
            index = (index + 1) % clips.Length;
        }

        lastIndex = index;
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clips[index], volume);
    }
}