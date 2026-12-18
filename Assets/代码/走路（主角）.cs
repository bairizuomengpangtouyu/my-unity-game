using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
public class 走路主角 : 工具, I敌人
{
    public float 死亡延迟 = 1.5f;
    public string 结束场景名 = "GAME OVER";
    public Collider2D 碰撞;
    public int 序号 { get; set; } = 100;
    public float 血量 { get; set; } = 100f;
    public bool 移动中 { get; set; } = false;
    public bool 移动过 { get; set; } = false;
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
            主角移动();
            闪身步();
    }
    public void 主角移动()
    {
        if (Input.GetMouseButtonDown(0)&&移动过==false)
        {
            目标位置 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            目标位置.z = 0;
            if(!占位.是否存在(new Vector2Int (Mathf.RoundToInt(目标位置.x),Mathf.RoundToInt(目标位置.y)))&& Mathf.Abs(transform.position.x-目标位置.x)<= 移动距离+0.5&& Mathf.Abs(transform.position.y - 目标位置.y) <= 移动距离+ 0.5)
            {
                移动过 = true;
                上次闪身时间 = Time.time;
                StartCoroutine(占位.移动(transform, new Vector3(Mathf.Round(目标位置.x), Mathf.Round(目标位置.y), 目标位置.z), gameObject));
            }
        }
    }
    private float 上次闪身时间 = 0f;
    public void 闪身步()
    {
        if (Time.time - 上次闪身时间 < 0.5f) return;
        if (冷却[0])
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                if(!占位.是否存在(占位.转换 (new Vector3 (transform.position.x-1f,transform.position.y,0))))
                {
                    上次闪身时间 = Time.time;
                    开始无敌();
                    StartCoroutine(占位.移动(transform,new Vector3( transform.position.x-1f,transform.position.y,0), gameObject));
                }
            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x+1f, transform.position.y, 0))))
                {
                    上次闪身时间 = Time.time;
                    开始无敌();
                    StartCoroutine(占位.移动(transform, new Vector3(transform.position.x+1f, transform.position.y, 0), gameObject));
                }
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x, transform.position.y+1f, 0))))
                {
                    上次闪身时间 = Time.time;
                    开始无敌();
                    StartCoroutine(占位.移动(transform, new Vector3(transform.position.x, transform.position.y+1f, 0), gameObject));
                }
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x, transform.position.y - 1f, 0))))
                {
                    上次闪身时间 = Time.time;
                    开始无敌();
                    StartCoroutine(占位.移动(transform, new Vector3(transform.position.x, transform.position.y - 1f, 0), gameObject));
                }
            }
        }
    }
    void 开始无敌()
    {
        碰撞.enabled = false; // 关闭碰撞，实现无敌
        StartCoroutine(无敌间隔());
    }
    private IEnumerator 无敌间隔()
    {
        yield return new WaitForSeconds(0.5f);
        碰撞.enabled = true;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("棋子"))
        {
            StartCoroutine(死亡流程());
        }
    }
    private IEnumerator 死亡流程()
    {
        占位.占位格.Clear();
        var 渲染 = GetComponent<SpriteRenderer>();
        if (渲染 != null) 渲染.color = Color.red;
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(死亡延迟);
        Time.timeScale = 1;
        SceneManager.LoadScene(结束场景名);
    }
}