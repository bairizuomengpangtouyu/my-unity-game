using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class 走路马 :工具, I敌人
{
    public bool 移动中 { get; set; } = false;
    public int 序号 { get; set; } = 4;
    public float 血量 { get; set; } = 100f;
    public Transform 主角;
    public Sprite 准备状态;
    public Sprite 正常状态;
    private SpriteRenderer 原状态;
    private BoxCollider2D 碰撞箱;

    void Start()

    {
        GameObject 主角对象 = GameObject.FindGameObjectWithTag("主角");
        主角 = 主角对象.transform;
        碰撞箱 = GetComponent<BoxCollider2D>();
        原状态 = GetComponent<SpriteRenderer>();
        占位.占(占位.转换(transform.position));
    }
    int 随机;
    private void Update()
    {
        if ((占位.移动者1 == 序号 || 占位.移动者2 == 序号) && 检测.阶段 == 1)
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
             马(); 

    }
    public void 马()
    {
        float[] 预期位置 = { 0, 0, 0, 0, 0, 0, 0, 0 };
        Vector3[] 预期坐标 = new Vector3[8];
        Vector3 c = new Vector3(0, 0, 0);
        float 最佳距离 = Vector3.Distance(new Vector3(1f, 0, 0), new Vector3(0, 2f, 0));
        if (Vector3.Distance(主角.position, (transform.position)) < 最佳距离 - 0.25 || Vector3.Distance(主角.position, (transform.position)) > 最佳距离 + 0.25)
        {
            for (int i = 0; i < 8; i++)
            {
                随机 = Random.Range(0, 8);
                if (i == 0 && !占位.是否存在(占位.转换(transform.position + new Vector3(-1f, 2f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(-1f, 2f, 0)));
                    预期坐标[i] = new Vector3(-1f, 2f, 0);
                }
                if (i == 1 && !占位.是否存在(占位.转换(transform.position + new Vector3(-1f, -2f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(-1f, -2f, 0)));
                    预期坐标[i] = new Vector3(-1f, -2f, 0);
                }
                if (i == 2 && !占位.是否存在(占位.转换(transform.position + new Vector3(1f, 2f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(1f, 2f, 0)));
                    预期坐标[i] = new Vector3(1f, 2f, 0);
                }
                if (i == 3 && !占位.是否存在(占位.转换(transform.position + new Vector3(1f, -2f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(1f, -2f, 0)));
                    预期坐标[i] = new Vector3(1f, -2f, 0);
                }
                if (i == 4 && !占位.是否存在(占位.转换(transform.position + new Vector3(2f, 1f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(2f, 1f, 0)));
                    预期坐标[i] = new Vector3(2f, 1f, 0);
                }
                if (i == 5 && !占位.是否存在(占位.转换(transform.position + new Vector3(-2f, 1f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(-2f, 1f, 0)));
                    预期坐标[i] = new Vector3(-2f, 1f, 0);
                }
                if (i == 6 && !占位.是否存在(占位.转换(transform.position + new Vector3(2f, -1, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(2f, -1, 0)));
                    预期坐标[i] = new Vector3(2f, -1, 0);
                }
                if (i == 7 && !占位.是否存在(占位.转换(transform.position + new Vector3(-2f, -1f, 0))))
                {
                    预期位置[i] = Vector3.Distance(主角.position, (transform.position + new Vector3(-2f, -1f, 0)));
                    预期坐标[i] = new Vector3(-2f, -1f, 0);
                }

            }
            for (int i = 0; i < 8; i++)
            {
                for (int j = i + 1; j < 8; j++)
                {
                    Vector3 o = new Vector3();

                    if (预期位置[j] < 预期位置[i])
                    {
                        o = 预期坐标[j];
                        预期坐标[j] = 预期坐标[i];
                        预期坐标[i] = o;

                    }

                }
            }
            占位.去(占位.转换(transform.position));
            StartCoroutine(占位.移动(transform, transform.position + 预期坐标[0], gameObject));
            占位.占(占位.转换(transform.position + 预期坐标[0]));
        }
        else if (Vector3.Distance(主角.position, transform.position) > 最佳距离 - 0.05 && Vector3.Distance(主角.position, transform.position) < 最佳距离 + 0.05)
        {
            占位.去(占位.转换(transform.position));
            Vector3 a = 主角.position;
            StartCoroutine(占位.移动(transform,a, gameObject));
            占位.占(占位.转换(transform.position));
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
}
