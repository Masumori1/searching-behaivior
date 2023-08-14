using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using SprUnity;
using SprCs;
using VGent;

[DefaultExecutionOrder(0)]
public class KalmanFilter : MonoBehaviour
{
    private VisualSensor.VisualStruct[] realVisual;
    private TactileSensor.TactileStruct[] realTactile;

    public struct BeliefDistribution
    {
        public float belief;
        public Vector3 meanPos, meanRot;    // 位置と姿勢の平均
        public Vector3 devPos, devRot;      // 位置と姿勢に対する標準偏差
    }
    private BeliefDistribution[] beliefDistributions;

    private Character character;

    private void Start()
    {
        character = GetComponent<Character>();

    }

    private void FixedUpdate()
    {
        if (character.PHScene == null)
        {
            return;
        }

        // 実際の感覚情報を受け取る
        realVisual  = character.VisualSensor.FindVisualInfo();
        realTactile = character.TactileSensor.FindTactileInfo();


        // 感覚情報と予測位置を比較して信念分布を更新

        // 記憶情報でシミュレーションして誤差を乗せて更新する
        // 今の状態を保存する
        ObjectStatesIf state = ObjectStatesIf.Create();
        state.SaveState(character.PHScene);

        // 記憶位置にオブジェクトを置きなおす
        character.Memory.ChangePostureToMemories();

        // シミュレーション
        character.PHScene.Step();

        // 視界の中心に近づくほど誤差を小さく、視覚外なら一定
        for (int i = 0; i < realVisual.Length; i++)
        {
            if (realVisual[i].isVisual)
            {
                AddError(character.Memory.Memories[i], realVisual[i].angle / character.VisualSensor.ViewingAngle);
            }
            else
            {
                AddError(character.Memory.Memories[i], 1f);
            }
        }


        // 記憶位置の更新
        // character.Memory.UpdateMemoryPostureFromTransform();


        // 元の状態に戻す
        state.LoadState(character.PHScene);
    }

    private void DoKalman ()
    {

    }


    // 分散から信念を求める、信念は0～1になるようにする
    private float DevToBelief (float dev)
    {
        return 1f / (1f + dev);
    }

    // 与えられたTransformにratioの割合で誤差を乗せる、ratioは0～1
    private void AddError (Memory.MemoryStruct memory, float ratio)
    {
        // TODO
        // 誤差の正しい乗せ方考える
        float posRatio = ratio * 0.01f;     // 標準的に位置に加わる誤差、Time.deltaTimeとかもかけるべき？
        // y座標は他と比べてほとんど誤差が乗らない、ただのRandomで良いかはわからない
        memory.transform.position = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f) / 100f) * posRatio
            + memory.transform.position;
        float rotRatio = ratio * 1f;        // 標準的に角度に加わる誤差
        // y軸以外の回転はあまり誤差が乗らない
        memory.transform.rotation = memory.transform.rotation
            * Quaternion.Euler(Random.Range(-1f, 1f) / 100f * rotRatio, Random.Range(-1f, 1f) * rotRatio, Random.Range(-1f, 1f) / 100f * rotRatio);

        // 位置姿勢の誤差乗せ結果を信念分布に反映する
    }
}
