using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 挥刀控制 : MonoBehaviour
{
    public 刀鞘 我的刀鞘;
    public Collider2D 攻击碰撞;
    public Vector3 刀柄偏移 = new Vector3(0, -1.5f, 0);
    public float 蓄力角度 = -30f;
    public float 挥刀角度 = 90f;
    public float 蓄力时间 = 0.1f;
    public float 挥出时间 = 0.1f;
    public float 回正时间 = 0.2f;
    public bool 跟随鼠标 = true;
    public float 瞄准速度 = 15f;
    public KeyCode 攻击按键 = KeyCode.Space;
    public KeyCode 入鞘按键 = KeyCode.E;
    [Header("入鞘配置")]
    [Tooltip("刀在鞘中时，相对刀根的位置偏移")]
    public Vector3 入鞘位置偏移 = new Vector3(-5f, -0.3f, 0);
    [Tooltip("出鞘总时长")]
    public float 出鞘时长 = 0.15f;
    [Tooltip("拔刀方向角度（相对刀鞘）")]
    public float 拔刀角度 = -30f;
    [Tooltip("抽出距离")]
    public float 抽出距离 = 0.6f;
    public float 入鞘旋转角度 = 180f;
    [Header("持刀配置")]
    [Tooltip("出鞘后跟随的目标（拖入主角物体）")]
    public Transform 持刀跟随目标;
    [Tooltip("出鞘后，刀柄相对跟随目标的位置偏移")]
    public Vector3 持刀位置偏移 = new Vector3(0.8f, 0.5f, 0);
    public Vector3 出鞘位置偏移 = new Vector3(0.6f, 0.3f, 0);
    [Tooltip("出鞘后刀的旋转角度（相对跟随目标，180=倒过来）")]
    public float 持刀旋转角度 = 180f;
    [Header("二段：前刺")]
    public float 前刺角度 = 0f;
    public float 前刺伸出距离 = 2f;
    public float 前刺蓄力时长 = 0.15f;
    public float 前刺刺出时长 = 0.2f;
    public float 前刺收刀时长 = 0.20f;
    public AnimationCurve 刺出曲线 = new AnimationCurve(
    new Keyframe(0f, 0f, 4f, 0f), // 时间0，值0，出切线4（起步极快）
    new Keyframe(1f, 1f, 0f, 0f)  // 时间1，值1，入切线0（到达时平滑停下）
);

    [Header("三段：上劈穿背")]
    public float 三段起始角 = 180f;
    public float 三段结束角 = 0f;
    public float 三段挥刀时长 = 0.10f;
    public float 三段收刀时长 = 0.20f;

    [Header("曲线")]
    public AnimationCurve 挥刀曲线 = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("连击")]
    public float 连击窗口 = 2f;

    [Header("三段穿背")]
    public float 搜索距离 = 1.5f;
    public LayerMask 敌人层;
    public int 三段伤害 = 15;

    private Quaternion 待机旋转;
    private bool 正在挥刀 = false;
    private int 当前段数 = 1;
    private float 上次攻击结束时间 = -999f;
    private bool 等待下一段 = true;
    private int 面向 = 1;
    private bool 本次挥刀已命中 = false;

    // 当前状态
    public enum 状态
    {
        空闲,     
        出鞘中,   
        蓄力中,  
        挥出中,  
        攻击判定, 
        回正中,  
        入鞘中, 
        硬直  
    }
    private 状态 当前状态 = 状态.空闲;
    private Quaternion 初始旋转;
    private Quaternion 挥刀基准旋转;
    private bool 刀在鞘中 = true;

    void Start()
    {
        攻击碰撞.enabled = false;
        初始旋转 = transform.rotation;
        挥刀基准旋转 = 初始旋转;
        对齐入鞘位置();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            尝试攻击();
        }
        if (当前段数 > 0 && 当前段数 < 3 &&
            Time.time > 上次攻击结束时间 + 连击窗口 + 0.3f)
        {
            当前段数 = 1;
        }
        if (刀在鞘中)
        {
            对齐入鞘位置();
        }
        else 
        {
            Vector3 世界偏移 =持刀位置偏移;
            Vector3 刀柄目标世界坐标 = 持刀跟随目标.position + 世界偏移;

            // 3. 反推刀的 transform 位置（让刀柄精准落在目标坐标上）
            transform.position = 刀柄目标世界坐标 -  刀柄偏移;
        }
        if (跟随鼠标 && 当前状态 == 状态.空闲 && !刀在鞘中)
        {
            跟随鼠标瞄准();
        }
        if (Input.GetKeyDown(入鞘按键))
        {
            StartCoroutine(入鞘流程());
        }
    }
    private void Awake()
    {
        transform.localRotation = Quaternion.identity;
        transform.localPosition = Vector3.zero;

        if (刺出曲线 == null || 刺出曲线.length == 0)
        {
            刺出曲线 = new AnimationCurve(
                new Keyframe(0f, 0f, 4f, 0f),
                new Keyframe(1f, 1f, 0f, 0f)
            );
        }
    }
    private void 尝试攻击()
    {
        Debug.Log("尝试攻击");
        if (正在挥刀) 
            {
            Debug.Log("return");
            return; 

        }

        if (等待下一段)
        {
            if (当前段数 == 1)
            {
                Debug.Log("一段挥出");
                本次挥刀已命中 = false;
                StartCoroutine(执行一段());
            }
            else if (当前段数 == 2)
            {
                Debug.Log("二段挥出");
                本次挥刀已命中 = false;
                StartCoroutine(执行二段());
            }
            else if (当前段数 == 3)
            {
                Debug.Log("三段挥出");
                本次挥刀已命中 = false;
                StartCoroutine(执行三段());
            }
        }
    }
    private IEnumerator 执行一段()
    {
        等待下一段 = false;
        if (当前状态 == 状态.空闲)
        {
            if (刀在鞘中) yield return StartCoroutine(出鞘并攻击()); 
            else
            {
                StartCoroutine(挥刀流程());
            }
        }
        等待下一段 = true;
        上次攻击结束时间 = Time.time;
    }
    private IEnumerator 执行二段()
    {
        等待下一段 = false;

        yield return 播放前刺();

        等待下一段 = true;
        上次攻击结束时间 = Time.time;
    }
    private IEnumerator 执行三段()
    {
        等待下一段 = false;

        bool 穿背成功 = 尝试穿背();

        if (穿背成功)
        {
            yield return 播放挥刀(3);
        }
        else
        {
            yield return 播放挥刀(3);
        }
    }
    private bool 尝试穿背()
    {
        if (持刀跟随目标 == null) return false;

        Vector3 主角位置 = 持刀跟随目标.position;

        Vector3 鼠标坐标 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        鼠标坐标.z = 0;

        Vector3 方向 = (鼠标坐标 - 主角位置).normalized;
        方向.z = 0;

        Vector3 搜索中心 = 主角位置 + 方向 * (搜索距离 * 0.5f);
        Collider2D[] 命中 = Physics2D.OverlapCircleAll(搜索中心, 搜索距离 * 0.6f, 敌人层);

        GameObject 目标 = null;
        float 最近距离 = float.MaxValue;

        foreach (var 碰撞体 in 命中)
        {
            Vector3 到敌人 = (碰撞体.transform.position - 主角位置).normalized;
            float 点积 = Vector3.Dot(方向, 到敌人);

            if (点积 > 0.5f)
            {
                float 距离 = Vector3.Distance(主角位置, 碰撞体.transform.position);
                if (距离 < 最近距离)
                {
                    最近距离 = 距离;
                    目标 = 碰撞体.gameObject;
                }
            }
        }

        if (目标 == null) return false;

        Vector3 敌人位置 = 目标.transform.position;
        Vector3 背后方向 = (敌人位置 - 主角位置).normalized;
        Vector3 背后位置 = 敌人位置 + 背后方向 * 1f;

        Vector2Int 背后格子 = 占位.转换(背后位置);
        if (占位.是否存在(背后格子)) return false;

        Vector2Int 当前格子 = 占位.转换(持刀跟随目标.position);

        占位.去(当前格子);
        持刀跟随目标.position = 背后位置;
        占位.占(背后格子);

        面向 = 背后方向.x > 0 ? -1 : 1;
        持刀跟随目标.localScale = new Vector3(面向, 1, 1);

        工具.播放闪身特效(背后位置);

        return true;
    }
    private IEnumerator 播放挥刀(int 段数, System.Action 命中回调 = null)
    {
        if (正在挥刀) yield break;
        正在挥刀 = true;

        float 起始, 结束, 挥刀时长, 收刀时长;
                起始 = 三段起始角; 结束 = 三段结束角;
                挥刀时长 = 三段挥刀时长; 收刀时长 = 三段收刀时长;

        // 1. 抬刀
        transform.localRotation = Quaternion.Euler(0, 0, 起始);
        yield return new WaitForSeconds(0.03f);

        // 2. 挥刀
        float 计时 = 0f;
        bool 已回调 = false;

        while (计时 < 挥刀时长)
        {
            计时 += Time.deltaTime;
            float t = 挥刀曲线.Evaluate(计时 / 挥刀时长);
            float 角度 = Mathf.Lerp(起始, 结束, t);
            transform.localRotation = Quaternion.Euler(0, 0, 角度);

            if (!已回调 && t > 0.4f)
            {
                已回调 = true;
                命中回调?.Invoke();
            }

            yield return null;
        }

        transform.localRotation = Quaternion.Euler(0, 0, 结束);
        正在挥刀 = false;
    }

    private IEnumerator 播放前刺(System.Action 命中回调 = null)
    {
        if (正在挥刀) yield break;
        正在挥刀 = true;

        Vector3 刀初始位置 = transform.localPosition;

        // ===== 1. 计算刺出方向（带零向量保护）=====
        Vector3 鼠标坐标 = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        鼠标坐标.z = 0;

        Vector3 差值 = 鼠标坐标 - 持刀跟随目标.position;
        差值.z = 0;

        Vector3 刺出方向;
        if (float.IsNaN(差值.x) || float.IsNaN(差值.y) || 差值.magnitude < 0.1f)
        {
            float 默认方向 = 持刀跟随目标.localScale.x >= 0 ? 1 : -1;
            刺出方向 = new Vector3(默认方向, 0, 0);
        }
        else
        {
            刺出方向 = 差值.normalized;
        }
        // ===== 2. 计算前刺旋转角度 =====
        float 鼠标角度 = Mathf.Atan2(刺出方向.y, 刺出方向.x) * Mathf.Rad2Deg;
        if (float.IsNaN(鼠标角度)) 鼠标角度 = 前刺角度;  // 兜底
        Quaternion 前刺旋转 = Quaternion.Euler(0, 0, 鼠标角度-90f);

        // ===== 3. 安全时长（防止除以0）=====
        float 蓄力时长 = Mathf.Max(0.01f, 前刺蓄力时长);
        float 刺出时长 = Mathf.Max(0.01f, 前刺刺出时长);
        float 收刀时长 = Mathf.Max(0.01f, 前刺收刀时长);

        Quaternion 起始旋转 = transform.localRotation;
        Vector3 蓄力位置 = 刀初始位置 - 刺出方向 * 0.3f;
        Vector3 刺出位置 = 刀初始位置 + 刺出方向 * 前刺伸出距离;

        // ===== 4. 蓄力 =====
        float 计时 = 0f;
        while (计时 < 蓄力时长)
        {
            计时 += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(计时 / 蓄力时长));

            transform.localPosition = Vector3.Lerp(刀初始位置, 蓄力位置, t);
            transform.localRotation = Quaternion.Lerp(起始旋转, 前刺旋转, t);

            yield return null;
        }

        transform.localPosition = 蓄力位置;
        transform.localRotation = 前刺旋转;

        // ===== 5. 刺出 =====
        计时 = 0f;
        攻击碰撞.enabled = true;
        while (计时 < 刺出时长)
        {
            计时 += Time.deltaTime;

            // 曲线保护：曲线为空就用线性
            float t;
            if (刺出曲线 == null || 刺出曲线.length == 0)
            {
                t = Mathf.Clamp01(计时 / 刺出时长);
            }
            else
            {
                t = 刺出曲线.Evaluate(Mathf.Clamp01(计时 / 刺出时长));
                if (float.IsNaN(t)) t = Mathf.Clamp01(计时 / 刺出时长);
            }
            transform.localPosition = Vector3.Lerp(蓄力位置, 刺出位置, t);

            yield return null;
        }
        攻击碰撞.enabled = false;
        正在挥刀 = false;
    }
    void 对齐入鞘位置()
    {
        if (我的刀鞘 == null) return;
        float 鞘角度 = 我的刀鞘.transform.eulerAngles.z;

        // 位置：按鞘角度旋转偏移
        Vector3 世界偏移 = Quaternion.Euler(0, 0, 鞘角度) * 入鞘位置偏移;
        transform.position = 我的刀鞘.transform.position + 世界偏移;

        // 旋转：鞘角度 + 额外翻转角度
        transform.rotation = Quaternion.Euler(0, 0, 鞘角度 + 入鞘旋转角度);
    }
    void 跟随鼠标瞄准()
    {
        Vector3 鼠标屏幕坐标 = Input.mousePosition;
        鼠标屏幕坐标.z = -Camera.main.transform.position.z;
        Vector3 鼠标世界坐标 = Camera.main.ScreenToWorldPoint(鼠标屏幕坐标);
        Vector3 旋转前刀柄 = transform.TransformPoint(刀柄偏移);
        Vector2 方向 = (Vector2)(鼠标世界坐标 - 旋转前刀柄);
        if (方向 == Vector2.zero) return;
        float 目标角度 = Mathf.Atan2(方向.y, 方向.x) * Mathf.Rad2Deg - 90f;
        Quaternion 目标旋转 = Quaternion.Euler(0, 0, 目标角度);
        if (瞄准速度 > 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, 目标旋转, 瞄准速度 * Time.deltaTime);
        }
        else
        {
            transform.rotation = 目标旋转;
        }
        Vector3 旋转后刀柄 = transform.TransformPoint(刀柄偏移);
        transform.position += (旋转前刀柄 - 旋转后刀柄);
    }
    IEnumerator 出鞘并攻击()
    {
        刀在鞘中 = false;
        当前状态 = 状态.出鞘中;
        攻击碰撞.enabled = false;

        if (我的刀鞘 != null) 我的刀鞘.刀已出鞘();

        // 记录起始状态
        Vector3 起始位置 = transform.position;
        float 起始角度 = transform.eulerAngles.z;

        // 计算拔刀方向
        float 鞘角度 = 我的刀鞘 != null ? 我的刀鞘.transform.eulerAngles.z : 0f;
        // 拔刀方向：垂直于刀鞘向外
        Vector3 抽出方向 = Quaternion.Euler(0, 0, 鞘角度 + 90f) * Vector3.up;
        Vector3 世界偏移 =出鞘位置偏移;
        Vector3 抽出位置 =  持刀跟随目标.position + 世界偏移;

        // 阶段1：快速抽出（70%时间）
        float 计时 = 0f;
        float 阶段1时长 = 出鞘时长 * 0.7f;
        while (计时 < 阶段1时长)
        {
            float 进度 = 计时 / 阶段1时长;
            进度 = 1 - (1 - 进度) * (1 - 进度); // 减速

            transform.position = Vector3.Lerp(起始位置, 抽出位置, 进度);
            transform.rotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(起始角度, 鞘角度, 进度));

            计时 += Time.deltaTime;
            yield return null;
        }

        // 阶段2：平滑过渡到鼠标瞄准方向（30%时间）
        计时 = 0f;
        float 阶段2时长 = 出鞘时长 * 0.3f;
        Vector3 阶段2起点 = transform.position;
        Quaternion 阶段2起始旋转 = transform.rotation;

        // 获取鼠标目标方向
        Quaternion 目标旋转 = 获取鼠标目标旋转();

        while (计时 < 阶段2时长)
        {
            float 进度 = 计时 / 阶段2时长;
            进度 = 进度 * 进度 * (3f - 2f * 进度); // 平滑

            // 位置：保持在抽出位置，或者稍微向刀柄偏移补偿
            transform.position = 阶段2起点;
            // 旋转：从鞘角度平滑转到鼠标方向
            transform.rotation = Quaternion.Slerp(阶段2起始旋转, 目标旋转, 进度);

            计时 += Time.deltaTime;
            yield return null;
        }

        // 出鞘完成
        当前状态 = 状态.空闲;

        // 立刻衔接挥刀
        yield return StartCoroutine(挥刀流程());
    }
    Quaternion 获取鼠标目标旋转()
    {
        Vector3 鼠标屏幕坐标 = Input.mousePosition;
        鼠标屏幕坐标.z = -Camera.main.transform.position.z;
        Vector3 鼠标世界坐标 = Camera.main.ScreenToWorldPoint(鼠标屏幕坐标);
        Vector3 刀柄世界坐标 = transform.TransformPoint(刀柄偏移);

        Vector2 方向 = (Vector2)(鼠标世界坐标 - 刀柄世界坐标);
        if (方向 == Vector2.zero) return transform.rotation;

        float 目标角度 = Mathf.Atan2(方向.y, 方向.x) * Mathf.Rad2Deg - 90f;
        return Quaternion.Euler(0, 0, 目标角度);
    }
    IEnumerator 挥刀流程()
    {
        挥刀基准旋转 = 获取鼠标目标旋转();

        // 阶段1：蓄力
        当前状态 = 状态.蓄力中; 
        float 蓄力目标偏移 = (-挥刀角度 / 2f) + 蓄力角度;
        yield return StartCoroutine(动态旋转协程(蓄力目标偏移, 蓄力时间, true));

        // 阶段2：挥出
        当前状态 = 状态.挥出中;
        攻击碰撞.enabled = true;
        float 挥出目标偏移 = 挥刀角度 / 2f;
        yield return StartCoroutine(动态旋转协程(挥出目标偏移, 挥出时间, false));
        攻击碰撞.enabled = false;
        //yield return StartCoroutine(动态回正协程(回正时间));

        // 回正结束后立刻回到空闲状态，无缝衔接鼠标跟随
        当前状态 = 状态.空闲;
    }
    IEnumerator 入鞘流程()
    {
        当前状态 = 状态.入鞘中;
        攻击碰撞.enabled = false;

        Vector3 起始位置 = transform.position;
        Quaternion 起始旋转 = transform.rotation;

        // 计算入鞘的目标位置与旋转
        float 鞘角度 = 我的刀鞘 != null ? 我的刀鞘.transform.eulerAngles.z : 0f;
        Vector3 目标位置 = 我的刀鞘 != null ?
            我的刀鞘.transform.position + Quaternion.Euler(0, 0, 鞘角度) * 入鞘位置偏移 :
            起始位置;
        Quaternion 目标旋转 = Quaternion.Euler(0, 0, 鞘角度 + 入鞘旋转角度);

        float 计时 = 0f;
        float 入鞘时长 = 0.3f; // 可提取为变量

        while (计时 < 入鞘时长)
        {
            float 进度 = 计时 / 入鞘时长;
            进度 = 进度 * (2f - 进度); // EaseOut

            transform.position = Vector3.Lerp(起始位置, 目标位置, 进度);
            transform.rotation = Quaternion.Slerp(起始旋转, 目标旋转, 进度);

            计时 += Time.deltaTime;
            yield return null;
        }

        刀在鞘中 = true;
        当前状态 = 状态.空闲;
    }
    IEnumerator 动态旋转协程(float 目标偏移角度, float 耗时, bool 蓄力缓动)
    {
        float 已用时间 = 0f;

        // 记录开始时的旋转，用于插值
        Quaternion 起始旋转 = transform.rotation;
        // 计算目标绝对旋转 = 挥刀基准 * 偏移角度
        Quaternion 目标旋转 = 挥刀基准旋转 * Quaternion.Euler(0, 0, 目标偏移角度);

        while (已用时间 < 耗时)
        {
            float 进度 = 已用时间 / 耗时;

            if (蓄力缓动) 进度 = 进度 * 进度;
            else 进度 = 1 - (1 - 进度) * (1 - 进度);

            // 使用 Slerp 进行旋转插值
            Quaternion 当前插值旋转 = Quaternion.Slerp(起始旋转, 目标旋转, 进度);

            // 为了保持刀柄不动，需要计算位置补偿
            Vector3 旋转前刀柄 = transform.TransformPoint(刀柄偏移);
            transform.rotation = 当前插值旋转;
            Vector3 旋转后刀柄 = transform.TransformPoint(刀柄偏移);
            transform.position += (旋转前刀柄 - 旋转后刀柄);

            已用时间 += Time.deltaTime;
            yield return null;
        }
    }
    IEnumerator 动态回正协程(float 耗时)
    {
        float 已用时间 = 0f;
        Quaternion 起始旋转 = transform.rotation;

        // 回正的目标是挥刀基准旋转（即鼠标方向）
        Quaternion 目标旋转 = 挥刀基准旋转;

        while (已用时间 < 耗时)
        {
            float 进度 = 已用时间 / 耗时;
            // EaseInOutQuad
            进度 = 进度 < 0.5f ? 2 * 进度 * 进度 : 1 - Mathf.Pow(-2 * 进度 + 2, 2) / 2;

            // 只进行旋转插值，位置完全由刀柄补偿决定
            Vector3 旋转前刀柄 = transform.TransformPoint(刀柄偏移);
            transform.rotation = Quaternion.Slerp(起始旋转, 目标旋转, 进度);
            Vector3 旋转后刀柄 = transform.TransformPoint(刀柄偏移);

            // 仅应用刀柄补偿，确保刀柄像钉子一样钉在原地
            transform.position += (旋转前刀柄 - 旋转后刀柄);

            已用时间 += Time.deltaTime;
            yield return null;
        }

        // 确保精确回到基准旋转
        transform.rotation = 挥刀基准旋转;
    }

    public bool 能否攻击()
    {
        return 当前状态 == 状态.空闲;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 世界刀柄 = transform.TransformPoint(刀柄偏移);
        Gizmos.DrawWireSphere(世界刀柄, 0.1f);
        Gizmos.DrawLine(transform.position, 世界刀柄);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (本次挥刀已命中) return;
        if (other.CompareTag("棋子"))
        {
            if (当前段数 == 1)
                当前段数 = 2;
            else if (当前段数 == 2)
                当前段数 = 1;
            本次挥刀已命中 = true;
        }
    }
}