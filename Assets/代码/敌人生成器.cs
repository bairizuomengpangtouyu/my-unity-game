using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using UnityEngine;
using static 工具;

public class 敌人生成器 : MonoBehaviour
{
    public GameObject [] 敌人=new GameObject[5];
    public static int[] 生成个数 = new int[] { 1, 1, 1, 1, 1 };
    public static int 生成总数= 生成个数.Sum();
    public static Vector3[] 生成坐标 = new Vector3[生成总数];
    void Start()
    {
        坐标生成();
        敌人生成();
    }
    private void Update()
    {
        
    }
    public void 坐标生成 ()
    {
        for(int i = 0; i < 生成总数;)
        {
            Vector3 a = new Vector3(Random.Range(-5, 6), Random.Range(7, 11));
            if (System.Array.IndexOf(生成坐标, a) == -1)
                {
                生成坐标[i] = a;
                i++;
            }
        }
    }
    public void 敌人生成()
    {
        for( int i = 0;i < 生成总数;)
        {
            for (int a = 0; a < 5; a++)
            {
                if (生成个数[a] != 0)
                {
                    GameObject 生成单位=生成(敌人[a], 生成坐标[i]);
                    if (生成单位.TryGetComponent<I敌人>(out var 单位数据))
                    {
                        单位数据.血量 = 100;
                        单位数据.序号 = i;
                    }
                    i++;
                }
            }
        }
    }
}
