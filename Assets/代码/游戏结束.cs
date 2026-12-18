using UnityEngine;
using UnityEngine.SceneManagement;

public class 游戏结束管理 : MonoBehaviour
{
    [Header("场景名设置")]
    [Tooltip("主菜单场景名，必须和 Project 里的场景文件名完全一致")]
    public string 主菜单场景名 = "MainMenu";

    [Tooltip("游戏场景名，重新开始用")]
    public string 游戏场景名 = "GameLevel1";
    public string 更多游戏场景名 = "GameLevel5";

    // 返回主菜单（按钮调用）
    public void 返回主菜单()
    {
        // 保险起见，恢复时间缩放
        Time.timeScale = 1;

        Debug.Log("返回主菜单");
        SceneManager.LoadScene(主菜单场景名);
    }

    // 重新开始（按钮调用，可选）
    public void 重新开始()
    {
        Time.timeScale = 1;

        Debug.Log("重新开始游戏");
        SceneManager.LoadScene(游戏场景名);
    }

    // 退出游戏（按钮调用，可选）
    public void 退出游戏()
    {
#if UNITY_EDITOR
        // 编辑器里停止播放
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // 打包后退出程序
            Application.Quit();
#endif
    }
    public void 更多游戏()
    {
        Time.timeScale = 1;

        Debug.Log("返回主菜单");
        SceneManager.LoadScene(更多游戏场景名);
    }
}
