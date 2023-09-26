using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using SprUnity;
using SprCs;
using VGent;

[DefaultExecutionOrder(0)]
public class CompareAndUpdate : MonoBehaviour
{/*
    private VisualSensor.VisualStruct[] realVisual, expectedVisual;
    private TactileSensor.TactileStruct[] realTactile, expectedTactile;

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
        realVisual = character.VisualSensor.FindVisualInfo();
        realTactile = character.TactileSensor.FindTactileInfo();


        // 感覚情報の比較、更新
        CompareResultAndUpdateMemories();


        // 今の状態を保存する
        ObjectStatesIf state = ObjectStatesIf.Create();
        state.SaveState(character.PHScene);

        // 記憶位置にオブジェクトを置きなおす

        // １ステップ進めて次の予測感覚情報を受け取る
        character.PHScene.Step();
        expectedVisual = character.VisualSensor.FindVisualInfo();
        expectedTactile = character.TactileSensor.FindTactileInfo();

        // 予測のための記憶位置の更新
        character.Memory.UpdateMemoryPostureFromTransform();


        // 元の状態に戻す
        state.LoadState(character.PHScene);

        // 外で本来の1ステップ分進むので、ここはこれで終了
    }

    private void CompareResultAndUpdateMemories ()
    {
        if (expectedVisual == null)
        {

        }
    }*/
}
