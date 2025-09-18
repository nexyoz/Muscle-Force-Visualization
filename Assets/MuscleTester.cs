using UnityEngine;
using System.Collections;

public class MuscleTester : MonoBehaviour
{
    [Header("测试目标")]
    [Tooltip("请将需要测试的那个肌肉对象的 MuscleController 脚本组件拖拽到这里")]
    [SerializeField] private MuscleController muscleToTest;

    [Header("测试参数")]
    [Tooltip("肌肉发光效果脉动的速度")]
    [SerializeField] private float pulseSpeed = 1f;

    [Tooltip("肌肉力量的最小值（0代表完全不发光）")]
    [Range(0f, 1f)]
    [SerializeField] private float minForce = 0.0f;

    [Tooltip("肌肉力量的最大值（1代表最亮）")]
    [Range(0f, 1f)]
    [SerializeField] private float maxForce = 1.0f;

    void Start()
    {
        // 启动时进行检查，确保我们已经指定了要测试的肌肉
        if (muscleToTest == null)
        {
            Debug.LogError("错误：未在 MuscleTester 中指定要测试的 MuscleController！请在Inspector窗口中拖拽赋值。", this.gameObject);
            // 禁用此脚本，防止后续报错
            this.enabled = false; 
        }
    }

    void Update()
    {
        // 如果没有指定测试目标，则不执行任何操作
        if (muscleToTest == null) return;

        // --- 核心逻辑 ---
        // 1. 使用正弦函数 Mathf.Sin() 创建一个在 -1 和 1 之间平滑变化的值。
        //    Time.time 是游戏运行的总时间，乘以 pulseSpeed 可以控制变化的快慢。
        float sinWave = Mathf.Sin(Time.time * pulseSpeed);

        // 2. 将 sinWave 的范围从 [-1, 1] 映射到 [0, 1]。
        //    (sinWave + 1f) -> [0, 2]
        //    / 2f           -> [0, 1]
        float normalizedPulse = (sinWave + 1f) / 2f;

        // 3. 根据 [0, 1] 的脉动值，在我们设定的 minForce 和 maxForce 之间进行插值。
        float currentForce = Mathf.Lerp(minForce, maxForce, normalizedPulse);

        // 4. 调用 MuscleController 的公共方法，将计算出的力量值传递过去。
        muscleToTest.SetMuscleForce(currentForce);
        Debug.Log("Tester正在运行! 当前计算的力量值是: " + currentForce);
    }
}