using System.Collections;
using UnityEngine;

public class 刀鞘 : MonoBehaviour
{
    [Header("跟随角色")]
    public Transform 角色;
    public float 固定角度偏移 = -30f;

    [Header("出鞘抖动参数")]
    public float 抖动时长 = 0.2f;
    public float 抖动幅度 = 0.1f;
    public float 抖动次数 = 2f;

    // 缓存原始状态，避免被覆盖
    private Vector3 原始局部位置;
    private Quaternion 原始局部旋转;

    private void Start()
    {
        原始局部位置 = transform.localPosition;
        原始局部旋转 = transform.localRotation;
    }

    private void LateUpdate()
    {
        // 刀鞘跟随角色左右翻转
        if (角色 != null)
        {
            float 朝向 = 角色.localScale.x >= 0 ? 0f : 180f;
            transform.rotation = Quaternion.Euler(0, 0, 朝向 + 固定角度偏移);
        }
    }

    // 供挥刀控制调用
    public void 刀已出鞘()
    {
        StopAllCoroutines();
        StartCoroutine(出鞘抖动());
    }

    private IEnumerator 出鞘抖动()
    {
        // 每次开始前先复位，防止残留偏移
        transform.localPosition = 原始局部位置;

        float 计时 = 0f;

        while (计时 < 抖动时长)
        {
            计时 += Time.deltaTime;
            float t = Mathf.Clamp01(计时 / 抖动时长);

            // 正弦衰减抖动：幅度随时间递减
            float 偏移 = Mathf.Sin(t * Mathf.PI * 抖动次数 * 2f) * 抖动幅度 * (1f - t);
            transform.localPosition = 原始局部位置 + Vector3.right * 偏移;

            yield return null;
        }

        // 结束精确复位
        transform.localPosition = 原始局部位置;
    }

    // 可选：供外部强制复位
    public void 复位()
    {
        StopAllCoroutines();
        transform.localPosition = 原始局部位置;
        transform.localRotation = 原始局部旋转;
    }
}
