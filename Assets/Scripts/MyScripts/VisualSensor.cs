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
    public float ViewingAngle
    {
        get { return viewingAngle; }
    }

    private Vector3 currentEyeDir;
    public Vector3 CurrentEyeDir
    {
        get { return currentEyeDir; }
    }
    private Transform headTransform;
    public Transform HeadTransform
    {
        get { return headTransform; }
    }

    private Matrix<float> toHeadLocalMatrix;    // 数式上のA

    // 記憶上の物それぞれに対する視覚情報
    public struct VisualStruct
    {
        public bool isVisual;       // 見えているか
        public float angle;         // 視線との角度
        public Vector<float> polar; // 頭中心の視線方向の極座標（距離、縦方向の角度、横方向の角度）
    };

    void Start()
    {
        character = GetComponent<Character>();
        headTransform = character.Body[HumanBodyBones.Head].transform;
        FindToHeadLocalMatrix();
    }

    void FixedUpdate()
    {
        currentEyeDir = vrmLookController.FindEyeDir();
        FindToHeadLocalMatrix();
    }

    // 頭から記憶対象までと目の角度を視覚情報としてまとめて返す
    public VisualStruct[] FindVisualInfo (TactileSensor.TactileStruct[] tactileInfos)
    {
        VisualStruct[] visualList = new VisualStruct[character.Memory.Memories.Count];
        List<Memory.MemoryStruct> memories = character.Memory.Memories;

        // 記憶対象に対して視覚情報を取る
        for (int i = 0; i < memories.Count; i++)
        {
            Vector3 targetPos = memories[i].transform.position;
            VisualStruct temp = FindVisualStruct(targetPos);
            temp.polar = FindPolar(memories[i].transform.position);
            // 求められた位置情報に誤差を与える
            temp.polar = AddErrorForPolar(temp, tactileInfos[i].isTactile);

            visualList[i] = temp;
        }
        return visualList;
    }

    private VisualStruct FindVisualStruct(Vector3 pos)
    {
        VisualStruct result = new VisualStruct();
        result.angle = Vector3.Angle(pos - headTransform.position, currentEyeDir);
        result.polar = FindPolar(pos);
        if (Mathf.Abs(result.angle) < viewingAngle)
        {
            result.isVisual = true;
        }

        return result;
    }

    private Vector<float> AddErrorForPolar (VisualStruct visual,  bool tactile)
    {
        float scale = character.SensorErrorRate * 0.005f;
        if (visual.isVisual)
        {
            scale *= (0.2f * visual.angle + 1) * visual.polar[0];
        }
        else if (tactile)
        {
            scale *= 1f;
        }
        else
        {
            scale *= 10f;
        }
        scale *= character.SensorErrorRate;

        visual.polar[0] += Random.Range(-scale, scale);
        visual.polar[1] += Random.Range(-scale, scale);
        visual.polar[2] += Random.Range(-scale, scale) * 2f;
        return visual.polar;
    }

    // 与えられた推定位置から観測行列（数式上のH_k）を求める
    public Matrix<float> FindObservationMatrix(Vector<float> pos)
    {
        // posをローカル座標に変換するためにアフィン変換も行う
        Vector<float> pos2 = Vector<float>.Build.DenseOfArray(new float[] { pos[0], pos[1], pos[2], 1 });
        pos2 = toHeadLocalMatrix * pos2;

        float depth2 = pos2[0] * pos2[0] + pos2[1] * pos2[1] + pos2[2] * pos2[2];
        float depth = Mathf.Sqrt(depth2);
        float x2plusz2 = pos2[0] * pos2[0] + pos2[2] * pos2[2];
        float sqrtx2plusz2 = Mathf.Sqrt(x2plusz2);

        Matrix<float> matH = Matrix<float>.Build.DenseOfArray(new float[,]
        {
            { pos2[0] / depth, pos2[1] / depth, pos2[2]/depth, 0 },
            { pos2[0] * pos2[1] / (depth2 * sqrtx2plusz2), -sqrtx2plusz2 / depth2, pos2[1] * pos2[2] / (depth2 * sqrtx2plusz2), 0 },
            { pos2[2] / x2plusz2, 0, -pos2[0] / x2plusz2, 0 }
        });
        return matH * toHeadLocalMatrix;
    }

    // 与えられたワールド座標から極座標を求める
    public Vector<float> FindPolar (Vector3 wPos)
    {
        return FindPolar(Vector<float>.Build.DenseOfArray( new float[] { wPos.x, wPos.y, wPos.z, 1 }));
    }

    // ワールド座標(x, y, z, 1)をローカル変換して極座標を求める
    public Vector<float> FindPolar (Vector<float> wPos)
    {
        // ワールドからローカルに変換する
        Vector<float> lPos = toHeadLocalMatrix * wPos;

        Vector<float> result = Vector<float>.Build.Dense(3);
        result[0] = Mathf.Sqrt(lPos[0] * lPos[0] + lPos[1] * lPos[1] + lPos[2] * lPos[2]);
        result[1] = Mathf.Atan2(-lPos[1], Mathf.Sqrt(lPos[0] * lPos[0] + lPos[2] * lPos[2]));
        result[2] = Mathf.Atan2(lPos[0], lPos[2]);
        return result;
    }

    // ワールド座標を頭中心のローカル座標に変換する行列を求める
    private void FindToHeadLocalMatrix()
    {
        // 頭の位置姿勢と目の方向からローカル座標の位置姿勢を求める
        Vector3 pos = headTransform.position;
        Quaternion rot = Quaternion.FromToRotation(new Vector3(0, 0, 1), currentEyeDir);

        // ローカル→ワールドの行列を定義
        Matrix<float> mat = Matrix<float>.Build.DenseOfArray(new float[,]
        {
                { (rot.x*rot.x - rot.y*rot.y - rot.z*rot.z + rot.w*rot.w), (2*(rot.x*rot.y + rot.z*rot.w)), (2*(rot.x*rot.z - rot.y*rot.w)), pos.x },
                { (2*(rot.x*rot.y - rot.z*rot.w)), (-rot.x*rot.x + rot.y*rot.y - rot.z*rot.z + rot.w*rot.w), (2*(rot.y*rot.z + rot.x*rot.w)), pos.y },
                { (2*(rot.x*rot.z + rot.y*rot.w)), (2*(rot.y*rot.z - rot.x*rot.w)), (-rot.x*rot.x - rot.y*rot.y + rot.z*rot.z + rot.w*rot.w), pos.z },
                { 0, 0, 0, 1 }
        });

        toHeadLocalMatrix = mat.Inverse();  // ワールド→ローカルにする
    }

    // 視線のギズモ表示
    void OnDrawGizmosSelected ()
    {
        if (EditorApplication.isPlaying)
        {
            Gizmos.color = Color.red;
            // Gizmos.DrawRay(character.Body[HumanBodyBones.Head].transform.position, vrmLookController.FindEyeDir() * 0.3f);
        }
    }
}
#endif