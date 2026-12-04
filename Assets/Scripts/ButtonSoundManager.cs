using UnityEngine;
using UnityEngine.UI;

public class ButtonSoundManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Sound Effects")]
    public AudioClip rerollSound;
    public AudioClip nextSound;
    public AudioClip backSound;
    public AudioClip startBattleSound;

    public void PlayRerollSound()
    {
        PlaySound(rerollSound);
    }

    public void PlayNextSound()
    {
        PlaySound(nextSound);
    }

    public void PlayBackSound()
    {
        PlaySound(backSound);
    }

    public void PlayStartBattleSound()
    {
        PlaySound(startBattleSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}