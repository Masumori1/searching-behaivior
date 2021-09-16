using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprUnity;
using VGent;
// AnimatorがInput用とOutput用の二つある場合、一つのAnimatorがInputとOutputを兼ねる場合が可能だが
// 一つのAnimatorの場合、AnimatorControllerですべての関節を更新されないとシミュレーションの結果が目標角度になり問題がある
[DefaultExecutionOrder(0)]
public class AnimationTraceController : TraceController {
    private bool isFirst = true;
    protected override void AddCallBack() {
        // animator.enabledがtrueだとFixedUpadateの後で更新されるためfalseにしておく
        animator.enabled = false;
        // animationしないならanimatorのUpdateは呼ばない
        if (animator.runtimeAnimatorController != null) {
            phSceneBehaviour.AddFixedUpadateCallback(UpdateAnimator, PHSceneBehaviour.CallbackPriority.BeforeStep, 0);
        }
        phSceneBehaviour.AddFixedUpadateCallback(UpdateTraceJointStates, PHSceneBehaviour.CallbackPriority.BeforeStep, 1);
        phSceneBehaviour.AddFixedUpadateCallback(UpdateTargVelPos, PHSceneBehaviour.CallbackPriority.BeforeStep, 2);
    }
    //void FixedUpdate() {
    //    // FixedUpdateでanimator.Updateをやらないと描画されないためAnimatorのUpdateModeが何であれFixedUpdateでanimator.Updateする
    //    UpdateAnimator();
    //    UpdateTraceJointStates();
    //    UpdateTargVelPos();
    //}
    void UpdateAnimator() {
        animator.Update(Time.deltaTime);
    }
    private void OnDestroy() {
        if (phSceneBehaviour != null) { // プレイ終了時には実行順によってnullになる
            if (animator.runtimeAnimatorController != null) {
                phSceneBehaviour.DeleteFixedUpadateCallback(UpdateAnimator, PHSceneBehaviour.CallbackPriority.BeforeStep, 0);
            }
            phSceneBehaviour.DeleteFixedUpadateCallback(UpdateTraceJointStates, PHSceneBehaviour.CallbackPriority.BeforeStep, 1);
            phSceneBehaviour.DeleteFixedUpadateCallback(UpdateTargVelPos, PHSceneBehaviour.CallbackPriority.BeforeStep, 2);
        }
    }
    protected override void GetPairs() {
        body = GetComponent<Body>();
        tracePairs = new List<TracePair>();
        if (body == null) {
            Debug.LogError("TraceController.csをアタッチするオブジェクトにBodyをアタッチしてください");
            return;
        }

        // animatorがnullの場合はbodyのanimatorを使用するが、runtimeAnimatorControllerがnullなら全身の角度が更新されないため
        if (animator == null && body.animator != null /*&& body.animator.runtimeAnimatorController != null*/) {
            animator = body.animator;
        }

        if (animator == null) {
            Debug.LogError("AnimatorTraceControllerのAnimatorがnull");
        }
        Dictionary<string, HumanBodyBones> labelToBoneId = new Dictionary<string, HumanBodyBones>();
        for (int i = 0; i < (int)HumanBodyBones.LastBone; i++) {
            labelToBoneId[((HumanBodyBones)i).ToString()] = (HumanBodyBones)i;
        }
        foreach (var bone in body.bones) {
            TracePair pair = new TracePair(bone);
            if (!labelToBoneId.ContainsKey(bone.label)) {
                //Debug.Log(pair.label + "がTrace用アバターにない");
                // BaseのBone
                if (bone.parent == null) {
                    pair.srcAvatarBone = animator.gameObject;
                    tracePairs.Add(pair);
                }
                continue;
            }
            var avatarBone = animator.GetBoneTransform(labelToBoneId[bone.label]);
            // <!!> avatarBoneがnullの場合がある?
            if (avatarBone != null) {
                pair.srcAvatarBone = avatarBone.gameObject;
                tracePairs.Add(pair);
            }
        }
    }
}
