using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    public AudioSource starting_song;
    public AudioSource rainy_song;
    public AudioSource icey_song;
    public AudioSource final_song;
    private AudioSource current_song;
    private AudioSource next_song;
    private PlayingState playing_state = PlayingState.Playing;

    public enum PlayingState
    {
        Playing,
        Ending,
    }

    private void Awake()
    {
        instance = this;
        current_song = starting_song;
        current_song.volume = 0;
    }

    private void FixedUpdate()
    {
        if (playing_state == PlayingState.Playing)
        {
            if(current_song == null)
            {
                return;
            }
            if(!current_song.isPlaying)
            {
                current_song.Play();
            }
            current_song.volume = Mathf.Min(current_song.volume + Time.fixedDeltaTime / 1.5f, 1);
        }
        if (playing_state == PlayingState.Ending)
        {
            if(current_song == null)
            {
                current_song = next_song;
                if(current_song != null)
                {
                    current_song.volume = 0;
                    playing_state = PlayingState.Playing;
                    next_song = null;
                }
                return;
            }
            current_song.volume = Mathf.Max(current_song.volume - Time.fixedDeltaTime / 1.5f, 0);
            if(current_song.volume <= 0)
            {
                current_song.Stop();
                current_song = next_song;
                if(current_song != null)
                {
                    current_song.volume = 0;
                }
                playing_state = PlayingState.Playing;
                next_song = null;
            }
        }
    }

    public static void EndCurrentSong()
    {
        instance.playing_state = PlayingState.Ending;
    }

    public static void PlayStartingSong()
    {
        if(instance.current_song == instance.starting_song)
        {
            return;
        }
        instance.next_song = instance.starting_song;
        EndCurrentSong();
    }

    public static void PlayRainySong()
    {
        if (instance.current_song == instance.rainy_song)
        {
            return;
        }
        instance.next_song = instance.rainy_song;
        EndCurrentSong();
    }

    public static void PlayIceySong()
    {
        if (instance.current_song == instance.icey_song)
        {
            return;
        }
        instance.next_song = instance.icey_song;
        EndCurrentSong();
    }

    public static void PlayFinalSong()
    {
        if (instance.current_song == instance.final_song)
        {
            return;
        }
        instance.next_song = instance.final_song;
        EndCurrentSong();
    }
}
