using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class VideoTrigger : MonoBehaviour
{
    public UnityEngine.Video.VideoPlayer videoPlayer;          // Drag your VideoPlayer here
    public RawImage screen;                  // Drag your RawImage here
    public RenderTexture videoTexture;       // Drag your VideoTexture here

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))  // Left Click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform)
                {
                    Debug.Log("✅ Clicked on video screen");
                    screen.texture = videoTexture;
                    videoPlayer.Play();
                    Debug.Log("🎬 Playing video");
                }
            }
        }
    }
}