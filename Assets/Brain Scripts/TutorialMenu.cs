using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Main page -> Tutorial_Canvas.
/// The 4 tutorial buttons and To Menu stay visible the whole time.
/// Pressing a tutorial button shows the video screen and plays that clip;
/// pressing another one switches clips. The pause button pauses / resumes.
/// </summary>
public class TutorialMenu : MonoBehaviour
{
    [System.Serializable]
    public class TutorialEntry
    {
        public string label;        // for your own reference in the Inspector
        public Button button;       // button on the Tutorial canvas
        public VideoClip clip;      // video this button plays
    }

    [Header("Panels")]
    public GameObject mainPagePanel;        // CoachingCardRoot
    public GameObject tutorialCanvas;       // Tutorial_Canvas
    public GameObject tutorialSelectPanel;  // SelectGroup (title, 4 buttons, To Menu) - always visible in tutorial mode
    public GameObject videoPanel;           // Tutorial Video Player - only visible while a video plays

    [Header("Navigation Buttons")]
    public Button tutorialButton;           // on Main Page
    public Button backFromSelectButton;     // To Main Menu
    [UnityEngine.Serialization.FormerlySerializedAs("stopButton")]
    public Button pauseButton;              // pauses / resumes the video (keeps it on screen)

    [Header("Tutorials")]
    public TutorialEntry[] tutorials = new TutorialEntry[4];

    [Header("Shared Video Player")]
    public TutorialVideoPlayer videoPlayer;

    void Start()
    {
        if (tutorialButton != null) tutorialButton.onClick.AddListener(ShowTutorials);
        if (backFromSelectButton != null) backFromSelectButton.onClick.AddListener(ShowMain);
        if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);

        foreach (TutorialEntry t in tutorials)
        {
            TutorialEntry entry = t; // local copy for the lambda
            if (entry != null && entry.button != null)
                entry.button.onClick.AddListener(() => PlayTutorial(entry));
        }

        // Hide the screen automatically when a video reaches the end
        if (videoPlayer != null && videoPlayer.videoPlayerComponent != null)
            videoPlayer.videoPlayerComponent.loopPointReached += OnVideoFinished;

        ShowMain();
    }

    void ShowMain()
    {
        StopTutorial();
        mainPagePanel.SetActive(true);
        tutorialCanvas.SetActive(false);
    }

    void ShowTutorials()
    {
        mainPagePanel.SetActive(false);
        tutorialCanvas.SetActive(true);
        tutorialSelectPanel.SetActive(true);
        videoPanel.SetActive(false);
    }

    void PlayTutorial(TutorialEntry entry)
    {
        if (entry.clip == null || videoPlayer == null) return;

        // Buttons stay visible; just show the screen and play
        videoPanel.SetActive(true);
        StartCoroutine(PlayNextFrame(entry.clip));
    }

    // Wait one frame so the player's Awake has run the first time its panel is shown
    IEnumerator PlayNextFrame(VideoClip clip)
    {
        yield return null;
        videoPlayer.LoadAndPlay(clip);
    }

    void StopTutorial()
    {
        if (videoPlayer != null) videoPlayer.StopVideo();
        if (videoPanel != null) videoPanel.SetActive(false);
    }

    void TogglePause()
    {
        if (videoPlayer != null) videoPlayer.TogglePause();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        StopTutorial();
    }

    void OnDestroy()
    {
        if (tutorialButton != null) tutorialButton.onClick.RemoveListener(ShowTutorials);
        if (backFromSelectButton != null) backFromSelectButton.onClick.RemoveListener(ShowMain);
        if (pauseButton != null) pauseButton.onClick.RemoveListener(TogglePause);
        foreach (TutorialEntry t in tutorials)
            if (t != null && t.button != null) t.button.onClick.RemoveAllListeners();
        if (videoPlayer != null && videoPlayer.videoPlayerComponent != null)
            videoPlayer.videoPlayerComponent.loopPointReached -= OnVideoFinished;
    }
}