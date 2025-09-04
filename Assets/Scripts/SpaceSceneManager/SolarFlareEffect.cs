using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SolarFlareEffect : MonoBehaviour
{
    public CanvasGroup glitchOverlay;
    public PlayerMovement playerMovement;
    public float flareDuration = 3f;

    public void TriggerFlare()
    {
        StartCoroutine(SolarFlareSequence());
    }

    IEnumerator SolarFlareSequence()
    {
        playerMovement.enabled = false;
        glitchOverlay.alpha = 1;
        glitchOverlay.blocksRaycasts = true;

        yield return new WaitForSeconds(flareDuration);

        glitchOverlay.alpha = 0;
        glitchOverlay.blocksRaycasts = false;
        playerMovement.enabled = true;
    }
}