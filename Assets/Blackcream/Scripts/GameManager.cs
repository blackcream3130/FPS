using UnityEngine;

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

    private bool missionConfirmed;

    public bool IsPlaying => currentState == GameState.Playing;
    public bool IsFinished => currentState == GameState.Clear || currentState == GameState.Fail;
    public bool WaitsForCombatEntry => combatArea != null;

    private void Start()
    {
        killCount = 0;
        currentState = WaitsForCombatEntry ? GameState.Ready : GameState.Playing;
    }

    private void Update()
    {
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

    private void Finish(GameState result)
    {
        // 게임이 끝난 뒤 들어오는 처치나 피격은 결과를 바꾸지 않는다.
        if (!IsPlaying)
        {
            return;
        }

        currentState = result;
        playerHealth.FinishGame(result == GameState.Fail);
    }
}
