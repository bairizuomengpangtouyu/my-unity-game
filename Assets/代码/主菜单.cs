using UnityEngine;
using UnityEngine.SceneManagement;

public class 主菜单 : MonoBehaviour
{
    [Header("场景名称")]
    public string 游戏场景名 = "GameLevel1";
    public string 设置界面名 = "设置面板";

    [Header("面板引用")]
    public GameObject 设置面板;

    /// <summary>
    /// 开始游戏
    /// </summary>
    public void 开始游戏()
    {
        // 播放一个过渡音效（可选）
        Debug.Log("开始游戏！");
        SceneManager.LoadScene(游戏场景名);
    }

    /// <summary>
    /// 打开/关闭设置面板
    /// </summary>
    public void 切换设置面板()
    {
        if (设置面板 != null)
        {
            设置面板.SetActive(!设置面板.activeSelf);
        }
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void 退出游戏()
    {
        // 编辑器里停止播放，打包后退出程序
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
