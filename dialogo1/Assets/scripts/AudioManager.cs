using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instância;

    private AudioSource systemSource;
    private List<AudioSource> fontesAtivas;

    private void Awake()
    {
        if (Instância == null)
        {
            Instância = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Funções de gerenciamento de áudio
    public void ReproduzirSom(AudioClip clip)
    {
        systemSource.Stop();
        systemSource.clip = clip;
        systemSource.Play();
    }

    public void StopSound()
    {
        systemSource.Stop();
    }

    public void PauseSound()
    {
        systemSource.Pause();
    }

    public void ResumeSound()
    {
        systemSource.UnPause();
    }

    public void PlayOneShot(AudioClip clipe)
    {
        systemSource.PlayOneShot(clipe);
    }
    
}