using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager instance;
    public GameObject checkpoint_particles;
    public GameObject current_checkpoint_particles;

    private void Awake()
    {
        instance = this;
    }

    public static void SpawnCheckpointParticles(Vector3 position)
    {
        Destroy(instance.current_checkpoint_particles);
        GameObject game_object = Instantiate(instance.checkpoint_particles, position, Quaternion.identity);
        instance.current_checkpoint_particles = game_object;
    }
}
