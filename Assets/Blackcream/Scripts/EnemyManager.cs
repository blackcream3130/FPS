using UnityEngine;

public sealed class EnemyManager : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private GameManager gameManager;
    [SerializeField, Min(0.1f)] private float MIN_TIME = 1f;
    [SerializeField, Min(0.1f)] private float MAX_TIME = 4f;

    private float nextSpawnTime;

    private void Start()
    {
        if (!gameManager.WaitsForCombatEntry)
        {
            ScheduleNextSpawn();
        }
    }

    private void Update()
    {
        if (!gameManager.IsPlaying || Time.time < nextSpawnTime)
        {
            return;
        }

        Enemy enemy = Instantiate(enemyPrefab, transform.position, transform.rotation);
        enemy.SetGameManager(gameManager);
        ScheduleNextSpawn();
    }

    private void ScheduleNextSpawn()
    {
        // 생성기마다 다음 대기 시간을 독립적으로 다시 정한다.
        nextSpawnTime = Time.time + Random.Range(MIN_TIME, Mathf.Max(MIN_TIME, MAX_TIME));
    }
}
