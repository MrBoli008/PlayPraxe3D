using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoReturnScript : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private UIDocument mainMenu;

    private void Start()
    {
        mainMenu.rootVisualElement.style.display = DisplayStyle.None;
    }
    
    private void OnEnable()
    {
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        vp.Stop();
        vp.gameObject.SetActive(false);
        
        SceneManager.LoadScene("MainMenu");
    }
}
