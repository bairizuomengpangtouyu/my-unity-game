using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
public class 走路主角 : 工具, I敌人
{
    public Collider2D 碰撞;
    public int 序号 { get; set; } = 100;
    public float 血量 { get; set; } = 100f;
    public bool 移动中 { get; set; } = false;
    private Vector3 目标位置;
    public float 移动距离 = 1f;
    public static bool[] 冷却 = {true,false,false,false,false,false,false,false};//{0闪身步}

    void Start()
    {
        for (int i = 0; i < 9; i++)
        {
            检测.序号[i] = 9;
        }
        for (int i = 0; i < 9; i++)
        {
            检测.存在判定[i] = true;
        }
        for (int i = 0; i < 9; i++)
        {
            检测.行走判定[i] = true;
        }
        占位.占(占位.转换(transform.position));
    }
    private void Update()
    {
        if (检测.阶段 == 2)
        {
            for(int i = 0; i < 8; i++)
            {
                冷却[i]=true;
            }
        }
            主角移动();
            闪身步();
    }
    public void 主角移动()
    {
        if (Input.GetMouseButtonDown(0))
        {
            目标位置 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            目标位置.z = 0;
            if(!占位.是否存在(new Vector2Int (Mathf.RoundToInt(目标位置.x),Mathf.RoundToInt(目标位置.y)))&& Mathf.Abs(transform.position.x-目标位置.x)<= 移动距离+0.5&& Mathf.Abs(transform.position.y - 目标位置.y) <= 移动距离+ 0.5)
            {
                占位.去(占位.转换(transform.position));
                StartCoroutine(占位.移动(transform, new Vector3(Mathf.Round(目标位置.x), Mathf.Round(目标位置.y), 目标位置.z), gameObject));
                占位.占(占位.转换(new Vector3(Mathf.Round(目标位置.x), Mathf.Round(目标位置.y), 目标位置.z)));
                FindAnyObjectByType<检测>().回合间隔();
            }
        }
    }
    public void 闪身步()
    {
        if (冷却[0])
        {
            if(Input.GetKeyDown(KeyCode.A)|| Input.GetKeyDown(KeyCode.S)|| Input.GetKeyDown(KeyCode.D)|| Input.GetKeyDown(KeyCode.W))
            {
                if (闪避判定(transform.position))
                {
                    碰撞.enabled = false;
                    StartCoroutine(无敌间隔());
                }
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                if(!占位.是否存在(占位.转换 (new Vector3 (transform.position.x-1f,transform.position.y,0))))
                {
                   占位.去(占位.转换(transform.position));
                    StartCoroutine(占位.移动(transform,new Vector3( transform.position.x-1f,transform.position.y,0), gameObject));
                    占位.占(占位.转换(new Vector3(transform.position.x - 1f, transform.position.y, 0)));
                }
            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x+1f, transform.position.y, 0))))
                {
                    占位.去(占位.转换(transform.position));
                    StartCoroutine(占位.移动(transform, new Vector3(transform.position.x+1f, transform.position.y, 0), gameObject));
                    占位.占(占位.转换(new Vector3(transform.position.x + 1f, transform.position.y, 0)));
                }
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x, transform.position.y+1f, 0))))
                {
                    占位.去(占位.转换(transform.position));
                    StartCoroutine(占位.移动(transform, new Vector3(transform.position.x, transform.position.y+1f, 0), gameObject));
                    占位.占(占位.转换(new Vector3(transform.position.x, transform.position.y + 1f, 0)));
                }
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x, transform.position.y - 1f, 0))))
                {
                    占位.去(占位.转换(transform.position));
                    StartCoroutine(占位.移动(transform, new Vector3(transform.position.x, transform.position.y - 1f, 0), gameObject));
                     占位.占(占位.转换(new Vector3(transform.position.x, transform.position.y - 1f, 0)));
                }
            }
        }
    }
    public static bool 闪避判定(Vector3 主角位置)
    {
        GameObject[] 敌人数= 判定物体(主角位置);
        int 敌人个数 = 敌人数.Length;
        for(int i = 0; i < 敌人个数; i++)
        {
            if (敌人数[i].TryGetComponent<I敌人>(out var 敌人数据))
            {
                if (Vector3.Distance(主角位置, 敌人数[i].transform.position) < 1f && 敌人数据.移动中)
                {
                    return true;
                }
            }
        }
        return false;

    }
    public static GameObject[] 判定物体(Vector3 主角位置)
    {
        int 敌人层 = LayerMask.GetMask("敌人");
        Collider2D[] 碰撞体列表 = Physics2D.OverlapCircleAll(主角位置, 3f,敌人层);
        return 碰撞体列表
            .OrderBy(c => Vector3.Distance(主角位置, c.transform.position))
            .Select(c => c.gameObject)
            .ToArray();
    }
    private IEnumerator 无敌间隔()
    {
        yield return new WaitForSeconds(1f);
        碰撞.enabled = true;
    }
}