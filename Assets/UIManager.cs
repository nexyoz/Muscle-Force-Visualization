using UnityEngine;
using SFB; // 引入我们刚刚导入的插件的命名空间

public class UIManager : MonoBehaviour
{
    [Header("关联的组件")]
    [Tooltip("请将场景中的 DataPlayerManager 对象拖拽到此处")]
    [SerializeField] private DataPlayer dataPlayer;

    /// <summary>
    /// 打开文件浏览器让用户选择数据文件
    /// </summary>
    public void OpenFileBrowser()
    {
        // 设置文件过滤器，只显示 .csv 和 .txt 文件
        var extensions = new[] {
            new ExtensionFilter("数据文件", "csv", "txt"),
        };

        // 打开文件选择面板，允许多选为false
        string[] paths = StandaloneFileBrowser.OpenFilePanel("选择肌肉数据文件", "", extensions, false);

        // 检查用户是否真的选择了一个文件
        if (paths.Length > 0 && !string.IsNullOrEmpty(paths[0]))
        {
            string filePath = paths[0];
            Debug.Log("用户选择了文件: " + filePath);

            // 调用DataPlayer加载这个文件
            if (dataPlayer != null)
            {
                bool success = dataPlayer.LoadDataFromPath(filePath);
                if (success)
                {
                    Debug.Log("数据加载成功，可以开始播放。");
                    // 可选：加载成功后自动播放
                    dataPlayer.Play();
                }
                else
                {
                    Debug.LogError("数据加载失败，请检查文件格式是否正确。");
                }
            }
            else
            {
                Debug.LogError("UIManager 未关联 DataPlayer，无法加载数据！");
            }
        }
        else
        {
            Debug.Log("用户取消了文件选择。");
        }
    }

    /// <summary>
    /// 退出应用程序
    /// </summary>
    public void QuitApplication()
    {
        Debug.Log("退出按钮被点击了！");
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}