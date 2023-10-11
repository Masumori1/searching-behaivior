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

    [SerializeField] private float viewingAngle = 30;
    public float ViewingAngle
    {
        get { return viewingAngle; }
    }

    private Vector3 currentEyeDir;
    private Transform headTransform;

    private Matrix<float> toHeadLocalMatrix;    // 数式上のA

    // 記憶上の物それぞれに対する視覚情報
    public struct VisualStruct
    {
        public bool isVisual;   // 見えているか
        public float angle;     // 視線との角度
        public Vector<float> polars;    // 極座標 (距離, 縦方向の角度, 横方向の角度)
    };

    void Start()
    {
        character = GetComponent<Character>();
        headTransform = character.Body[HumanBodyBones.Head].transform;
        toHeadLocalMatrix = FindToHeadLocalMatrix();
    }

    void FixedUpdate()
    {
        toHeadLocalMatrix = FindToHeadLocalMatrix();    // 頭の姿勢に応じて毎ステップ更新
        currentEyeDir = vrmLookController.FindEyeDir();
    }

    // 頭から記憶対象までと目の角度を視覚情報としてまとめて返す
    public VisualStruct[] FindVisualInfo ()
    {
        VisualStruct[] visualList = new VisualStruct[character.Memory.Memories.Count];
        List<Memory.MemoryStruct> memories = character.Memory.Memories;

        // 記憶対象に対して視覚情報を取る
        for (int i = 0; i < character.Memory.Memories.Count; i++)
        {
            VisualStruct temp = new VisualStruct();
            Vector3 targetPos = memories[i].transform.position;
            Vector3 headToTarget = targetPos - headTransform.position;
            temp.angle = Vector3.Angle(currentEyeDir, headToTarget);
            if (temp.angle <= viewingAngle)
            {
                temp.isVisual = true;
            }
            else
            {
                temp.isVisual = false;
            }
            temp.polars = FindPolars(targetPos);
            // TODO
            // 上の極座標に誤差を加える

            visualList[i] = temp;
        }
        return visualList;
    }

    // 与えられた推定位置から観測行列（数式上のH_k）を求める
    public Matrix<float> FindObservationMatrix (Vector<float> pos)
    {
        float depth2 = pos[0] * pos[0] + pos[1] * pos[1] + pos[2] * pos[2];
        float depth  = Mathf.Sqrt(depth2);
        float x2plusz2 = pos[0] * pos[0] + pos[2] * pos[2];
        float sqrtx2plusz2 = Mathf.Sqrt(x2plusz2);

        Matrix<float> matH = Matrix<float>.Build.DenseOfArray(new float[,]
        {
            { pos[0] / depth, pos[1] / depth, pos[2]/depth, 0 },
            { pos[0] * pos[1] / (depth * sqrtx2plusz2), -sqrtx2plusz2 / depth, pos[1] * pos[2] / (depth * sqrtx2plusz2), 0 },
            { pos[2] / x2plusz2, 0, -pos[0] / x2plusz2, 0 }
        });
        return matH * toHeadLocalMatrix;
    }

    // 与えられたワールド座標から視覚の極座標を求める
    public Vector<float> FindPolars (Vector3 posWVector3)
    {
        Vector<float> posW = Vector<float>.Build.DenseOfArray(new float[]
            {
                posWVector3.x, posWVector3.y, posWVector3.z
            });
        return FindPolars(posW);
    }

    // (x, y, z)から極座標を返す
    public Vector<float> FindPolars(Vector<float> posW)
    {
        Vector<float> result = Vector<float>.Build.Dense(3);

        // 頭中心のローカル変換
        Vector<float> posW2 = Vector<float>.Build.DenseOfArray(new float[]{ posW[0], posW[1], posW[2], 1});
        Vector<float> posL = toHeadLocalMatrix * posW2;

        result[0] = Mathf.Sqrt(posL[0] * posL[0] + posL[1] * posL[1] + posL[2] * posL[2]);
        result[1] = Mathf.Atan2(-posL[1], Mathf.Sqrt(posL[0] * posL[0] + posL[2] * posL[2]));
        result[2] = Mathf.Atan2(posL[0], posL[2]);

        return result;
    }

    // ワールド座標を頭中心のローカル座標に変換する行列を求める
    private Matrix<float> FindToHeadLocalMatrix ()
    {
        Matrix<float> mat;
        Vector3 pos = headTransform.position;
        Quaternion rot = Quaternion.FromToRotation(new Vector3(0, 0, 1), currentEyeDir);

        // ローカル→ワールドの行列を定義
        mat = Matrix<float>.Build.DenseOfArray(new float[,]
        {
                { (rot.x*rot.x - rot.y*rot.y - rot.z*rot.z + rot.w*rot.w), (2*(rot.x*rot.y + rot.z*rot.w)), (2*(rot.x*rot.z - rot.y*rot.w)), pos.x },
                { (2*(rot.x*rot.y - rot.z*rot.w)), (-rot.x*rot.x + rot.y*rot.y - rot.z*rot.z + rot.w*rot.w), (2*(rot.y*rot.z + rot.x*rot.w)), pos.y },
                { (2*(rot.x*rot.z + rot.y*rot.w)), (2*(rot.y*rot.z - rot.x*rot.w)), (-rot.x*rot.x - rot.y*rot.y + rot.z*rot.z + rot.w*rot.w), pos.z },
                { 0, 0, 0, 1 }
        });

        mat = mat.Inverse();    // ワールド→ローカルにする
        return mat;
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