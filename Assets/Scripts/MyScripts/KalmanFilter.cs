using MathNet.Numerics.LinearAlgebra;
using UnityEngine;

using SprCs;
using VGent;

[DefaultExecutionOrder(0)]
public class KalmanFilter : MonoBehaviour
{
    private VisualSensor.VisualStruct[] Visual;
    private TactileSensor.TactileStruct[] Tactile;

    private Matrix<float> matI;     // 基本行列(4x4)
    private Matrix<float> matQ;     // 予測誤差行列Q
    private Matrix<float>[] matPs;   // 位置記憶の共分散行列

    public struct BeliefDistribution
    {
        public float belief;
        public Vector3 meanPos, meanRot;    // 位置と姿勢の平均
        public Vector3 devPos, devRot;      // 位置と姿勢に対する標準偏差
    }

    private Character character;

    private void Start()
    {
        character = GetComponent<Character>();
        matI = Matrix<float>.Build.DenseOfArray(new float[,]
        {
            { 1, 0, 0, 0 },
            { 0, 1, 0, 0 },
            { 0, 0, 1, 0 },
            { 0, 0, 0, 1 }
        });
        matQ = Matrix<float>.Build.DenseOfArray(new float[,]
        {
            { 0.02f, 0, 0, 0 },
            { 0, 0.01f, 0, 0 },
            { 0, 0, 0.02f, 0 },
            { 0, 0, 0, 0 }
        });
        matPs = new Matrix<float>[character.Memory.Memories.Count];
        for (int i = 0; i < matPs.Length; i++)
        {
            matPs[i] = 2 * matQ;
        }
    }

    private void FixedUpdate()
    {
        // 感覚情報を受け取る
        Visual = character.VisualSensor.FindVisualInfo();
        Tactile = character.TactileSensor.FindTactileInfo();


        for (int i = 0; i < matPs.Length; i++)
        {
            // 放されていなければ正確な位置を知れるのでフィルタに通さない
            if (character.Memory.Memories[i].state != Memory.STATE.RELEASED)
            {
                character.Memory.RevisePosture(i, 1);
                matPs[i] = matQ;
                continue;
            }

            // 予測による分布の更新
            matPs[i] += matQ;

            // 感覚情報による分布の更新
            Vector3 xVector3 = character.Memory.Memories[i].memoryPos;
            Vector<float> x = Vector<float>.Build.DenseOfArray(new float[]
            {
                xVector3.x, xVector3.y, xVector3.z, 1
            });

            Matrix<float> matH = character.VisualSensor.FindObservationMatrix(x);

            Vector<float> e = Visual[i].polars - character.VisualSensor.FindPolars(x);
            Matrix<float> matS = matH * matPs[i] * matH.Transpose() + FindMatR(Visual[i], Tactile[i]);
            Matrix<float> matK = matPs[i] * matH.Transpose().Transpose() * matS.Inverse();
            x -= matK * e;
            matPs[i] = (matI - matK * matH) * matPs[i];

            // 記憶の更新
            float belief = DevToBelief(character.Memory.Memories[i].belief, matPs[i]);
            character.Memory.UpdateMemory(i, new Vector3(x[0], x[1], x[2]), belief);
        }
    }

    // 行列Rを求める
    private Matrix<float> FindMatR (VisualSensor.VisualStruct visual, TactileSensor.TactileStruct tactile)
    {
        Matrix<float> matR;
        if (visual.isVisual)
        {
            matR = Matrix<float>.Build.DenseOfArray(new float[,]
            {
                { 0.05f, 0.01f, 0.01f },
                { 0.1f, 2f, 0.05f },
                { 0.3f, 0.2f, 5f }
            });
            matR *= (visual.angle / character.VisualSensor.ViewingAngle + 3 * visual.polars[0]);
        }
        else if (tactile.isTactile)
        {
            matR = Matrix<float>.Build.DenseOfArray(new float[,]
            {
                { 0.2f, 0.04f, 0.04f },
                { 0.4f, 8f, 0.2f },
                { 1.2f, 0.8f, 20f }
            });
        }
        else
        {
            matR = Matrix<float>.Build.DenseOfArray(new float[,]
            {
                { float.MaxValue, float.MaxValue, float.MaxValue },
                { float.MaxValue, float.MaxValue, float.MaxValue },
                { float.MaxValue, float.MaxValue, float.MaxValue }
            });
        }
        return matR;
    }

    // 分散から信念を求める
    private float DevToBelief (float currentBelief, Matrix<float> matP)
    {
        return currentBelief + 0.2f / (1f + (float)matP.L2Norm());
    }
}
