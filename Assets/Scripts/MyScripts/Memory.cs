using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using VGent;

[DefaultExecutionOrder(-1)]
public class Memory : MonoBehaviour
{
    private Character character;
    [SerializeField] private List<MemoryStruct> memories;
    public List<MemoryStruct> Memories
    {
        get { return memories; }
    }

    [SerializeField] float defaultBelief = 0.6f;     // 0 ～ 1

    [System.Serializable]
    public struct MemoryStruct
    {
        public bool isDrawing;
        public MemoryTarget target;
        [HideInInspector] public GameObject gameObject;
        [HideInInspector] public Transform transform;
        [HideInInspector] public PHSolidBehaviour phSolidBehaviour;
        [HideInInspector] public STATE state;
        public Vector3 memoryPos;
        public float belief;
    }

    public enum STATE
    {
        RELEASED,   // 放されている状態、シミュレーションに誤差付ける
        GRABBED     // 掴まれている状態、シミュレーションに誤差を付けない
    }

    public void Start()
    {
        character = GetComponent<Character>();

        // 記憶情報の初期化
        InitMemories();
    }

    // 記憶情報の初期化
    public void InitMemories ()
    {
        // Inspectorで設定した数だけにサイズを絞る
        foreach (MemoryStruct memory in memories)
        {
            if (memory.target == null)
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
            temp.belief = defaultBelief;

            memories.Add(temp);
        }
    }

    // 状態更新
    public void UpdateMemoryState (GameObject target, STATE state)
    {
        int ind = FindIndexOfMemories(target);
        if (ind >= 0)
        {
            MemoryStruct tempMemory = memories[ind];
            tempMemory.state = state;
            memories[ind] = tempMemory;
        }
        else
        {
            Debug.Log("記憶対象以外が渡された");
        }
        return;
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
    public void ReviseMemory(MemoryStruct memory, float revisionRate, float belief)
    {
        int index = memories.IndexOf(memory);
        memory.memoryPos = revisionRate * memory.transform.position + (1 - revisionRate) * memory.memoryPos;
        memory.belief = belief;
        memories[index] = memory;
    }

    public void RevisePosture (int index, float revisionRate)
    {
        MemoryStruct memory = memories[index];
        memory.memoryPos = revisionRate * memory.transform.position + (1 - revisionRate) * memory.memoryPos;
        memories[index] = memory;
    }

    public void UpdateMemory (int index, Vector3 pos, float belief)
    {
        MemoryStruct memory = memories[index];
        memory.memoryPos = pos;
        memory.belief = belief;
        memories[index] = memory;
    }

    public void UpdatePosture(int index, Vector3 pos)
    {
        MemoryStruct memory = memories[index];
        memory.memoryPos = pos;
        memories[index] = memory;
    }

    public void UpdateBelief(int index, float belief)
    {
        MemoryStruct result = memories[index];
        result.belief = belief;
        memories[index] = result;
    }

    public void UpdateBelief (MemoryStruct memory, float belief)
    {
        int index = memories.IndexOf(memory);
        memory.belief = belief;
        memories[index] = memory;
    }

    // 動作の成功によって信念を強める
    public void RaiseBelief(GameObject obj)
    {
        // GameObjectからIndexを求めて後はFilterに任せる
        int ind = FindIndexOfMemories(obj);
        character.Filter.RaiseBelief(ind, memories[ind].belief);
    }

    // 動作の失敗によって信念を弱める
    public void LowerBelief(GameObject obj)
    {
        // GameObjectからIndexを求めて後はFilterに任せる
        int ind = FindIndexOfMemories(obj);
        if (ind < 0)
        {
            Debug.Log(obj.name + "は記憶対象ではありません");
            return;
        }
        character.Filter.LowerBelief(ind, memories[ind].belief);
    }

    public Vector3 GetPos (GameObject obj)
    {
        int index = FindIndexOfMemories(obj);
        return memories[index].memoryPos;
    }

    public float GetBelief (GameObject obj)
    {
        int index = FindIndexOfMemories(obj);
        return memories[index].belief;
    }

    private int FindIndexOfMemories (GameObject obj)
    {
        for (int i = 0; i < memories.Count; i++)
        {
            if (memories[i].gameObject == obj)
            {
                return i;
            }
        }
        return -1;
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
            if (memories[i].isDrawing && memories[i].target != null)
            {
                // ハンドルのオブジェクト名表示
                Handles.Label(memories[i].memoryPos, memories[i].target.gameObject.name, style);

                Memory.MemoryStruct temp = memories[i];

                // 位置のハンドル
                EditorGUI.BeginChangeCheck();
                Vector3 newPos = Handles.PositionHandle(memories[i].memoryPos, Quaternion.Euler(memories[i].target.gameObject.transform.rotation.eulerAngles));
                if (EditorGUI.EndChangeCheck())
                {
                    temp.memoryPos = newPos;
                }

                memories[i] = temp;
            }
        }
    }
}