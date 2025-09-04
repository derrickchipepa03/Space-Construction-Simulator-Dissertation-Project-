using UnityEngine;

public class PlayerBodyHider : MonoBehaviour
{
    public GameObject playerBody; // Assign the full-body model

    void Start()
    {
        // Hide body when in first-person
        if (playerBody != null)
        {
            playerBody.layer = LayerMask.NameToLayer("Ignore Raycast");
        }
    }
}