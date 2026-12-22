using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class GunRecoil : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;
    [SerializeField, Min(0f)] private float recoilDistance = 0.075f;
    [SerializeField, Min(0.01f)] private float recoilReturnTime = 0.16f;

    private Vector3 restPosition;
    private Vector3 restScale;
    private float restViewSize;
    private float remainingTime;

    private void Awake()
    {
        restPosition = transform.localPosition;
        restScale = transform.localScale;
        restViewSize = Mathf.Tan(viewCamera.fieldOfView * Mathf.Deg2Rad * 0.5f);
    }

    public void Play()
    {
        remainingTime = recoilReturnTime;
    }

    private void LateUpdate()
    {
        // 조준 중에도 총이 화면 오른쪽 아래에 머물도록 시야각과 화면 비율에 맞춰 배치한다.
        float viewScale = Mathf.Tan(viewCamera.fieldOfView * Mathf.Deg2Rad * 0.5f) / restViewSize;
        float horizontalScale = viewScale * viewCamera.aspect / (16f / 9f);
        float recoil = Mathf.SmoothStep(0f, recoilDistance, remainingTime / recoilReturnTime);
        transform.localPosition = new Vector3(
            restPosition.x * horizontalScale, restPosition.y * viewScale, restPosition.z - recoil);
        transform.localScale = new Vector3(restScale.x * horizontalScale, restScale.y * viewScale, restScale.z);

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
    }
}
