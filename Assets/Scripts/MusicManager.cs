
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource musicSource;

    [Header("Shop and Team Builder Music")]
    public AudioClip[] shopPlaylist;

    [Header("Combat Music")]
    public AudioClip[] combatPlaylist;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;

    private AudioClip[] currentPlaylist;
    private int currentSongIndex = 0;

    void Start()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        if (musicSource == null)
        {
            Debug.LogError("MusicManager needs an AudioSource!");
            return;
        }

        musicSource.playOnAwake = false;
        musicSource.loop = false;
        musicSource.volume = musicVolume;
        musicSource.spatialBlend = 0f;

        PlayShopMusic();
    }

    void Update()
    {
        if (musicSource == null || currentPlaylist == null)
            return;

        // Play the next song when the current song finishes
        if (!musicSource.isPlaying)
        {
            PlayNextSong();
        }
    }

    public void PlayShopMusic()
    {
        // Don't restart the same playlist
        if (currentPlaylist == shopPlaylist)
            return;

        currentPlaylist = shopPlaylist;
        currentSongIndex = 0;

        PlayNextSong();
    }

    public void PlayCombatMusic()
    {
        // Don't restart the same playlist
        if (currentPlaylist == combatPlaylist)
            return;

        currentPlaylist = combatPlaylist;
        currentSongIndex = 0;

        PlayNextSong();
    }

    void PlayNextSong()
    {
        if (musicSource == null)
            return;

        if (currentPlaylist == null ||
            currentPlaylist.Length == 0)
        {
            musicSource.Stop();
            return;
        }

        AudioClip song = currentPlaylist[currentSongIndex];

        // Skip missing audio clips
        if (song == null)
        {
            currentSongIndex =
                (currentSongIndex + 1) % currentPlaylist.Length;
            musicSource.Stop();
            return;
        }

        musicSource.Stop();
        musicSource.clip = song;
        musicSource.Play();

        currentSongIndex++;

        if (currentSongIndex >= currentPlaylist.Length)
        {
            currentSongIndex = 0;
        }
    }
}
