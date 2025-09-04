using UnityEngine;

public class StartSequence : MonoBehaviour
{
    public ConveyorSpawner[] spawners;
    private bool started = false;

    public void BeginSequence()
    {
        if (started) return;

        foreach (var spawner in spawners)
        {
            if (spawner != null)
            {
                spawner.SpawnItem();  // ✅ Old method: spawn one item per spawner instantly
            }
        }

        started = true;
        Debug.Log("✅ Start Sequence triggered!");
    }
}