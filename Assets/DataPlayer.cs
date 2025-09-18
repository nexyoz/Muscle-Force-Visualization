using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System; // 用于 Try-Catch 异常处理

// MuscleDataEntry class 保持不变
public class MuscleDataEntry
{
    public float timeStamp;
    public float[] forces;
    public MuscleDataEntry(float time, float[] forceValues) { timeStamp = time; forces = forceValues; }
}

public class DataPlayer : MonoBehaviour
{
    [Header("控制目标")]
    [Tooltip("将场景中需要被数据驱动的肌肉控制器拖到这里。顺序必须和CSV文件中的肌肉列完全一致！")]
    [SerializeField] private List<MuscleController> targetMuscles;
    
    private List<MuscleDataEntry> dataEntries = new List<MuscleDataEntry>();
    private float playbackTime = 0f;
    private int nextDataIndex = 0;
    private bool isPlaying = false;
    private bool dataLoaded = false;

    // ... (Update, Play, Pause 等函数保持不变) ...

    /// <summary>
    /// 公共接口：尝试从指定的文件路径加载并解析CSV数据
    /// </summary>
    /// <param name="filePath">文件的完整路径</param>
    /// <returns>如果加载成功则返回true，否则返回false</returns>
    public bool LoadDataFromPath(string filePath)
    {
        // 在加载新数据前，先重置播放状态
        ResetPlayback();

        if (!File.Exists(filePath))
        {
            Debug.LogError($"错误：找不到数据文件 at path: {filePath}");
            dataLoaded = false;
            return false;
        }

        dataEntries.Clear();
        string[] lines = File.ReadAllLines(filePath);

        // 使用 try-catch 来捕获解析错误 (例如用户上传了格式不正确的文件)
        try
        {
            // 从第二行开始读取（跳过标题行）
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                if (values.Length < 2) continue;

                float time = float.Parse(values[0]);
                // 确保数据列数和肌肉控制器数量匹配
                if (values.Length - 1 != targetMuscles.Count)
                {
                    Debug.LogError($"文件 '{Path.GetFileName(filePath)}' 的第 {i+1} 行数据列数 ({values.Length - 1}) 与设置的目标肌肉数量 ({targetMuscles.Count}) 不匹配。");
                    dataLoaded = false;
                    return false;
                }

                float[] forces = new float[values.Length - 1];
                for (int j = 1; j < values.Length; j++)
                {
                    forces[j - 1] = float.Parse(values[j]);
                }
                dataEntries.Add(new MuscleDataEntry(time, forces));
            }

            dataLoaded = true;
            Debug.Log($"成功从 '{Path.GetFileName(filePath)}' 加载 {dataEntries.Count} 条数据。");
            ResetPlayback(); // 加载成功后，再次重置以应用初始帧
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"解析文件时发生错误: {e.Message}");
            dataLoaded = false;
            dataEntries.Clear();
            return false;
        }
    }

    #region --- 已有代码 (无需修改) ---
    void Update()
    {
        if (!isPlaying || !dataLoaded || dataEntries.Count < 2) return;
        playbackTime += Time.deltaTime;
        while (nextDataIndex < dataEntries.Count && playbackTime >= dataEntries[nextDataIndex].timeStamp)
        {
            nextDataIndex++;
        }
        if (nextDataIndex >= dataEntries.Count)
        {
            Pause();
            ApplyForces(dataEntries[dataEntries.Count - 1]);
            Debug.Log("数据播放完毕。");
            return;
        }
        MuscleDataEntry previousEntry = dataEntries[nextDataIndex - 1];
        MuscleDataEntry nextEntry = dataEntries[nextDataIndex];
        float intervalDuration = nextEntry.timeStamp - previousEntry.timeStamp;
        if (intervalDuration <= 0) { ApplyForces(previousEntry); return; }
        float timeIntoInterval = playbackTime - previousEntry.timeStamp;
        float interpolationFactor = timeIntoInterval / intervalDuration;
        for (int i = 0; i < targetMuscles.Count; i++)
        {
            if (targetMuscles[i] != null && i < previousEntry.forces.Length && i < nextEntry.forces.Length)
            {
                float smoothedForce = Mathf.Lerp(previousEntry.forces[i], nextEntry.forces[i], interpolationFactor);
                targetMuscles[i].SetMuscleForce(smoothedForce);
            }
        }
    }
    private void ApplyForces(MuscleDataEntry entry)
    {
        for (int i = 0; i < entry.forces.Length; i++)
        {
            if (i < targetMuscles.Count && targetMuscles[i] != null) { targetMuscles[i].SetMuscleForce(entry.forces[i]); }
        }
    }
    public void Play() { if (dataLoaded) isPlaying = true; }
    public void Pause() { isPlaying = false; }
    public void ResetPlayback()
    {
        Pause();
        playbackTime = 0f;
        nextDataIndex = 1;
        if (dataEntries.Count > 0) { ApplyForces(dataEntries[0]); }
        Debug.Log("播放已重置。");
    }
    #endregion
}