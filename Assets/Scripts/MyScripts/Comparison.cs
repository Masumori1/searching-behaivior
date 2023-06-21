using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using SprUnity;
using SprCs;
using VGent;

[DefaultExecutionOrder(0)]
public class Comparison : MonoBehaviour
{
    [SerializeField] private PHSceneBehaviour phSceneBehaviour;
    private PHSceneIf phScene;

    private List<VisualSensor.VisualStruct> realVisual, expectedVisual;
    private List<TactileSensor.TactileStruct> realTactile, expectedTactile;

    private Character character;

    private void Start()
    {
        phScene = phSceneBehaviour.phScene;
        character = GetComponent<Character>();
    }

    private void FixedUpdate()
    {
        if (phScene == null)
        {
            return;
        }

        // 実際の感覚情報を受け取る
        realVisual = character.VisualSensor.FindVisualInfo();
        //realTactile = character.TactileSensor.FindTactileInfo();


        // 感覚情報の統合



        // 記憶の更新


        // 今の状態を保存する
        ObjectStatesIf state = ObjectStatesIf.Create();
        state.SaveState(phScene);

        // 記憶位置にオブジェクトを置きなおす

        // １ステップ進めて次の予測感覚情報を受け取る
        phScene.Step();
        expectedVisual = character.VisualSensor.FindVisualInfo();
        expectedTactile = character.TactileSensor.FindTactileInfo();


        // 元の状態に戻す
        state.LoadState(phScene);

        // 外で本来の1ステップ分進むので、ここはこれで終了
    }
}
