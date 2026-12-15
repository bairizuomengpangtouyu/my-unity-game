using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class 走路兵 : 工具, I敌人
{
    public int 序号 { get; set; } = 1;
    public Transform 主角;
    public Sprite 准备状态;
    public Sprite 正常状态;
    public bool 移动中 { get; set; } = false;
    public float 血量 { get; set; } = 100f;
    private SpriteRenderer 原状态;
    private BoxCollider2D 碰撞箱;
    private void Start()
    {
        GameObject 主角对象 = GameObject.FindGameObjectWithTag("主角");
        主角 = 主角对象.transform;
        碰撞箱 = GetComponent<BoxCollider2D>();
        原状态 = GetComponent<SpriteRenderer>();
        占位.占(占位.转换(transform.position));
    }
    private void Update()
    {
        if((占位.移动者1 == 序号 || 占位.移动者2 == 序号)&& 检测.阶段==1)
        {
            原状态.sprite = 准备状态;
            transform.localScale = new Vector3(0.065f, 0.065f, 0);
            碰撞箱.size = new Vector2(15f, 15f);
        }
        if (检测.阶段 == 2 && 原状态.sprite == 准备状态)
        {
            碰撞箱.size = new Vector2(0.065f, 0.065f);
            原状态.sprite = 正常状态;
            transform.localScale = new Vector3(1.35f, 1.35f, 0);
            碰撞箱.size = new Vector2(0.7f, 0.7f);
            移动();
        }
    }
    public void 移动()
    {
        if (判断(transform.position, 主角.position))
        {
            占位.去(占位.转换(transform.position));
            Vector3 a = 主角.position;
            StartCoroutine(占位.移动(transform, a, gameObject));
            占位.占(占位.转换(transform.position));
        }
        else if(!占位.是否存在(占位.转换(transform.position + new Vector3 (0,-1f,0))))
        {
            占位.去(占位.转换(transform.position));
            StartCoroutine(占位.移动(transform,transform.position + new Vector3(0, -1f, 0),gameObject));
            占位.占(占位.转换(transform.position + new Vector3(0, -1f, 0)));
        }
    }
    public bool 判断(Vector3 a, Vector3 b)
    {
        Vector2Int q = 占位.转换(a);
        Vector2Int w = 占位.转换(b);
        for (int i = 1; i < 2; i++)
        {
            Vector2Int e = q;
            e += new Vector2Int(i, -i);
            if (e == w)
            {
                return true;
            }
        }
        for (int i = 1; i < 2; i++)
        {
            Vector2Int e = q;
            e += new Vector2Int(-i, -i);
            if (e == w)
            {
                return true;
            }
        }
        return false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("主角"))
        {
            Time.timeScale = 0;
            Debug.Log("游戏结束");
            占位.占位格.Clear();
        }
        if (other.CompareTag("子弹"))
        {
            血量 -= 50;
            if (血量 <= 0)
            {
                占位.去(占位.转换(transform.position));
                Destroy(this.gameObject, 0);
                检测.现存人数--;
            }
        }
            if (other.CompareTag("刀"))
            {
                血量 -= 50;
                if (血量 <= 0)
                {
                    占位.去(占位.转换(transform.position));
                    Destroy(this.gameObject, 0);
                    检测.现存人数--;
                }
            }
    }
    IEnumerator 延迟()
    {
        yield return new WaitForSeconds(5);
    }
}
