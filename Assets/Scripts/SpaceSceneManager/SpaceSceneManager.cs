using UnityEngine;

public class SpaceSceneManager : MonoBehaviour
{
    public AsteroidStormManager asteroidStorm;
    public SolarFlareEffect solarFlare;

    private void Start()
    {
        InvokeRepeating(nameof(TriggerRandomStorm), 10f, 20f);
        InvokeRepeating(nameof(TriggerRandomFlare), 15f, 30f);
    }

    void TriggerRandomStorm() => asteroidStorm.TriggerStorm();
    void TriggerRandomFlare() => solarFlare.TriggerFlare();
}
