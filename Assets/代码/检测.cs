using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static 工具;

public class 检测 : MonoBehaviour
{
    public static int  阶段 = 1;
    public static int 移动数= 2;
    public static bool [] 存在判定 = new bool[20];
    public static bool[] 行走判定 = new bool [20];
    public static int[] 序号 = new int [20];
    public static bool 等待 = false;

    public static int 现存人数 = 5;
    public static List<int> 可用编号;
    private void Start()
    {
        阶段 = 1;
        打乱();
        占位.移动者1 = 检测.可用编号[0];
        占位.移动者2 = 检测.可用编号[1];
    }
    private void Update()
    {
        if(阶段 == 2)
        { 阶段转换(); }
    }
    public static void 打乱()
    {
        检测.可用编号 = Enumerable.Range(0, 现存人数).ToList();
        for (int i = 检测.可用编号.Count - 1; i > 0; i--)
        {
            int 随机 = Random.Range(0, i + 1);
            int 临时变量 = 检测.可用编号[随机];
            检测.可用编号[随机] = 检测.可用编号[i];
            检测.可用编号[i] = 临时变量;
        }
    }
    public void 判定间隔()
    {
        StartCoroutine(间隔1());
    }
    public void 回合间隔()
    {
        StartCoroutine(间隔());
    }
    private IEnumerator 间隔()
    {
        yield return new WaitForSeconds(2f);
        阶段 = 2;
    }
    private IEnumerator 间隔1()
    {
        yield return new WaitForSeconds(3);
        检测.等待= true;
    }
    public void 阶段转换()
    {
        FindAnyObjectByType<检测>().判定间隔();
        if(检测.等待==true)
        {
            检测.等待 = false;
            if (阶段 == 2)
            {
                阶段 = 1;
                GameObject[] 所有棋子 = GameObject.FindGameObjectsWithTag("棋子");
                for(int i = 0; i < 所有棋子.Length; i++)
                {
                    所有棋子[i].TryGetComponent<I敌人>(out var 单位数据);
                    单位数据.序号 = i;
                }
                打乱();
                if (现存人数 > 1)
                {
                    占位.移动者1 = 检测.可用编号[0];
                    占位.移动者2 = 检测.可用编号[1];
                }
                else
                {
                    占位.移动者1 = 检测.可用编号[0];
                    占位.移动者2 = 100;
                }
                打乱();
                StartCoroutine(间隔());
            }
        }
        检测.等待 = false;
    }
}
