using UnityEngine;
using UnityEngine.UI;

public sealed class GameManager : MonoBehaviour
{
    private enum GameState
    {
        Ready,
        Playing,
        Clear,
        Fail
    }

    [SerializeField] private GameState currentState = GameState.Ready;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private BoxCollider combatArea;
    [SerializeField] private MissionDoor missionDoor;
    [SerializeField, Min(1)] private int targetKill = 15;
    [SerializeField] private int killCount;
    [SerializeField] private Text killCountText;
    [SerializeField] private MissionResultScreen resultScreen;

    private bool missionConfirmed;
    private int displayedTargetKill;
    private Font hudFont;

    public bool IsPlaying => currentState == GameState.Playing;
    public bool IsFinished => currentState == GameState.Clear || currentState == GameState.Fail;
    public bool WaitsForCombatEntry => combatArea != null;

    private void Start()
    {
        killCount = 0;
        currentState = WaitsForCombatEntry ? GameState.Ready : GameState.Playing;
        SetUpKillCountFont();
        RefreshKillCountText();
    }

    private void Update()
    {
        if (killCountText != null && displayedTargetKill != targetKill)
        {
            RefreshKillCountText();
        }

        // 임무를 받은 플레이어가 전투실 경계를 넘으면 전투를 시작한다.
        if (currentState == GameState.Ready &&
            (missionDoor == null || missionConfirmed) &&
            combatArea.bounds.Contains(playerHealth.transform.position))
        {
            currentState = GameState.Playing;
        }
    }

    public void ConfirmMission()
    {
        if (currentState != GameState.Ready || missionConfirmed)
        {
            return;
        }

        missionConfirmed = true;
        if (missionDoor != null)
        {
            missionDoor.Open();
        }
    }

    public void RegisterKill()
    {
        if (!IsPlaying)
        {
            return;
        }

        killCount++;
        RefreshKillCountText();
        Debug.Log($"처치 수: {killCount}/{targetKill}", this);
        if (killCount >= targetKill)
        {
            Finish(GameState.Clear);
        }
    }

    public void Fail()
    {
        Finish(GameState.Fail);
    }

    private void SetUpKillCountFont()
    {
        if (killCountText == null)
        {
            return;
        }

        Font currentFont = killCountText.font;
        if (currentFont != null && currentFont.HasCharacter('제') && currentFont.HasCharacter('압'))
        {
            return;
        }

        // 한글을 지원하는 글꼴로 바꿀 때 두 HUD 표시 모두 같은 글꼴을 사용한다.
        hudFont = Font.CreateDynamicFontFromOSFont("Malgun Gothic", killCountText.fontSize);
        if (hudFont != null)
        {
            killCountText.font = hudFont;
            playerHealth.SetHudFont(hudFont);
        }
    }

    private void RefreshKillCountText()
    {
        if (killCountText == null)
        {
            return;
        }

        displayedTargetKill = targetKill;
        killCountText.text = $"제압 : {killCount} / {targetKill}";
    }

    private void OnDestroy()
    {
        if (hudFont != null)
        {
            Destroy(hudFont);
        }
    }

    private void Finish(GameState result)
    {
        // 게임이 끝난 뒤 들어오는 처치나 피격은 결과를 바꾸지 않는다.
        if (!IsPlaying)
        {
            return;
        }

        currentState = result;
        bool isFailure = result == GameState.Fail;
        playerHealth.FinishGame(isFailure);
        resultScreen?.Show(isFailure);
    }
}
