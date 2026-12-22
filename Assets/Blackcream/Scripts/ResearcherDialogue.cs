using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(50)]
[RequireComponent(typeof(CapsuleCollider))]
public sealed class ResearcherDialogue : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private CamRotate cameraLook;
    [SerializeField] private PlayerFire playerFire;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Text promptText;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Text speakerText;
    [SerializeField] private Text lineText;
    [SerializeField] private Text nextText;
    [SerializeField, Min(0f)] private float interactionDistance = 2f;
    [SerializeField, TextArea(2, 4)] private string[] dialogueLines =
    {
        "실험실에서 생물이 탈출했습니다.",
        "뒤쪽 복도를 지나 전투실로 들어가 탈출한 실험 생물을 모두 처치해 주세요."
    };

    private CapsuleCollider researcherCollider;
    private InputAction interactAction;
    private Font koreanFont;
    private int lineIndex = -1;
    private bool controlsPaused;
    private bool wasMoveEnabled;
    private bool wasFireEnabled;

    public Font DialogueFont => lineText.font;

    private void Start()
    {
        researcherCollider = GetComponent<CapsuleCollider>();
        interactAction = playerInput.actions.FindAction("Player/Interact", true);
        koreanFont = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "맑은 고딕", "Gulim" }, 24);
        if (koreanFont != null)
        {
            promptText.font = koreanFont;
            speakerText.font = koreanFont;
            lineText.font = koreanFont;
            nextText.font = koreanFont;
        }

        promptText.gameObject.SetActive(false);
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (gameManager.IsFinished)
        {
            promptText.gameObject.SetActive(false);
            dialoguePanel.SetActive(false);
            enabled = false;
            return;
        }

        if (lineIndex >= 0)
        {
            if (Keyboard.current?.spaceKey.wasPressedThisFrame == true ||
                Mouse.current?.leftButton.wasPressedThisFrame == true)
            {
                AdvanceDialogue();
            }

            return;
        }

        RestoreControls();
        bool canTalk = dialogueLines.Length > 0 && CanTalk();
        promptText.gameObject.SetActive(canTalk);
        if (canTalk && interactAction.WasPressedThisFrame())
        {
            BeginDialogue();
        }
    }

    private bool CanTalk()
    {
        Vector3 offset = playerInput.transform.position - transform.position;
        if (offset.sqrMagnitude > interactionDistance * interactionDistance ||
            Cursor.lockState != CursorLockMode.Locked)
        {
            return false;
        }

        // 화면 중앙에서 처음 맞은 충돌체가 연구원일 때만 대화할 수 있다.
        Transform view = cameraLook.transform;
        return Physics.Raycast(view.position, view.forward, out RaycastHit hit, Mathf.Infinity,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider == researcherCollider;
    }

    private void BeginDialogue()
    {
        wasMoveEnabled = playerMove.enabled;
        wasFireEnabled = playerFire.enabled;
        playerMove.enabled = false;
        playerFire.enabled = false;
        cameraLook.SetLookPaused(true);
        controlsPaused = true;

        lineIndex = 0;
        speakerText.text = gameObject.name;
        lineText.text = dialogueLines[lineIndex];
        promptText.gameObject.SetActive(false);
        dialoguePanel.SetActive(true);
    }

    private void AdvanceDialogue()
    {
        lineIndex++;
        if (lineIndex < dialogueLines.Length)
        {
            lineText.text = dialogueLines[lineIndex];
            return;
        }

        lineIndex = -1;
        dialoguePanel.SetActive(false);
        gameManager.ConfirmMission();
        // 다음 프레임에 조작을 복구해 마지막 대화 입력이 점프나 총알 발사로 이어지지 않게 한다.
    }

    private void RestoreControls()
    {
        if (!controlsPaused)
        {
            return;
        }

        playerMove.enabled = wasMoveEnabled;
        playerFire.enabled = wasFireEnabled;
        cameraLook.SetLookPaused(false);
        controlsPaused = false;
    }

    private void OnDisable()
    {
        if (controlsPaused && gameManager != null && !gameManager.IsFinished)
        {
            RestoreControls();
        }
    }

    private void OnDestroy()
    {
        if (koreanFont != null)
        {
            Destroy(koreanFont);
        }
    }
}
