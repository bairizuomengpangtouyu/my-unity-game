using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using Unity.Tutorials.Editor;
#endif
using Unity.VisualScripting;
using UnityEngine;
using Object = UnityEngine.Object;

public class 工具 : MonoBehaviour
{
    public static 工具 实例;
    public  GameObject 闪身特效;   
    public float 特效销毁时间 = 1f;
    private static GameObject 特效Prefab缓存;
    private static float 销毁时间缓存 = 1f;
    private void Awake()
    {
        if (特效Prefab缓存 == null && 闪身特效 != null)
        {
            特效Prefab缓存 = 闪身特效;
            销毁时间缓存 = 特效销毁时间;
        }
    }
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
    public static void 播放闪身特效(Vector3 位置)
    {
        if (特效Prefab缓存 == null)
        {
            Debug.LogWarning("闪身特效 Prefab 没配置");
            return;
        }

        GameObject 特效实例 = Instantiate(特效Prefab缓存, 位置, Quaternion.identity);
        Object.Destroy(特效实例, 销毁时间缓存);
    }
    public IEnumerator 等待(float a)
    {
        yield return new WaitForSeconds(a);
    }
}
public interface I敌人
{
    float 血量 { get; set; }
    int 序号 { get; set; }
    bool 移动中 { get; set; }
    bool 移动过 {  get; set; }
}
