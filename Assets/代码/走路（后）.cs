using System.Collections.Generic;
using UnityEngine;

public class 走路后: 工具,I敌人
{
    public bool 移动中 { get; set; } = false;
    public int 序号 { get; set; } = 2;
    public Transform 主角;
    public float 血量 { get; set; } = 100f;
    public Sprite 准备状态;
    public Sprite 正常状态;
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
        if ((占位.移动者1 == 序号 || 占位.移动者2 == 序号)&&检测.阶段==1)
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
        if (Mathf.RoundToInt(主角.position.x) == Mathf.RoundToInt(transform.position.x) || Mathf.RoundToInt(主角.position.y) == Mathf.RoundToInt(transform.position.y))
        {
            if (Mathf.RoundToInt(主角.position.x) == Mathf.RoundToInt(transform.position.x) && 占位.判断横(transform.position, new Vector3(transform.position.x, 主角.position.y, 0), true))
            {
                占位.去(占位.转换(transform.position));
                Vector3 a = 主角.position;
                StartCoroutine(占位.移动(transform, a, gameObject));
                占位.占(占位.转换(transform.position));
            }
            if (Mathf.RoundToInt(主角.position.y) == Mathf.RoundToInt(transform.position.y) && 占位.判断横(transform.position, new Vector3(主角.position.x, transform.position.y, 0), false))
            {
                占位.去(占位.转换(transform.position));
                Vector3 a = 主角.position;
                StartCoroutine(占位.移动(transform, a, gameObject));
                占位.占(占位.转换(transform.position));
            }
        }
        else if (判断吃(transform.position, 主角.position))
        {
            Debug.Log("asd");
            占位.去(占位.转换(transform.position));
            Vector3 a = 主角.position;
            StartCoroutine(占位.移动(transform, a, gameObject));
            占位.占(占位.转换(transform.position));
        }
        else
        {
            if (!占位.是否存在(占位.转换(new Vector3(主角.position.x, transform.position.y, 0))) && 占位.判断横(transform.position, new Vector3(主角.position.x, transform.position.y, 0), false) && !占位.是否存在(占位.转换(new Vector3(transform.position.x, 主角.position.y, 0))) && 占位.判断横(transform.position, new Vector3(transform.position.x, 主角.position.y, 0), true))
            {
                bool a = 占位.随机方向();
                if (!占位.是否存在(占位.转换(new Vector3(主角.position.x, transform.position.y, 0))) && 占位.判断横(transform.position, new Vector3(主角.position.x, transform.position.y, 0), true) && !a)
                {
                    占位.去(占位.转换(transform.position));
                    Vector3 c = transform.position;
                    c.x = 主角.position.x;
                    StartCoroutine(占位.移动(transform, c, gameObject));
                    占位.占(占位.转换(c));
                }
                if (!占位.是否存在(占位.转换(new Vector3(transform.position.x, 主角.position.y, 0))) && 占位.判断横(transform.position, new Vector3(transform.position.x, 主角.position.y, 0), false) && a)
                {
                    占位.去(占位.转换(transform.position));
                    Vector3 c = transform.position;
                    c.y = 主角.position.y;
                    StartCoroutine(占位.移动(transform, c, gameObject));
                    占位.占(占位.转换(c));
                }
            }
        }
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
    public bool 判断吃(Vector3 a,Vector3 b)
    {
        Vector2Int q= 占位.转换(a);
        Vector2Int w= 占位.转换(b);
        for(int i = 1; i < 20; i++)
        {
            Vector2Int e = q;
            e += new Vector2Int (1, 1);
            if (e != w && 占位.是否存在(e))
            {
                break;
            }
            if (e == w)
            {
                return true;
            }
        }
        for (int i = 1; i < 20; i++)
        {
            Vector2Int e = q;
            e += new Vector2Int(1, -1);
            if (e != w && 占位.是否存在(e))
            {
                break;
            }
            if (e == w)
            {
                return true;
            }
        }
        for (int i = 1; i < 20; i++)
        {
            Vector2Int e = q;
            e += new Vector2Int(-1, -1);
            if (e != w && 占位.是否存在(e))
            {
                break;
            }
            if (e == w)
            {
                return true;
            }
        }
        for (int i = 1; i < 20; i++)
        {
            Vector2Int e = q;
            e += new Vector2Int(-1, 1);
            if (e != w && 占位.是否存在(e))
            {
                break;
            }
            if (e == w)
            {
                return true;
            }
        }
        return false;
    }
}
