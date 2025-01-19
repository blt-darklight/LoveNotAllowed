using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;

[System.Serializable]
public class AudioType
{
    [HideInInspector]
    public AudioSource source;
    public AudioClip clip;
    public AudioMixerGroup group;
    
    public string name;
    [Range(0f,2f)]
    public float volume = 1;
    [Range(0.1f,5f)]
    public float pitch = 1;
    public bool loop = true; 
}
