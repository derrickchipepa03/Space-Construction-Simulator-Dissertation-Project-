using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerBody;

    private float xRotation = 0f;
    private bool canLook = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        LoadSensitivity();
    }

    void Update()
    {
        if (canLook && Cursor.lockState == CursorLockMode.Locked) // Only rotate when not in menu
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            playerBody.Rotate(Vector3.up * mouseX);

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
    }

    void LoadSensitivity()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 100);
    }

    public void SetLookEnabled(bool enabled)
    {
        canLook = enabled;
    }

    public void SetSensitivity(float value)
    {
        mouseSensitivity = value;
    }
}