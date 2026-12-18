using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
#if UNITY_EDITOR
using UnityEditor.TerrainTools;
#endif
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.RuleTile.TilingRuleOutput;
using Random = UnityEngine.Random;
using Transform= UnityEngine.Transform;
public static class 占位
{
    public static int[] 移动者;
    public static HashSet<Vector2Int> 占位格 = new();
    public static void 占(Vector2Int 占格)
    {
        占位格.Add(占格);
    }
    public static void 去(Vector2Int 去格)
    {
        占位格.Remove(去格);
    }
    public static Vector2Int 转换(Vector3 当前位置)
    {
        int x = Mathf.RoundToInt(当前位置.x);
        int y = Mathf.RoundToInt(当前位置.y);
        return new Vector2Int(x, y);
    }
    public static bool 是否存在(Vector2Int 格)
    {
        return 占位格.Contains(格);
    }
    public static bool 是否存活(int 格)
    {
        bool 存在 = Array.Exists(检测.序号, element => element == 格);
        return 存在;
    }
    public static bool 判断横(Vector3 A, Vector3 B, bool C)
    {
        Vector2Int a = 转换(A);
        Vector2Int b = 转换(B);
        Vector2Int c = a - b;
        if (C && c.x > 0)
        {
            for (int i = 1; i <= Mathf.Abs(c.x) - 1; i++)
            {
                if (是否存在(转换((new Vector3(A.x - i, A.y, A.z)))))
                {
                    return false;
                }
            }
        }
        if (C && c.x < 0)
        {
            for (int i = 1; i <= Mathf.Abs(c.x) - 1; i++)
            {
                if (是否存在(转换((new Vector3(A.x + i, A.y, A.z)))))
                {
                    return false;
                }
            }
        }
        if (!C && c.y < 0)
        {
            for (int i = 1; i <= Mathf.Abs(c.y - 1); i++)
            {
                if (是否存在(转换((new Vector3(A.x, A.y + i, A.z)))))
                {
                    return false;
                }
            }
        }
        if (!C && c.y > 0)
        {
            for (int i = 1; i <= Mathf.Abs(c.y - 1); i++)
            {
                if (是否存在(转换((new Vector3(A.x, A.y - i, A.z)))))
                {
                    return false;
                }
            }
        }
        return true;
    }
    public static bool 随机方向()
    {
        int a;
        a = Random.Range(0, 2);
        if (a == 0) { return false; }
        else
        {
            return true;
        }
    }
    public static IEnumerator 移动(Transform 棋子位置, Vector3 目标位置, GameObject 棋子)
    {
        if (棋子位置 == null || 棋子 == null) yield break;
        占位.去(占位.转换(棋子位置.position));
        棋子.TryGetComponent<I敌人>(out var 棋子数据);
        棋子数据.移动中 = true;
        int speed = 5;
        while (Vector3.Distance(棋子位置.position, 目标位置) > 0.01f)
        {
            if (棋子位置 == null || 棋子 == null) yield break;
            工具.播放闪身特效(目标位置);
            棋子位置.position = Vector3.MoveTowards(棋子位置.position, 目标位置, speed * Time.deltaTime);
            yield return null;
        }
        if (棋子位置 == null) yield break;
        棋子位置.position = new Vector3(Mathf.Round(棋子位置.position.x),Mathf.Round(棋子位置.position.y),棋子位置.position.z);
        棋子数据.移动中 = false;
            占位.占(占位.转换(棋子位置.position));
        if (棋子.CompareTag("主角"))
        {
            棋子数据.移动过 = false;
        }
    }
}
