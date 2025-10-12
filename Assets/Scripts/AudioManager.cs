using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    public AudioSource checkpoint_audio;
    public AudioSource dash_audio;
    public AudioSource double_jump_audio;
    public AudioSource jump_audio;
    public AudioSource fragment_audio;

    private void Awake()
    {
        instance = this;
    }

    public static void PlayCheckpointAudio()
    {
        instance.checkpoint_audio.Play();
    }

    public static void PlayDashAudio()
    {
        instance.dash_audio.Play();
    }

    public static void PlayDoubleJumpAudio()
    {
        instance.double_jump_audio.Play();
    }

    public static void PlayJumpAudio()
    {
        instance.jump_audio.Play();
    }

    public static void PlayFragmentAudio()
    {
        instance.fragment_audio.Play();
    }
}
