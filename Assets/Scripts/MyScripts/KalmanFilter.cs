using MathNet.Numerics.LinearAlgebra;
using UnityEngine;

using VGent;

[DefaultExecutionOrder(0)]
public class KalmanFilter : MonoBehaviour
{
    private Character character;
    [SerializeField] private bool isUsing = true;   // falseの場合、フィルタを使わず正確な位置を記憶する

    private VisualSensor.VisualStruct[] Visual;
    private TactileSensor.TactileStruct[] Tactile;

    private Matrix<float> matI;     // 基本行列(3x3)
    private Matrix<float> matQ;     // 予測誤差行列Q
    private Matrix<float> matR;     // 観測誤差行列Rの基準
    private Matrix<float>[] matPs;   // 位置記憶の共分散行列

    private const float beliefAddition = 0.1f;      // 動作の結果によって増える信念の強さ
    private const float beliefReduction = 0.2f;      // 動作の結果によって減る信念の強さ

    [SerializeField] float fadeRate = 1f;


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
            { 0.2f, 0f, 0f, 0 },
            { 0f, 0.1f, 0f, 0 },
            { 0f, 0f, 0.2f, 0 },
            { 0, 0, 0, 0 }
        });
        matR = Matrix<float>.Build.DenseOfArray(new float[,]
        {
            { 0.2f, 0f, 0f},
            { 0f, 0.1f, 0f},
            { 0f, 0f, 0.2f}
        });
        matQ *= 0.02f * 0.01f * fadeRate;
        matPs = new Matrix<float>[character.Memory.Memories.Count];
        for (int i = 0; i < matPs.Length; i++)
        {
            matPs[i] = 1e3f * matQ;
        }
    }

    private void FixedUpdate()
    {
        if (!isUsing)
        {
            for (int i = 0; i < matPs.Length; i++)
            {
                // 今の正確な位置で記憶を更新する
                character.Memory.RevisePosture(i, 1);
                // 信念も1とする
                character.Memory.UpdateBelief(i, 1);
            }
            return;
        }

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
                character.Memory.UpdateBelief(i, 1);
                continue;
            }

            // 予測による分布の更新
            matPs[i] += matQ;

            // 感覚情報による分布の更新
            Vector3 xVector3 = character.Memory.Memories[i].memoryPos;
            Vector<float> x = Vector<float>.Build.DenseOfArray(new float[]
                { xVector3.x, xVector3.y, xVector3.z, 1 });

            Vector<float> e = Visual[i].polar - character.VisualSensor.FindPolar(x);
            Matrix<float> matH = character.VisualSensor.FindObservationMatrix(x);
            Matrix<float> matS = matH * matPs[i] * matH.Transpose() + FindMatR(Visual[i], Tactile[i]);
            Matrix<float> matK = matPs[i] * matH.Transpose() * matS.Inverse();

            x += matK * e;
            matPs[i] = (matI - matK * matH) * matPs[i];

            // 記憶の更新
            float belief = DevToBelief(matPs[i]);
            character.Memory.UpdateMemory(i, new Vector3(x[0], x[1], x[2]), belief);
        }
    }

    // 動作の成功によってi番目のオブジェクトの信念を強める
    public void RaiseBelief(int ind, float currentBelief)
    {
        // 信念の強さの求め方に応じて、currentBelief+additionalBeliefがbeliefになるようPを更新する
        float belief = Mathf.Clamp01(currentBelief + beliefAddition);
        float norm1 = (float)(matPs[ind].Diagonal().L2Norm());
        float norm2 = ((1f / belief) - 1f) / 100f;
        matPs[ind] *= norm2 / norm1;

        character.Memory.UpdateBelief(character.Memory.Memories[ind], DevToBelief(matPs[ind]));
    }

    // 動作の失敗によってi番目のオブジェクトの信念を弱める
    public void LowerBelief(int ind, float currentBelief)
    {
        // 信念の強さの求め方に応じて、currentBelief+additionalBeliefがbeliefになるようPを更新する
        float belief = Mathf.Clamp(currentBelief - beliefReduction, 0.1f, 1f);
        float norm1 = (float)(matPs[ind].Diagonal().L2Norm());
        float norm2 = ((1f / belief) - 1f) / 100f;
        matPs[ind] *= norm2 / norm1;

        character.Memory.UpdateBelief(character.Memory.Memories[ind], DevToBelief(matPs[ind]));
    }

    // 行列Rを求める
    private Matrix<float> FindMatR (VisualSensor.VisualStruct visual, TactileSensor.TactileStruct tactile)
    {
        float scale;
        if (visual.isVisual)
        {
            scale = (0.2f * visual.angle + 1) * visual.polar[0] * visual.polar[0] * 0.03f;
        }
        else if (tactile.isTactile)
        {
            scale = 1f;
        }
        else
        {
            scale = 1e4f;
        }
        return matR * scale * character.SensorErrorRate;
    }

    // 分散から信念の強さを求める
    private float DevToBelief (Matrix<float> matP)
    {
        float result = 1f / (1f + (float)(matP.Diagonal().L2Norm()) * 100f);
        // 信念が十分に強いなら１とすることで、0～1が返るようにする
        if (result > 0.97f)
        {
            result = 1f;
        }
        return result;
    }
}
