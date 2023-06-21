using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VGent;

// ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----
// VGentのLookControllerが目を動かすためにVRMLookAtを使えるようにハンドラを追加するビヘイビア
// 注） スクリプト実行順をBodyより後にしてください。

[DefaultExecutionOrder(10)]
public class UseVRMLookAtForVGentLookController : MonoBehaviour {

    public Body body;
    public VRM.VRMLookAtHead vrmLookAt;

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    private GameObject eyeTarget;

    // 目が向いている方向を返す
    public Vector3 FindEyeDir ()
    {
        Vector3 result = eyeTarget.transform.position - body["Head"].transform.position;
        return result.normalized;
    }

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    void Start() {
        eyeTarget = new GameObject("VRMEyeTarget");
        eyeTarget.transform.parent = this.transform;

        vrmLookAt.Target = eyeTarget.transform;
        vrmLookAt.Head = body["Head"].transform;

        body.lookController.OnEyeAngleChange += OnEyeAngleChange;
    }

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    public void OnEyeAngleChange(Vector2 eyeAngle) {
        Vector3 targetEyeDirection = body.transform.rotation * Quaternion.Euler(eyeAngle[0], eyeAngle[1], 0) * Vector3.forward;
        eyeTarget.transform.position = body["Head"].transform.position + targetEyeDirection;
    }
}
