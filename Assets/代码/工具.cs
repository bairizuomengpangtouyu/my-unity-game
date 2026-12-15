using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class 工具 : MonoBehaviour
{
    public static float 向量转角度(Vector2 原点位置,Vector2 目标位置)
    {
        Vector3 坐标朝向 = 目标位置 - 原点位置;
        float 角度 = Mathf.Atan2(坐标朝向.y, 坐标朝向.x) * Mathf.Rad2Deg;
        do
        {
            if (角度 < 0)
            {
                角度 += 360;
            }
            else if (角度 > 360)
            {
                角度 -= 360;
            }
        } while (角度 < 0 || 角度 > 360);
        return 角度;
    }
    public static Vector2 角度转向量(float 角度)
    {
        float 弧度=角度*Mathf.Rad2Deg;
        Vector2 向量=new Vector2(Mathf.Cos(弧度),Mathf.Sin(弧度));
        return 向量;
    }
    public static GameObject 生成(GameObject 对象,Vector3 坐标)
    {
        return Instantiate(对象, 坐标, Quaternion.identity); 
    }
}
public interface I敌人
{
    float 血量 { get; set; }
    int 序号 { get; set; }
    bool 移动中 { get; set; }
}
