using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public float fallSpeed = 5f;
    public float destroyY = -5f; // 掉出畫面下方的高度

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }
}