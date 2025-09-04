using UnityEngine;

public class ResourceGathering : MonoBehaviour
{
    public LayerMask resourceLayer;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 5f, resourceLayer))
            {
                ResourceNode node = hit.collider.GetComponent<ResourceNode>();
                if (node != null)
                {
                    node.Gather();
                }
            }
        }
    }
}