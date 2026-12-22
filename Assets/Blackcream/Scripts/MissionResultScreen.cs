using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MissionResultScreen : MonoBehaviour
{
    [SerializeField] private ResearcherDialogue researcher;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text resultTitle;
    [SerializeField] private Text speakerText;
    [SerializeField] private Text resultDialogue;
    [SerializeField] private Button restartButton;
    [SerializeField] private Text restartLabel;
    [SerializeField] private Button quitButton;
    [SerializeField] private Text quitLabel;
    [SerializeField, TextArea(2, 4)] private string clearDialogue =
        "전투실이 안전해졌습니다. 덕분에 연구소를 지켰어요. 수고하셨습니다.";
    [SerializeField, TextArea(2, 4)] private string failDialogue =
        "전투실 확보에 실패했습니다. 입구에서 장비를 정비하고 다시 시도해 주세요.";

    private float previousTimeScale;
    private bool paused;
    private bool leaving;

    private void Awake()
    {
        resultPanel.SetActive(false);
        restartButton.onClick.AddListener(Restart);
        quitButton.onClick.AddListener(Quit);
    }

    public void Show(bool isFailure)
    {
        Font font = researcher.DialogueFont;
        resultTitle.font = font;
        speakerText.font = font;
        resultDialogue.font = font;
        restartLabel.font = font;
        quitLabel.font = font;

        resultTitle.text = isFailure ? "임무 실패" : "임무 완료";
        resultTitle.color = isFailure ? new Color(1f, 0.56f, 0.5f) : new Color(0.55f, 0.94f, 0.72f);
        speakerText.text = researcher.name;
        resultDialogue.text = isFailure ? failDialogue : clearDialogue;

        previousTimeScale = Time.timeScale;
        paused = true;
        Time.timeScale = 0f;
        resultPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EventSystem.current?.SetSelectedGameObject(restartButton.gameObject);
    }

    private void Restart()
    {
        if (leaving)
        {
            return;
        }

        leaving = true;
        RestoreGameTime();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Scene scene = gameObject.scene;
#if UNITY_EDITOR
        if (scene.buildIndex < 0)
        {
            // 빌드 목록에 없는 테스트 씬도 에디터에서 다시 시작할 수 있게 한다.
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                scene.path, new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif
        SceneManager.LoadSceneAsync(scene.buildIndex);
    }

    private void Quit()
    {
        if (leaving)
        {
            return;
        }

        leaving = true;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        RestoreGameTime();
    }

    private void RestoreGameTime()
    {
        if (paused)
        {
            Time.timeScale = previousTimeScale;
            paused = false;
        }
    }
}
