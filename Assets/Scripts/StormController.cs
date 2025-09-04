using UnityEngine;

public class StormController : MonoBehaviour
{
    public ParticleSystem dustSystem;
    private ParticleSystem.VelocityOverLifetimeModule velocityModule;
    private float timer = 0f;
    private float nextChangeTime = 5f;

    void Start()
    {
        velocityModule = dustSystem.velocityOverLifetime;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextChangeTime)
        {
            // Randomize velocity direction and intensity
            float x = Random.Range(-3f, 3f);
            float y = Random.Range(0f, 1f);
            float z = Random.Range(-3f, 3f);

            velocityModule.x = new ParticleSystem.MinMaxCurve(x);
            velocityModule.y = new ParticleSystem.MinMaxCurve(y);
            velocityModule.z = new ParticleSystem.MinMaxCurve(z);

            // Randomize time until next shift
            nextChangeTime = Random.Range(4f, 10f);
            timer = 0f;
        }
    }
}