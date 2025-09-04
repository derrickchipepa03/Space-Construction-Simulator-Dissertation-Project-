using UnityEngine;
using UnityEngine.Video;

public class VideoInteraction : MonoBehaviour
{
    public UnityEngine.Video.VideoPlayer videoPlayer;
    public Renderer screenRenderer;
    public Texture blackTexture;
    public float interactionDistance = 3f;
    public Transform player;

    private bool isPlayerNear = false;
    private bool isPlaying = false;
    private bool videoFinished = false;

    void Start()
    {
        screenRenderer.material.mainTexture = blackTexture;

        videoPlayer.renderMode = VideoRenderMode.MaterialOverride;
        videoPlayer.targetMaterialRenderer = screenRenderer;
        videoPlayer.targetMaterialProperty = "_MainTex";

        videoPlayer.Stop();
        videoPlayer.loopPointReached += OnVideoFinished;

        Debug.Log("🎬 Ready: screen starts black.");
    }

    void Update()
    {
        if (videoFinished) return; // ✅ Block everything after video ends

        if (Vector3.Distance(transform.position, player.position) <= interactionDistance)
        {
            if (!isPlayerNear)
            {
                isPlayerNear = true;
                Debug.Log("👀 Player entered interaction zone.");
            }

            if (Input.GetMouseButtonDown(0)) // Left-click
            {
                ToggleVideo();
            }
        }
        else
        {
            if (isPlayerNear)
            {
                isPlayerNear = false;
                Debug.Log("🚪 Player left interaction zone.");
            }
        }
    }

    void ToggleVideo()
    {
        if (videoFinished) return; // ✅ Prevent replay after completion

        if (!isPlaying)
        {
            screenRenderer.material.mainTexture = videoPlayer.targetTexture;
            videoPlayer.Play();
            isPlaying = true;
            Debug.Log("▶️ Playing video.");
        }
        else
        {
            videoPlayer.Stop();
            screenRenderer.material.mainTexture = blackTexture;
            isPlaying = false;
            Debug.Log("⏹️ Stopped video, screen back to black.");
        }
    }

    void OnVideoFinished(UnityEngine.Video.VideoPlayer vp)
    {
        Debug.Log("🎞️ Video finished playing.");

        videoFinished = true;
        isPlaying = false;

        // ✅ Fully stop and mute the video
        videoPlayer.Stop();
        videoPlayer.SetDirectAudioMute(0, true); // Mute audio

        screenRenderer.material.mainTexture = blackTexture;
    }
}