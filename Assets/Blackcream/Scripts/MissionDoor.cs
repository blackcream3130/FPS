using UnityEngine;

public sealed class MissionDoor : MonoBehaviour
{
    [SerializeField, Min(0f)] private float openHeight = 3f;
    [SerializeField, Min(0.01f)] private float openSpeed = 3f;

    private Vector3 openPosition;
    private bool opening;

    private void Awake()
    {
        openPosition = transform.localPosition + Vector3.up * openHeight;
    }

    public void Open()
    {
        opening = true;
    }

    private void Update()
    {
        if (!opening)
        {
            return;
        }

        // 문과 같은 오브젝트의 충돌체가 함께 올라가 통로가 열린다.
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition, openPosition, openSpeed * Time.deltaTime);
        if (transform.localPosition == openPosition)
        {
            opening = false;
        }
    }
}
