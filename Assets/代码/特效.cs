using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    // 单例模式，方便在其他脚本中直接调用
    public static EffectManager Instance;

    [System.Serializable]
    public class 特效配置
    {
        public string 特效名称;       // 特效的标识名（如 "闪身步特效"）
        public GameObject 特效预制体; // 拖入你的特效Prefab
        public float 自动销毁时间 = 2f; // 特效播放多久后自动回收
    }

    [Header("特效列表配置")]
    public List<特效配置> 特效列表 = new List<特效配置>();

    // 对象池字典：Key是特效名称，Value是该特效的实例队列
    private Dictionary<string, Queue<GameObject>> 对象池 = new Dictionary<string, Queue<GameObject>>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景不销毁
        }
        else
        {
            Destroy(gameObject);
        }

        // 初始化对象池
        foreach (var 配置 in 特效列表)
        {
            if (!对象池.ContainsKey(配置.特效名称))
            {
                对象池[配置.特效名称] = new Queue<GameObject>();
            }
        }
    }

    /// <summary>
    /// 在指定坐标播放特效
    /// </summary>
    /// <param name="特效名称">对应Inspector面板中配置的特效名称</param>
    /// <param name="位置">特效生成的世界坐标</param>
    /// <param name="旋转">特效的旋转（默认为空旋转）</param>
    public void 播放特效(string 特效名称, Vector3 位置, Quaternion 旋转 = default)
    {
        if (旋转 == default) 旋转 = Quaternion.identity;

        GameObject 特效实例 = null;

        // 1. 尝试从对象池中取出一个闲置的特效
        if (对象池.ContainsKey(特效名称) && 对象池[特效名称].Count > 0)
        {
            特效实例 = 对象池[特效名称].Dequeue();
            特效实例.transform.position = 位置;
            特效实例.transform.rotation = 旋转;
            特效实例.SetActive(true); // 重新激活
        }
        else
        {
            // 2. 池子里没有，则新生成一个
            var 配置 = 特效列表.Find(x => x.特效名称 == 特效名称);
            if (配置 == null)
            {
                Debug.LogError($"未找到名为 {特效名称} 的特效配置！");
                return;
            }
            特效实例 = Instantiate(配置.特效预制体, 位置, 旋转);
        }

        // 3. 启动协程，等待指定时间后回收特效
        StartCoroutine(回收特效(特效名称, 特效实例, 特效列表.Find(x => x.特效名称 == 特效名称).自动销毁时间));
    }

    private IEnumerator 回收特效(string 特效名称, GameObject 特效实例, float 延迟)
    {
        yield return new WaitForSeconds(延迟);

        // 隐藏并放回对象池，而不是 Destroy 销毁
        特效实例.SetActive(false);
        if (对象池.ContainsKey(特效名称))
        {
            对象池[特效名称].Enqueue(特效实例);
        }
    }
}
