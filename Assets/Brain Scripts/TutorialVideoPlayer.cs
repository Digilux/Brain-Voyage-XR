using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Minimal video player for the tutorial videos: one Pause/Play button, no skip or scrub controls.
/// TutorialMenu calls LoadAndPlay(clip), TogglePause() and StopVideo().
/// </summary>
public class TutorialVideoPlayer : MonoBehaviour
{
    [Header("Video Player Components & Display")]
    public VideoPlayer videoPlayerComponent;   // VideoPlayer on this object
    public RawImage videoDisplayScreen;        // the "Screen" RawImage
    public RenderTexture videoRenderTexture;   // Tutorial Video Screen

    [Header("Pause Button Label (optional)")]
    public TMPro.TextMeshProUGUI pauseButtonText;   // Text (TMP) on the pause button
    public string pauseLabel = "Pause Video";
    public string resumeLabel = "Play Video";

    [Header("Pause Button Color (optional)")]
    public Button pauseButton;                                       // the Pause Button (has the Button component)
    public Color pausedColor = new Color(0.86f, 0.2f, 0.2f, 1f);    // red while paused

    private bool isPaused = false;
    private ColorBlock normalColors;      // the button's original blue colors
    private bool colorsCached = false;

    void Awake()
    {
        if (videoPlayerComponent == null)
            videoPlayerComponent = GetComponent<VideoPlayer>();

        if (videoDisplayScreen != null && videoRenderTexture != null)
            videoDisplayScreen.texture = videoRenderTexture;

        if (videoPlayerComponent != null)
            videoPlayerComponent.prepareCompleted += OnPrepared;

        if (pauseButton != null)
        {
            normalColors = pauseButton.colors;
            colorsCached = true;
        }
    }

    public void LoadAndPlay(VideoClip clip)
    {
        if (clip == null || videoPlayerComponent == null) return;

        videoPlayerComponent.Stop();
        videoPlayerComponent.source = VideoSource.VideoClip;
        videoPlayerComponent.clip = clip;

        // Make sure the clip's audio track is enabled after swapping clips at runtime
        videoPlayerComponent.controlledAudioTrackCount = 1;
        videoPlayerComponent.EnableAudioTrack(0, true);
        videoPlayerComponent.SetDirectAudioMute(0, false);

        videoPlayerComponent.Play(); // Play() prepares the clip automatically
        isPaused = false;
        UpdatePauseLabel();
    }

    public void TogglePause()
    {
        if (videoPlayerComponent == null || videoPlayerComponent.clip == null) return;

        if (isPaused)
        {
            videoPlayerComponent.Play();
            isPaused = false;
        }
        else
        {
            videoPlayerComponent.Pause();
            isPaused = true;
        }
        UpdatePauseLabel();
    }

    void UpdatePauseLabel()
    {
        if (pauseButtonText != null)
            pauseButtonText.text = isPaused ? resumeLabel : pauseLabel;

        UpdatePauseColor();
    }

    // Red while paused, original blue while playing
    void UpdatePauseColor()
    {
        if (pauseButton == null || !colorsCached) return;

        if (isPaused)
        {
            ColorBlock cb = normalColors;
            Color pressed = pausedColor * 0.85f; // slightly darker when pressed
            pressed.a = 1f;

            cb.normalColor = pausedColor;
            cb.highlightedColor = pausedColor;
            cb.selectedColor = pausedColor;
            cb.pressedColor = pressed;
            pauseButton.colors = cb;
        }
        else
        {
            pauseButton.colors = normalColors;
        }
    }

    public void StopVideo()
    {
        if (videoPlayerComponent == null) return;
        videoPlayerComponent.Stop();
        isPaused = false;
        UpdatePauseLabel();

        // Clear the screen so the previous tutorial's last frame doesn't flash
        if (videoRenderTexture != null)
        {
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = videoRenderTexture;
            GL.Clear(true, true, Color.black);
            RenderTexture.active = prev;
        }
    }

    void OnPrepared(VideoPlayer vp)
    {
        Debug.Log($"Tutorial clip: {vp.clip?.name}  Audio tracks: {vp.audioTrackCount}  Mode: {vp.audioOutputMode}");
    }

    void OnDestroy()
    {
        if (videoPlayerComponent != null)
            videoPlayerComponent.prepareCompleted -= OnPrepared;
    }
}