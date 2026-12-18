using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static 工具;

public class 检测 : MonoBehaviour
{
    public static int 移动数= 2;
    public static bool [] 存在判定 = new bool[20];
    public static bool[] 行走判定 = new bool [20];
    public static int[] 序号 = new int [20];
    public static bool 等待 = false;
    public static bool 开始移动 = true;
    public static List<int> 可用编号;
    private float 上次转换时间 = 0f;
    private void Awake()
    {
        int 总数 = 敌人生成器.生成总数;
        if (总数 > 0)
        {
            占位.移动者 = new int[总数 / 2];
        }
    }
    private void Start()
    {
        int 总数 = 敌人生成器.生成总数;
        if (总数 > 0)
        {
            占位.移动者 = new int[总数 / 2];
        }
        打乱();
        for(int i = 0; i <占位.移动者.Length; i++)
        {
            占位.移动者[i] = 可用编号[i];
        }
    }
    private void Update()
    {
        if(Time.time-上次转换时间>3f)
        {
            上次转换时间 = Time.time;
            开始移动 = false;
            阶段转换();
            StartCoroutine(等待时间(2f));
        }
    }

    public static void 打乱()
    {
        GameObject[] 所有棋子 = GameObject.FindGameObjectsWithTag("棋子");
        int 现存人数 = 所有棋子.Length;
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
    }
    private IEnumerator 间隔1()
    {
        yield return new WaitForSeconds(3);
        检测.等待= true;
    }
    public void 阶段转换()
    {
          GameObject[] 所有棋子 = GameObject.FindGameObjectsWithTag("棋子");
        int 现存人数 = 所有棋子.Length;
        for (int i = 0; i < 所有棋子.Length; i++)
          {
              所有棋子[i].TryGetComponent<I敌人>(out var 单位数据);
              单位数据.序号 = i;
            单位数据.移动过 = false;
          }
        打乱();
            for (int i = 0; i < 占位.移动者.Length&& i < 现存人数; i++)
            {
                占位.移动者[i] = 可用编号[i];
            }
           
           打乱();
    }
    public IEnumerator 等待时间(float a)
    {
        yield return new WaitForSeconds(a);
        开始移动 = true;
    }
}

