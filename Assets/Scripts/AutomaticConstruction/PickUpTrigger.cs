using UnityEngine;

public class PickupTrigger : MonoBehaviour
{
    public RoboticArm roboticArm;

    private void OnTriggerEnter(Collider other)
    {
        if (roboticArm == null || roboticArm.IsBusy()) return;
        if (!other.CompareTag("Pickup")) return;

        Debug.Log("🟡 Item entered pickup zone: " + other.name);

        // If item is moving on conveyor, stop it
        if (other.TryGetComponent<ConveyorMover>(out var mover))
        {
            mover.StopMoving();
        }

        // 🛠 Instead of destroying anything, just assign to the robot:
        roboticArm.AssignItem(other.gameObject);
    }
}