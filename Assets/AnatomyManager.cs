using UnityEngine;
using System.Collections.Generic;

public class AnatomyManager : MonoBehaviour
{
    [Header("设置")]
    [Tooltip("指定用于射线检测的摄像机")]
    [SerializeField] private Camera mainCamera;

    // 一个列表，用于追踪所有被我们隐藏起来的肌肉
    private List<GameObject> hiddenMuscles = new List<GameObject>();

    void Start()
    {
        // 如果没有在Inspector中指定摄像机，就自动寻找场景中的主摄像机
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        // 检测用户是否按下了鼠标左键
        if (Input.GetMouseButtonDown(0))
        {
            HandleMuscleClick();
        }
    }

    /// <summary>
    /// 处理鼠标点击，检测并隐藏肌肉
    /// </summary>
    private void HandleMuscleClick()
    {
        // 从摄像机当前位置，向鼠标点击的屏幕点发射一条射线
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        
        // RaycastHit变量，用于存储射线碰撞到的物体信息
        RaycastHit hit;

        // 执行射线检测，最大检测距离为1000个单位
        if (Physics.Raycast(ray, out hit, 1000f))
        {
            // 检查被碰撞到的物体，它的Tag是否是我们之前设置的 "Muscle"
            if (hit.collider.gameObject.CompareTag("Muscle"))
            {
                GameObject clickedMuscle = hit.collider.gameObject;
                
                Debug.Log("点击了肌肉: " + clickedMuscle.name);

                // 将被点击的肌肉添加到我们的隐藏列表中
                hiddenMuscles.Add(clickedMuscle);

                // 禁用该肌肉对象，使其在场景中不可见
                clickedMuscle.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 公共方法：显示所有被隐藏的肌肉
    /// 这个方法将由UI按钮调用
    /// </summary>
    public void ShowAllMuscles()
    {
        Debug.Log("显示所有被隐藏的肌肉...");

        // 遍历隐藏列表中的每一个肌肉对象
        foreach (GameObject muscle in hiddenMuscles)
        {
            // 重新激活它
            if (muscle != null)
            {
                muscle.SetActive(true);
            }
        }

        // 清空列表，为下一次隐藏做准备
        hiddenMuscles.Clear();
    }
}