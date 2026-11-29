using UnityEngine;

public class BasketController : MonoBehaviour
{
    [Header("九宮格與移動範圍")]
    public Vector3 gridCenter = Vector3.zero; // 九宮格中央位置
    public float minX = -3f;
    public float maxX = 3f;
    public float minZ = -3f;
    public float maxZ = 3f;
    public float moveSpeed = 15f;

    [Header("分數設定")]
    public int appleScore = 10;
    public int bombPenalty = -10; // 若碰到炸彈扣分或觸發事件可依需求調整

    public GameDirector director;

    void Update()
    {
        if (director != null && director.IsGameOver) return;

        // 支援滑鼠或單點觸控
        bool hasPointer = false;
        Vector2 pointerScreenPos = Vector2.zero;

        if (Input.GetMouseButton(0))
        {
            hasPointer = true;
            pointerScreenPos = Input.mousePosition;
        }
        else if (Input.touchCount > 0)
        {
            hasPointer = true;
            pointerScreenPos = Input.GetTouch(0).position;
        }

        if (hasPointer && Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(pointerScreenPos);
            Plane movePlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

            if (movePlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);
                float clampedX = Mathf.Clamp(hitPoint.x, gridCenter.x + minX, gridCenter.x + maxX);
                float clampedZ = Mathf.Clamp(hitPoint.z, gridCenter.z + minZ, gridCenter.z + maxZ);

                Vector3 targetPos = new Vector3(clampedX, transform.position.y, clampedZ);
                transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (director != null && director.IsGameOver) return;

        if (other.CompareTag("Apple"))
        {
            director?.AddScore(appleScore);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director?.AddScore(bombPenalty);
            Destroy(other.gameObject);
        }
    }
}