using UnityEngine;
using System.Collections;
using static 工具;
public class 武器枪 : MonoBehaviour
{
    public float 角度偏移 = 0f;
    public float 射击速度=10;
    public GameObject 子弹;
    public Transform 生成坐标;

    private void Start()
    {
        
    }
    private void Update()
    {
        Vector3 鼠标位置 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.rotation = Quaternion.Euler(0, 0, 向量转角度(transform.position, 鼠标位置));
        if (检测.阶段==1)
        {
            移动();
        }
    }
    public void 移动()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Vector3 鼠标位置 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            GameObject 生成的子弹 = 生成(子弹, 生成坐标.position);
            float 枪角度 = transform.localEulerAngles.z;
            Vector2 子弹方向 = 鼠标位置 - transform.position;
            for (; Mathf.Abs(子弹方向.x) > 2 || Mathf.Abs(子弹方向.y) > 2;)
            {
                子弹方向.x /= 2;
                子弹方向.y /= 2;
            }
            生成的子弹.GetComponent<Rigidbody2D>().linearVelocity = 子弹方向 * 射击速度;
            FindAnyObjectByType<检测>().回合间隔();
        }
    }
}
