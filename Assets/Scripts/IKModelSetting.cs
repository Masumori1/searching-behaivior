using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VGent;
using System;
using SprCs;

#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[CustomEditor(typeof(IKModelSetting))]
public class IKModelSettingEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var ikModelSetting = (IKModelSetting)target;
        base.OnInspectorGUI();
        if (GUILayout.Button("CreateIKModel"))
        {
            ikModelSetting.CreateIKModel();
        }
    }
}
#endif

public class IKModelSetting : MonoBehaviour
{
    public Body body;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CreateIKModel()
    {
        var animator = GetComponent<Animator>();
        if(animator.GetComponent<RootMotion.FinalIK.VRIK>() == null)
        {
            Debug.LogError("VRIKをアタッチしてください");
            return;
        }
        // VRIKに必要なものをアタッチ
        var vrIKModifyer = Undo.AddComponent<VRIKModifyer>(this.gameObject);
        vrIKModifyer.useVRoidSetting = false;
        Undo.AddComponent<WristRotationFix>(this.gameObject);

        // SkinnedMeshRendererをすべてオフ
        var skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach(var skinnedMeshRenderer in skinnedMeshRenderers)
        {
            Undo.RecordObject(skinnedMeshRenderer, "SkinnedMeshRenderer Off");
            skinnedMeshRenderer.enabled = false;
        }
        // ゲームオブジェクトにそれぞれTracerをアタッチ
        foreach(HumanBodyBones humanBodyBone in Enum.GetValues(typeof(HumanBodyBones)))
        {
            var bone = body[humanBodyBone];
            if (bone != null && bone.joint != null)
            {
                var ballJoint = bone.joint as PHBallJointBehaviour;
                if(ballJoint != null)
                {
                    var ikModelBone = animator.GetBoneTransform(humanBodyBone);
                    if(bone.name == "Hips")
                    {
                        var nonDynamicalTracer = Undo.AddComponent<GameObjectToNonDynamicalPHSolidTracer>(ikModelBone.gameObject);
                        nonDynamicalTracer.srcObject = ikModelBone.gameObject;
                        nonDynamicalTracer.destSolid = bone.solid;
                    }
                    else
                    {
                        var ballJointTracer = Undo.AddComponent<GameObjectToPHBallJointTracer>(ikModelBone.gameObject);
                        ballJointTracer.srcBonePlug = ikModelBone.gameObject;
                        ballJointTracer.srcBoneSocket = ikModelBone.parent.gameObject;
                        ballJointTracer.destJoint = ballJoint;
                    }
                }
            }
        }
    }
}
