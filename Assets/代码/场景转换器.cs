using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class 场景转换器 : MonoBehaviour
{
    [Header("配置")]
    public float 检测间隔 = 0.5f;   // 多久查一次
    public float 切换延迟 = 2f;
    public string 胜利场景名 = "GameLevel2";

    private bool 已触发切换 = false;
    private bool 游戏已开始 = false;

    private void Start()
    {
        StartCoroutine(延迟启动检测());
    }
    private IEnumerator 延迟启动检测()
    {
        // 等 3 秒让棋子生成完，再开始检测
        yield return new WaitForSeconds(3f);
        游戏已开始 = true;
        InvokeRepeating(nameof(检查棋子), 检测间隔, 检测间隔);
    }

    private void 检查棋子()
    {
        if (已触发切换 || !游戏已开始) return;

        int 剩余 = GameObject.FindGameObjectsWithTag("棋子").Length;

        if (剩余 == 0)
        {
            已触发切换 = true;
            CancelInvoke();
            Debug.Log("[棋子管理器] 棋子全部死亡，切换场景！");
            StartCoroutine(延迟切换());
        }
    }

    private IEnumerator 延迟切换()
    {
        yield return new WaitForSeconds(切换延迟);
        if (this == null) yield break;
        if (string.IsNullOrEmpty(胜利场景名))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        else
            SceneManager.LoadScene(胜利场景名);
    }
}


