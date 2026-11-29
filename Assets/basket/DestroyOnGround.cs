using UnityEngine;

public class DestroyOnGround : MonoBehaviour
{
    [Header("地板判定設定")]
    public string groundTag = "Ground";
    public float destroyDelay = 0f; // 0 代表碰到立刻消失

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(groundTag))
        {
            Destroy(gameObject, destroyDelay);
        }
    }

    // 如果地板 Collider 勾選了 Is Trigger，改用這段：
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(groundTag))
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}