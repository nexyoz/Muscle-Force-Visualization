using UnityEngine;
using System.Collections.Generic; // 引入列表所需的命名空间

public class MuscleController : MonoBehaviour
{
    [Header("1. 要控制的肌肉部件")]
    [Tooltip("请将所有需要实现发光效果的肌肉部件（无论父对象还是子对象）的 Mesh Renderer 都拖到这里")]
    [SerializeField] private List<Renderer> muscleRenderers = new List<Renderer>();

    [Header("2. 要同步控制的材质索引")]
    [Tooltip("对于上面的每个部件，我们想同时控制哪些材质？请在此处填入它们的索引号。例如，填入 0 和 1。")]
    [SerializeField] private List<int> materialIndicesToControl = new List<int> { 0, 1 };

    [Header("3. 颜色设置")]
    [ColorUsage(true, true)]
    [SerializeField] private Color activeColor = new Color(1, 0.5f, 0, 1);
    [SerializeField] private Color inactiveColor = Color.black;

    [Header("4. 实时肌肉力量 (仅供监视)")]
    [Range(0f, 1f)]
    [SerializeField] private float forceStrength = 0f;

    // 为每一个要控制的部件都准备一个属性块
    private List<MaterialPropertyBlock> propertyBlocks = new List<MaterialPropertyBlock>();

    void Awake()
    {
        // 根据渲染器的数量，创建对应数量的属性块
        for (int i = 0; i < muscleRenderers.Count; i++)
        {
            propertyBlocks.Add(new MaterialPropertyBlock());
        }
    }

    void Start()
    {
        // 初始化时，为所有指定部件的所有指定材质开启自发光
        foreach (var renderer in muscleRenderers)
        {
            if (renderer == null) continue;
            foreach (int index in materialIndicesToControl)
            {
                if (index < renderer.sharedMaterials.Length)
                {
                    renderer.sharedMaterials[index].EnableKeyword("_EMISSION");
                }
            }
        }
        UpdateMuscleVisuals(forceStrength); 
    }

    public void SetMuscleForce(float normalizedForce)
    {
        this.forceStrength = Mathf.Clamp01(normalizedForce);
        UpdateMuscleVisuals(this.forceStrength);
    }
    
    private void UpdateMuscleVisuals(float currentForce)
    {
        Color targetEmissionColor = Color.Lerp(inactiveColor, activeColor, currentForce);

        // 遍历所有指定的肌肉部件
        for (int i = 0; i < muscleRenderers.Count; i++)
        {
            var renderer = muscleRenderers[i];
            if (renderer == null) continue;
            
            // 获取该部件对应的属性块
            var block = propertyBlocks[i];
            block.SetColor("_EmissionColor", targetEmissionColor);

            // 遍历所有需要控制的材质索引，并将属性块应用上去
            foreach (int index in materialIndicesToControl)
            {
                renderer.SetPropertyBlock(block, index);
            }
        }
    }
}