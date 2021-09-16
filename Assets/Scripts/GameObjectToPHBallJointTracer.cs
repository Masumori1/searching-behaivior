using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprUnity;
using SprCs;

public class GameObjectToPHBallJointTracer : MonoBehaviour {

    public GameObject srcBoneSocket;
    public GameObject srcBonePlug;

    public PHBallJointBehaviour destJoint;

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    private Quaternion relativeRotAvatarToSolidSocket;
    private Quaternion relativeRotAvatarToSolidPlug;

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    void Start() {
        relativeRotAvatarToSolidSocket = Quaternion.Inverse(srcBoneSocket.transform.rotation) * destJoint.socket.transform.rotation;
        relativeRotAvatarToSolidPlug = Quaternion.Inverse(srcBonePlug.transform.rotation) * destJoint.plug.transform.rotation;
    }

    void FixedUpdate() {
        Posed socketPose = new Posed(); destJoint.phBallJoint.GetSocketPose(socketPose);
        Posed plugPose = new Posed(); destJoint.phBallJoint.GetPlugPose(plugPose);

        Quaterniond rotPlug = (srcBonePlug.transform.rotation * relativeRotAvatarToSolidPlug).ToQuaterniond() * plugPose.Ori();
        Quaterniond rotSocket = (srcBoneSocket.transform.rotation * relativeRotAvatarToSolidSocket).ToQuaterniond() * socketPose.Ori();

        Quaterniond target = rotSocket.Inv() * rotPlug;
        destJoint.phBallJoint.SetTargetPosition(target);

        // SetTargetVelocityも必要になるっぽい

        // 関節角速度にリミットをかける機能が必要（入力関節角度が１回転してしまうような場合がありうるので）
    }

    // Tracerの種類
    // -- PHBallJoint
    // -- PHSpring
    // -- Non Dynamical Solid  (Fixed Solidは別?)
    // -- ShapePose

    // Hipsが動くときはBaseを動かさないといけない


    // デバッグ情報
    // -- 計算された目標位置の表示

}
