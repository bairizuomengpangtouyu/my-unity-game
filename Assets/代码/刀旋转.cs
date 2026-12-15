using System.Collections;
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
        if (当前状态 == 状态.空闲 && Input.GetKeyDown(攻击按键))
        {
            if (刀在鞘中)
            {
                StartCoroutine(出鞘并攻击());
            }
            else
            {
                StartCoroutine(挥刀流程());
            }
        }
        else if (Input.GetKeyDown(入鞘按键))
        {
            StartCoroutine(入鞘流程());
        }
    }
    void 计算持刀位姿(out Vector3 目标位置, out Quaternion 目标旋转)
    {
        if (持刀跟随目标 == null)
        {
            目标位置 = transform.position;
            目标旋转 = transform.rotation;
            return;
        }

        // 以主角的 Z 轴旋转为基准
        float 主角角度 = 持刀跟随目标.eulerAngles.z;
        目标旋转 = Quaternion.Euler(0, 0, 主角角度 + 持刀旋转角度);

        // 刀柄的目标世界坐标 = 主角位置 + 按主角角度旋转后的偏移
        Vector3 世界偏移 = Quaternion.Euler(0, 0, 主角角度) * 持刀位置偏移;
        Vector3 刀柄目标世界坐标 = 持刀跟随目标.position + 世界偏移;

        // 反推 transform 位置，让刀柄落在目标坐标上
        目标位置 = 刀柄目标世界坐标 - 目标旋转 * 刀柄偏移;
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

        // 阶段3：回正
        当前状态 = 状态.回正中;
        攻击碰撞.enabled = false;
        yield return StartCoroutine(动态回正协程(回正时间));

        // 回正结束后立刻回到空闲状态，无缝衔接鼠标跟随
        当前状态 = 状态.空闲;
        yield return new WaitForSeconds(3f);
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
}