using UnityEditor;
using UnityEngine;
using System;
using System.Collections.Generic;
using VGent;

public class Memory : MonoBehaviour
{
    // 下のEditorのためにpublicだけど他から直接取得して欲しくない
    public MemoryStruct[] memories;
    private Transform[] memoryTransforms;
    private PHSolidBehaviour[] memoryPHSolidBehaviours;

    [SerializeField] float defaultConfidence = 60f;

    [System.Serializable]
    public struct MemoryStruct
    {
        public bool isDrawing;
        public GameObject gameObject;
        public Vector3 memoryPos, memoryRot;
        public float confidence;
    }

    // 視覚に使う
    public Transform[] MemoryTransforms
    {
        get { return memoryTransforms; }
    }

    // 触覚に使う
    public PHSolidBehaviour[] MemoryPHSolidBehaiours
    {
        get { return memoryPHSolidBehaviours; }
    }

    public void Start()
    {
        // 記憶情報の初期化
        InitMemories();
    }

    // 記憶を更新する
    void UpdateMemories (GameObject target, float confidence, Vector3 position, Vector3 Rotation)
    {

    }

    private void FixedUpdate()
    {
        // TODO
        // 誤差乗せる
    }

    public void ChangePostureToMemories ()
    {
    }

    // 記憶情報の初期化
    public void InitMemories ()
    {
        // 記憶対象の取得
        MemoryTarget[] memoryTargets = FindObjectsOfType<MemoryTarget>();
        List<GameObject> memoryObjects = new List<GameObject>();
        foreach (MemoryTarget memory in memoryTargets)
        {
            memoryObjects.Add(memory.gameObject);
        }

        // それぞれの配列のサイズを確定する
        int length = memoryTargets.Length;
        memoryTransforms = new Transform[length];
        memoryPHSolidBehaviours = new PHSolidBehaviour[length];

        // すでにmemoriesに入っているもののTransformとPHSolidBehaviourを同じIndexにセットしてmemoryObjectsから消す
        // memoriesにあってMemoryTargetが付いていないものがあればログを残して中断
        foreach (MemoryStruct memory in memories)
        {
            int index = memoryObjects.IndexOf(memory.gameObject);
            if (index < 0)
            {
                Debug.Log(memory.gameObject.name + "はMemoryTargetが付いてない");
                return;
            }

            memoryTransforms[index] = memoryObjects[index].transform;
            memoryPHSolidBehaviours[index] = memoryObjects[index].GetComponent<PHSolidBehaviour>();
            memoryObjects.Remove(memory.gameObject);
        }

        Array.Resize(ref memories, length);

        int startIndex = length - 1;
        for (int i = 0; i < length; i++)
        {
            if (memories[i].gameObject == null)
            {
                startIndex = i;
                break;
            }
        }

        // memoriesも含め残りの要素を追加していく
        for (int i = startIndex; i < length; i++)
        {
            memories[i].gameObject = memoryObjects[0];
            memoryTransforms[i] = memoryObjects[0].transform;
            memoryPHSolidBehaviours[i] = memoryObjects[0].GetComponent<PHSolidBehaviour>();

            // 今の位置姿勢を記憶上の位置姿勢とする
            memories[i].memoryPos = memoryTransforms[i].position;
            memories[i].memoryRot = memoryTransforms[i].rotation.eulerAngles;
            memories[i].confidence = defaultConfidence;

            memoryObjects.Remove(memoryObjects[0]);
        }
    }
}

[CustomEditor(typeof(Memory)), CanEditMultipleObjects]
public class MemoryEditor : Editor
{
    Memory.MemoryStruct[] memories;
    GUIStyle style = new GUIStyle();

    private void Awake()
    {
        Memory originScript = target as Memory;
        memories = originScript.memories;
        style = new GUIStyle();
    }

    void OnSceneGUI()
    {

        //　記憶の位置姿勢をSceneで調整する
        for (int i = 0; i < memories.Length; i++)
        {
            if (memories[i].isDrawing && memories[i].gameObject != null)
            {
                // ハンドルのオブジェクト名表示
                Handles.Label(memories[i].memoryPos, memories[i].gameObject.transform.gameObject.name, style);

                // 位置のハンドル
                EditorGUI.BeginChangeCheck();
                Vector3 newPos = Handles.PositionHandle(memories[i].memoryPos, Quaternion.Euler(memories[i].memoryRot));
                if (EditorGUI.EndChangeCheck())
                {
                    memories[i].memoryPos = newPos;
                }

                // 姿勢のハンドル
                EditorGUI.BeginChangeCheck();
                Quaternion newRot = Handles.RotationHandle(Quaternion.Euler(memories[i].memoryRot), memories[i].memoryPos);
                if (EditorGUI.EndChangeCheck())
                {
                    memories[i].memoryRot = newRot.eulerAngles;
                }
            }
        }
    }
}