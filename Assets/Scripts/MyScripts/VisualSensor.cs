using MathNet.Numerics.LinearAlgebra;
using System.Collections.Generic;
using UnityEngine;

using VGent;

#if UNITY_EDITOR
using UnityEditor;


[DefaultExecutionOrder(-1)]
public class VisualSensor : MonoBehaviour
{
    private Character character;
    [SerializeField] private UseVRMLookAtForVGentLookController vrmLookController;

    [SerializeField] private float viewingAngle = 30f;
    [SerializeField] private float maxError = 0.03f;
    public float ViewingAngle
    {
        get { return viewingAngle; }
    }

    private Vector3 currentEyeDir;
    private Transform headTransform;

    // private Matrix<float> toHeadLocalMatrix;    // 数式上のA

    // 記憶上の物それぞれに対する視覚情報
    public struct VisualStruct
    {
        public bool isVisual;       // 見えているか
        public float angle;         // 視線との角度
        public float distance;      // 距離
        public Vector<float> visPos;    // 視覚情報としての位置
    };

    void Start()
    {
        character = GetComponent<Character>();
        headTransform = character.Body[HumanBodyBones.Head].transform;
    }

    void FixedUpdate()
    {
        currentEyeDir = vrmLookController.FindEyeDir();
    }

    // 頭から記憶対象までと目の角度を視覚情報としてまとめて返す
    public VisualStruct[] FindVisualInfo ()
    {
        VisualStruct[] visualList = new VisualStruct[character.Memory.Memories.Count];
        List<Memory.MemoryStruct> memories = character.Memory.Memories;

        // 記憶対象に対して視覚情報を取る
        for (int i = 0; i < memories.Count; i++)
        {
            Vector3 targetPos = memories[i].transform.position;
            VisualStruct temp = FindVisualStruct(targetPos);
            // 求められた位置情報に誤差を与える
            float e = maxError * (0.2f * temp.angle + 1) * temp.distance;
            targetPos.x += Random.Range(-e, e);
            targetPos.y += Random.Range(-e, e);
            targetPos.z += Random.Range(-e, e);
            temp.visPos = Vector<float>.Build.Dense(new float[] { targetPos.x, targetPos.y, targetPos.z });
            visualList[i] = temp;
        }
        return visualList;
    }

    private VisualStruct FindVisualStruct(Vector3 pos)
    {
        VisualStruct result = new VisualStruct();
        result.angle = Vector3.Angle(pos - headTransform.position, currentEyeDir);
        result.distance = Vector3.Distance(pos, headTransform.position);
        if (Mathf.Abs(result.angle) < viewingAngle)
        {
            result.isVisual = true;
        }

        return result;
    }

    // 視線のギズモ表示
    void OnDrawGizmosSelected ()
    {
        if (EditorApplication.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(character.Body[HumanBodyBones.Head].transform.position, vrmLookController.FindEyeDir() * 0.3f);
        }
    }
}
# endif