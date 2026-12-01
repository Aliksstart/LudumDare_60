using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AudioInfo {
    public string name;
    public AudioClip clip;
    public int priority;
}

public enum PlayMode
{
    PLAY,
    ONE_SHOTE
}

public class AudioPlayer : MonoBehaviour
{
    [SerializeField]
    private List<AudioInfo> audioInfos;
    [SerializeField]
    private AudioSource audioSource;
    public void OneShot(string clip_name)
    {
        if (!audioSource.isPlaying)
        {
            PlaySound(clip_name);
        }
    }

    public void PlaySound(string clip_name, PlayMode mode = PlayMode.ONE_SHOTE)
    {
        foreach (AudioInfo info in audioInfos)
        {
            if (info.name == clip_name)
            {
                if (mode == PlayMode.ONE_SHOTE)
                {
                    audioSource.PlayOneShot(info.clip);
                }
                else
                {
                    audioSource.clip = info.clip;
                    audioSource.Play();
                }
                break;
            }
        }
    }
    public void Click(string name)
    {
        PlaySound(name);
    }
}
