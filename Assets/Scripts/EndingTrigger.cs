using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.ParticleSystem;

public class EndingTrigger : MonoBehaviour
{
    private ParticleSystem particles;
    private bool ending = false;

    private void Awake()
    {
        particles = GetComponentInChildren<ParticleSystem>();
    }

    private void FixedUpdate()
    {
        if(!ending)
        {
            return;
        }
        MainModule main = particles.main;
        main.startSize = new MinMaxCurve(main.startSize.constant + Time.fixedDeltaTime * 5);
        // Load credits scene
        if(main.startSize.constant > 50)
        {
            SceneManager.LoadScene("Credits");
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(ending)
        {
            return;
        }
        if (collision.gameObject == Player.instance.gameObject)
        {
            ending = true;
            AudioManager.PlayFragmentAudio();
        }
    }
}
