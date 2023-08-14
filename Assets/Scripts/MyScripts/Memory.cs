using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using VGent;

public class Memory : MonoBehaviour
{
    [SerializeField] private List<MemoryStruct> memories;
    public List<MemoryStruct> Memories
    {
        get { return memories; }
    }

    [SerializeField] float defaultConfidence = 0.6f;     // 0 ～ 1

    [System.Serializable]
    public struct MemoryStruct
    {
        public bool isDrawing;
        public MemoryTarget target;
        [HideInInspector] public GameObject gameObject;
        [HideInInspector] public Transform transform;
        [HideInInspector] public PHSolidBehaviour phSolidBehaviour;
        [HideInInspector] public STATE state;
        public Vector3 memoryPos, memoryRot;
        public float confidence;
    }

    public enum STATE
    {
        RELEASED,   // 放されている状態、シミュレーションに誤差付ける
        GRABBED     // 掴まれている状態、シミュレーションに誤差を付けない
    }

    public void Start()
    {
        // 記憶情報の初期化
        InitMemories();
    }

    // 実際の位置を記憶上の位置に変える
    public void ChangePostureToMemories ()
    {
        foreach (MemoryStruct memory in memories)
        {
            memory.transform.position = memory.memoryPos;
            memory.transform.rotation = Quaternion.Euler(memory.memoryRot);
        }
    }

    // 記憶上の位置を今のTransformの位置に更新する（感覚予測のためのstep分の更新）
    public void UpdateMemoryPostureFromTransform ()
    {
        for (int i = 0; i < memories.Count; i++)
        {
            MemoryStruct temp = memories[i];
            temp.memoryPos = memories[i].transform.position;
            temp.memoryRot = memories[i].transform.rotation.eulerAngles;
            memories[i] = temp;
        }
    }

    // 記憶情報の初期化
    public void InitMemories ()
    {
        // Inspectorで設定した数だけにサイズを絞る
        foreach (MemoryStruct memory in memories)
        {
            if (memory.gameObject == null)
            {
                memories.Remove(memory);
            }
        }
        int initLength = memories.Count;   // Inspectorウィンドウで設定した記憶対象数

        // Scene上の全ての記憶対象の取得
        List<MemoryTarget> memoryTargets = new List<MemoryTarget>( FindObjectsOfType<MemoryTarget>() );

        // すでにmemoriesに入っているものをmemoryTargetsから抜き、要素を詰めていく
        for (int i = 0; i < initLength; i++)
        {
            memoryTargets.Remove(memories[i].target);
            MemoryStruct temp = memories[i];
            temp = SetComponentsFromMemoryTarget(temp);
            memories[i] = temp;
        }

        // memoriesにmemoryTargetsに残っているものを追加していく
        foreach (MemoryTarget target in memoryTargets)
        {
            MemoryStruct temp = new MemoryStruct();
            temp.target = target;
            temp = SetComponentsFromMemoryTarget(temp);
            // 今の位置姿勢を記憶上の位置姿勢とする
            temp.memoryPos = temp.transform.position;
            temp.memoryRot = temp.transform.rotation.eulerAngles;
            temp.confidence = defaultConfidence;

            memories.Add(temp);
        }
    }

    // 状態更新
    public void UpdateMemoryState (GameObject target, STATE state)
    {
        for (int i = 0; i < memories.Count; i++)
        {
            if (memories[i].gameObject == target)
            {
                MemoryStruct tempMemory = memories[i];
                tempMemory.state = state;
                memories[i] = tempMemory;
                return;
            }
        }
    }

    // MemoryTargetがセットされたMemoryStructに対して他の要素を入れていく
    private MemoryStruct SetComponentsFromMemoryTarget (MemoryStruct memory)
    {
        memory.gameObject = memory.target.gameObject;
        memory.transform = memory.gameObject.transform;
        memory.phSolidBehaviour = memory.gameObject.GetComponent<PHSolidBehaviour>();
        return memory;
    }

    // 記憶上の位置と信頼度を更新する
    // revisionRateが1に近いほど正確に誤差を直し、0に近いほどそのまま
    public void UpdateMemory(MemoryStruct memory, float revisionRate, float confidence)
    {
        int index = memories.IndexOf(memory);
        memory.memoryPos = revisionRate * memory.transform.position + (1 - revisionRate) * memory.memoryPos;
        memory.memoryRot = revisionRate * memory.transform.rotation.eulerAngles + (1 - revisionRate) * memory.memoryRot;
        memory.confidence = confidence;
        memories[index] = memory;
    }

    public void UpdatePosture (MemoryStruct memory, float revisionRate)
    {
        int index = memories.IndexOf(memory);
        memory.memoryPos = revisionRate * memory.transform.position + (1 - revisionRate) * memory.memoryPos;
        memory.memoryRot = revisionRate * memory.transform.rotation.eulerAngles + (1 - revisionRate) * memory.memoryRot;
        memories[index] = memory;
    }

    public void UpdateConfidence (MemoryStruct memory, float confidence)
    {
        int index = memories.IndexOf(memory);
        memory.confidence = confidence;
        memories[index] = memory;
    }
}

[CustomEditor(typeof(Memory)), CanEditMultipleObjects]
public class MemoryEditor : Editor
{
    List<Memory.MemoryStruct> memories;
    GUIStyle style = new GUIStyle();

    private void Awake()
    {
        Memory originScript = target as Memory;
        memories = originScript.Memories;
        style = new GUIStyle();
    }

    void OnSceneGUI()
    {
        //　記憶の位置姿勢をSceneで調整する
        for (int i = 0; i < memories.Count; i++)
        {
            if (memories[i].isDrawing && memories[i].gameObject != null)
            {
                // ハンドルのオブジェクト名表示
                Handles.Label(memories[i].memoryPos, memories[i].gameObject.name, style);

                Memory.MemoryStruct temp = memories[i];

                // 位置のハンドル
                EditorGUI.BeginChangeCheck();
                Vector3 newPos = Handles.PositionHandle(memories[i].memoryPos, Quaternion.Euler(memories[i].memoryRot));
                if (EditorGUI.EndChangeCheck())
                {
                    temp.memoryPos = newPos;
                }

                // 姿勢のハンドル
                EditorGUI.BeginChangeCheck();
                Quaternion newRot = Handles.RotationHandle(Quaternion.Euler(memories[i].memoryRot), memories[i].memoryPos);
                if (EditorGUI.EndChangeCheck())
                {
                    temp.memoryRot = newRot.eulerAngles;
                }

                memories[i] = temp;
            }
        }
    }
}