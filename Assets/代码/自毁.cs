using UnityEngine;

public class 自毁 : MonoBehaviour
{
    public float 存活时间 = 3f;
    private void Start()
    {
        Destroy(this.gameObject, 存活时间);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("棋子")|| other.CompareTag("墙"))
        {
            Destroy(this.gameObject, 0);
        }
    }
}
