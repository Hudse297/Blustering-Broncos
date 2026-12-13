using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioHandler : MonoBehaviour
{
    public static AudioHandler instance;

    [SerializeField] private AudioSource soundObject;
    public AudioSource songSource;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    public void newSound(AudioClip audioClip, Vector3 position, float volume, float pitch, bool looping, bool song, float randomizeAmount)
    {
        AudioSource audioSource = Instantiate(soundObject, position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.pitch = pitch  + Random.Range(-randomizeAmount, randomizeAmount);
        if (looping) { audioSource.loop = true; }
        else { Destroy(audioSource.gameObject, audioSource.clip.length); }
        audioSource.Play();

        if (song) { songSource = audioSource; }
        print(audioClip);
    }
}
