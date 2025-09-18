using UnityEngine;
using System.Collections.Generic; 

public class MuscleController : MonoBehaviour
{
    [Header("1. 肌肉")]
    [SerializeField] private List<Renderer> muscleRenderers = new List<Renderer>();

    [Header("2. 材质索引")]
    [SerializeField] private List<int> materialIndicesToControl = new List<int> { 0, 1 };

    [Header("3. 颜色设置")]
    [ColorUsage(true, true)]
    [SerializeField] private Color activeColor = new Color(1, 0.5f, 0, 1);
    [SerializeField] private Color inactiveColor = Color.black;

    [Header("4. 实时肌肉力量")]
    [Range(0f, 1f)]
    [SerializeField] private float forceStrength = 0f;

    private List<MaterialPropertyBlock> propertyBlocks = new List<MaterialPropertyBlock>();

    void Awake()
    {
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