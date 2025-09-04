using UnityEngine;
using System.Collections;

public class DustStormWind : MonoBehaviour
{
    public Transform player;
    public float pushForce = 2f;
    public float pushInterval = 4f;
    public float gustDuration = 1.5f;
    public Vector3 windDirection = Vector3.right;
    public float turbulenceAmount = 10f;

    public AudioSource windAudioSource; // Assign in Inspector
    public AudioClip windLoopClip;      // Continuous wind audio

    private float timer;
    private bool isGusting = false;

    private void Start()
    {
        // Start looping wind audio
        if (windAudioSource != null && windLoopClip != null)
        {
            windAudioSource.clip = windLoopClip;
            windAudioSource.loop = true;
            windAudioSource.Play();
        }
    }

    private void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        if (!isGusting && timer >= pushInterval)
        {
            StartCoroutine(ApplyGust());
            timer = 0f;
        }
    }

    private IEnumerator ApplyGust()
    {
        isGusting = true;
        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            float elapsed = 0f;
            while (elapsed < gustDuration)
            {
                Vector3 randomDir = windDirection + new Vector3(
                    Random.Range(-turbulenceAmount, turbulenceAmount),
                    0,
                    Random.Range(-turbulenceAmount, turbulenceAmount)
                ).normalized * 0.1f;

                rb.AddForce(randomDir * pushForce, ForceMode.Force);
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        isGusting = false;
    }
}