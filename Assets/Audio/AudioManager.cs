using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioType[] AudioTypes;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        foreach (AudioType type in AudioTypes)
        {
            type.source = gameObject.AddComponent<AudioSource>();
            type.source.clip = type.clip;
            type.source.name = type.name ;
            type.source.volume = type.volume;
            type.source.pitch = type.pitch;
            type.source.loop = type.loop;

            if (type.group != null)
            {
                type.source.outputAudioMixerGroup = type.group;
            }
        }
    }

    public void Play(string name)
    {
        foreach (AudioType type in AudioTypes)
        {
            if (type.name == name)
            {
                type.source.Play();
                return;
            }
        }
        Debug.LogWarning("Can't Find Audio:"+name);
    }
    
    public void Pause(string name)
    {
        foreach (AudioType type in AudioTypes)
        {
            if (type.name == name)
            {
                type.source.Pause();
                return;
            }
        }
        Debug.LogWarning("Can't Find Audio:"+name);
    }
    
    public void Stop(string name)
    {
        foreach (AudioType type in AudioTypes)
        {
            if (type.name == name)
            {
                type.source.Stop();
                return;
            }
        }
        Debug.LogWarning("Can't Find Audio:"+name);
    }
}
    