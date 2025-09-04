using UnityEngine;

public class InfoPanelTrigger : MonoBehaviour
{
    public GameObject infoPanelUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            infoPanelUI.SetActive(true);
    }

    public void ClosePanel()
    {
        infoPanelUI.SetActive(false);
    }
}