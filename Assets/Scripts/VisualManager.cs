using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VisualManager : MonoBehaviour
{
    public static VisualManager instance;
    public Light2D global_light;
    public GameObject background_holder;
    public Color desired_light_color;
    public float desired_light_intensity;
    public Color desired_background_color;
    public float desired_temperature = 0;
    public Volume post_processing_volume;
    private WhiteBalance white_balance;

    private void Awake()
    {
        instance = this;
        post_processing_volume.profile.TryGet(out white_balance);
        SetNormalWeather();
        global_light.color = desired_light_color;
        global_light.intensity = desired_light_intensity;
        foreach (SpriteRenderer sprite_renderer in background_holder.GetComponentsInChildren<SpriteRenderer>())
        {
            sprite_renderer.color = desired_background_color;
        }
        white_balance.temperature.value = desired_temperature;
    }

    private void Update()
    {
        //Debug.Log("Global Light: " + global_light.color);
        //Debug.Log("Desired: " + desired_light_color);
        global_light.color = Color.Lerp(global_light.color, desired_light_color, Time.deltaTime * 0.5f);
        global_light.intensity = Mathf.Lerp(global_light.intensity, desired_light_intensity, Time.deltaTime * 0.5f);
        foreach(SpriteRenderer sprite_renderer in background_holder.GetComponentsInChildren<SpriteRenderer>())
        {
            sprite_renderer.color = Color.Lerp(sprite_renderer.color, desired_background_color, Time.deltaTime * 0.5f);
        }
        white_balance.temperature.value = Mathf.Lerp(white_balance.temperature.value, desired_temperature, Time.deltaTime * 0.5f);
    }

    private static void SetDesiredLightColor(Color32 color)
    {
        instance.desired_light_color = color;
    }

    private static void SetDesiredLightIntensity(float intensity)
    {
        instance.desired_light_intensity = intensity;
    }

    private static void SetDesiredBackgroundColor(Color32 color)
    {
        instance.desired_background_color = color;
    }

    private static void SetDesiredTemperature(float temperature)
    {
        instance.desired_temperature = temperature;
    }

    public static void SetNormalWeather()
    {
        SetDesiredLightColor(new Color32(255, 255, 255, 255));
        SetDesiredLightIntensity(1);
        SetDesiredBackgroundColor(new Color32(180, 180, 180, 255));
        SetDesiredTemperature(0);
        MusicManager.PlayStartingSong();
    }

    public static void SetRainyTransition()
    {
        SetDesiredLightColor(new Color32(180, 180, 180, 255));
        SetDesiredLightIntensity(1f);
        SetDesiredBackgroundColor(new Color32(90, 90, 90, 255));
        SetDesiredTemperature(25);
        MusicManager.EndCurrentSong();
    }

    public static void SetRainyWeather()
    {
        SetDesiredLightColor(new Color32(80, 80, 80, 255));
        SetDesiredLightIntensity(1f);
        SetDesiredBackgroundColor(new Color32(30, 30, 30, 255));
        SetDesiredTemperature(50);
        MusicManager.PlayRainySong();
    }

    public static void SetSnowyTransition()
    {
        SetDesiredLightColor(new Color32(150, 200, 200, 255));
        SetDesiredLightIntensity(0.9f);
        SetDesiredBackgroundColor(new Color32(150, 200, 200, 255));
        SetDesiredTemperature(-25);
        MusicManager.EndCurrentSong();
    }

    public static void SetSnowyWeather()
    {
        SetDesiredLightColor(new Color32(150, 200, 200, 255));
        SetDesiredLightIntensity(0.9f);
        SetDesiredBackgroundColor(new Color32(75, 100, 100, 255));
        SetDesiredTemperature(-50);
        MusicManager.PlayIceySong();
    }

    public static void SetFinalWeather()
    {
        SetDesiredLightColor(new Color32(255, 255, 255, 255));
        SetDesiredLightIntensity(0.8f);
        SetDesiredBackgroundColor(new Color32(100, 0, 50, 255));
        SetDesiredTemperature(0);
        MusicManager.PlayFinalSong();
    }

    public static void SetFinalWeatherNoMusic()
    {
        SetDesiredLightColor(new Color32(255, 255, 255, 255));
        SetDesiredLightIntensity(0.8f);
        SetDesiredBackgroundColor(new Color32(100, 0, 50, 255));
        SetDesiredTemperature(0);
        MusicManager.EndCurrentSong();
    }
}
