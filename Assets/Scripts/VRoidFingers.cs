using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using System.Text.RegularExpressions;
using VGent;
using SprUnity;

#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[CustomEditor(typeof(VRoidFingers))]
public class VRoidFingersEditor : Editor {
    public override void OnInspectorGUI() {
        var fin = (VRoidFingers)target;
        base.OnInspectorGUI();
        if (GUILayout.Button("GetPa")) {
            fin.GetLeftPa();
        }
        if (GUILayout.Button("TestPa")) {
            fin.TestPa();
        }
        if (GUILayout.Button("GetGu")) {
            fin.GetLeftGu();
        }
        if (GUILayout.Button("TestGu")) {
            fin.TestGu();
        }
        if (GUILayout.Button("TestZero")) {
            fin.TestZero();
        }
        if (GUILayout.Button("add Preset")) {
            fin.SavePreset();
        }
    }
}
#endif
public class VRoidFingers : MonoBehaviour {
    public Body body;
    public ActionManager actionManager;
    Dictionary<HumanBodyBones, Transform> avatorBones;
    private bool isLoaded = false;
    HumanBodyBones[] LeftboneIds = {
                HumanBodyBones.LeftThumbProximal,
                HumanBodyBones.LeftThumbIntermediate,
                HumanBodyBones.LeftThumbDistal,
                HumanBodyBones.LeftIndexProximal,
                HumanBodyBones.LeftIndexIntermediate,
                HumanBodyBones.LeftIndexDistal,
                HumanBodyBones.LeftMiddleProximal,
                HumanBodyBones.LeftMiddleIntermediate,
                HumanBodyBones.LeftMiddleDistal,
                HumanBodyBones.LeftRingProximal,
                HumanBodyBones.LeftRingIntermediate,
                HumanBodyBones.LeftRingDistal,
                HumanBodyBones.LeftLittleProximal,
                HumanBodyBones.LeftLittleIntermediate,
                HumanBodyBones.LeftLittleDistal,
            };
    HumanBodyBones[] LThumb = {
                HumanBodyBones.LeftThumbProximal,
                HumanBodyBones.LeftThumbIntermediate,
                HumanBodyBones.LeftThumbDistal,
    };
    HumanBodyBones[] LIndex = {
                HumanBodyBones.LeftIndexProximal,
                HumanBodyBones.LeftIndexIntermediate,
                HumanBodyBones.LeftIndexDistal,
    };
    HumanBodyBones[] LMiddle = {
                HumanBodyBones.LeftMiddleProximal,
                HumanBodyBones.LeftMiddleIntermediate,
                HumanBodyBones.LeftMiddleDistal,
    };
    HumanBodyBones[] LRing = {
                HumanBodyBones.LeftRingProximal,
                HumanBodyBones.LeftRingIntermediate,
                HumanBodyBones.LeftRingDistal,
    };
    HumanBodyBones[] LLittle = {
                HumanBodyBones.LeftLittleProximal,
                HumanBodyBones.LeftLittleIntermediate,
                HumanBodyBones.LeftLittleDistal,
    };

    HumanBodyBones[] RightboneIds = {
                HumanBodyBones.RightThumbProximal,
                HumanBodyBones.RightThumbIntermediate,
                HumanBodyBones.RightThumbDistal,
                HumanBodyBones.RightIndexProximal,
                HumanBodyBones.RightIndexIntermediate,
                HumanBodyBones.RightIndexDistal,
                HumanBodyBones.RightMiddleProximal,
                HumanBodyBones.RightMiddleIntermediate,
                HumanBodyBones.RightMiddleDistal,
                HumanBodyBones.RightRingProximal,
                HumanBodyBones.RightRingIntermediate,
                HumanBodyBones.RightRingDistal,
                HumanBodyBones.RightLittleProximal,
                HumanBodyBones.RightLittleIntermediate,
                HumanBodyBones.RightLittleDistal,
            };

    HumanBodyBones[] RThumb = {
                HumanBodyBones.RightThumbProximal,
                HumanBodyBones.RightThumbIntermediate,
                HumanBodyBones.RightThumbDistal,
    };
    HumanBodyBones[] RIndex = {
                HumanBodyBones.RightIndexProximal,
                HumanBodyBones.RightIndexIntermediate,
                HumanBodyBones.RightIndexDistal,
    };
    HumanBodyBones[] RMiddle = {
                HumanBodyBones.RightMiddleProximal,
                HumanBodyBones.RightMiddleIntermediate,
                HumanBodyBones.RightMiddleDistal,
    };
    HumanBodyBones[] RRing = {
                HumanBodyBones.RightRingProximal,
                HumanBodyBones.RightRingIntermediate,
                HumanBodyBones.RightRingDistal,
    };
    HumanBodyBones[] RLittle = {
                HumanBodyBones.RightLittleProximal,
                HumanBodyBones.RightLittleIntermediate,
                HumanBodyBones.RightLittleDistal,
    };

    Dictionary<HumanBodyBones[], float> Fingers;
    public Dictionary<HumanBodyBones[], float> GetFingers
    {
        get { return Fingers; }
    }

    public float LThumbV = 0;
    public float LIndexV = 0;
    public float LMiddleV = 0;
    public float LRingV = 0;
    public float LLittleV = 0;

    public float RThumbV = 0;
    public float RIndexV = 0;
    public float RMiddleV = 0;
    public float RRingV = 0;
    public float RLittleV = 0;

    public float LeftFingers = 0;
    public float RightFingers = 0;

    [System.Serializable]
    public class FingerPreset {
        public string label;
        public float ratio = 0.01f;
        public float LThumbV = 0;
        public float LIndexV = 0;
        public float LMiddleV = 0;
        public float LRingV = 0;
        public float LLittleV = 0;
        public float LeftFingers = 0;

        public float RThumbV = 0;
        public float RIndexV = 0;
        public float RMiddleV = 0;
        public float RRingV = 0;
        public float RLittleV = 0;
        public float RightFingers = 0;
    }
    public List<FingerPreset> presets;

    Dictionary<HumanBodyBones, Quaternion> Pa;
    Dictionary<HumanBodyBones, Quaternion> Gu;
    public float ratio = 0.01f;

    public Animator animator;
    public string filename = "HakuHandPoses";
    public void GetLeftPa() {
        var handPose = HandPoses.GetHandPosesAsset(filename);
        var leftlpa = new Dictionary<HumanBodyBones, Quaternion>();
        var rightlpa = new Dictionary<HumanBodyBones, Quaternion>();
        int count = 0;
        foreach (var fin in LeftboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                //Debug.Log(fin.ToString() + bone.transform.localRotation);
                leftlpa.Add(fin, bone.transform.localRotation);
            }
        }
        for (int i = 0; i < LeftboneIds.Length; i++) {
            var bone = animator.GetBoneTransform(RightboneIds[i]);
            if (bone != null) {
                count++;
                var axis = new Vector3();
                float angle;
                var gpa = leftlpa[LeftboneIds[i]];
                gpa.ToAngleAxis(out angle, out axis);
                axis.x = -axis.x;
                rightlpa.Add(RightboneIds[i], Quaternion.AngleAxis(-angle, axis));
            }
        }
        //Debug.Log("count:" + count);
        handPose.SaveLeftPa(leftlpa);
        handPose.SaveRightPa(rightlpa);
    }
    public void TestPa() {
        var handPose = HandPoses.GetHandPosesAsset(filename);
        var leftlocalPa = handPose.GetLocalLeftPa();
        var rightlocalPa = handPose.GetLocalRightPa();
        int count = 0;
        foreach (var fin in LeftboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                bone.transform.localRotation = leftlocalPa[fin];
            }
        }
        foreach (var fin in RightboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                bone.transform.localRotation = rightlocalPa[fin];
            }
        }
        //Debug.Log("count :" + count);
    }
    // 左手から両手を作る
    public void GetLeftGu() {
        var handPose = HandPoses.GetHandPosesAsset(filename);
        var leftlgu = new Dictionary<HumanBodyBones, Quaternion>();
        var rightlgu = new Dictionary<HumanBodyBones, Quaternion>();
        int count = 0;
        foreach (var fin in LeftboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                //Debug.Log(fin.ToString() + bone.transform.localRotation);
                leftlgu.Add(fin, bone.transform.localRotation);
            }
        }
        for (int i = 0; i < LeftboneIds.Length; i++) {
            var bone = animator.GetBoneTransform(RightboneIds[i]);
            if (bone != null) {
                count++;
                var axis = new Vector3();
                float angle;
                var ggu = leftlgu[LeftboneIds[i]];
                ggu.ToAngleAxis(out angle, out axis);
                axis.x = -axis.x;
                rightlgu.Add(RightboneIds[i], Quaternion.AngleAxis(-angle, axis));
            }
        }
        //Debug.Log("count:" + count);
        handPose.SaveLeftGu(leftlgu);
        handPose.SaveRightGu(rightlgu);
    }
    public void TestGu() {
        var handPose = HandPoses.GetHandPosesAsset(filename);
        var localLeftGu = handPose.GetLocalLeftGu();
        var localRightGu = handPose.GetLocalRightGu();
        int count = 0;
        foreach (var fin in LeftboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                //Debug.Log(fin.ToString());
                bone.transform.localRotation = localLeftGu[fin];
            }
        }
        foreach (var fin in RightboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                //Debug.Log(fin.ToString());
                bone.transform.localRotation = localRightGu[fin];
            }
        }
        //Debug.Log("count :" + count);
    }
    public void TestZero() {
        int count = 0;
        foreach (var fin in LeftboneIds) {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null) {
                count++;
                bone.transform.localRotation = new Quaternion(0, 0, 0, 1);
            }
        }
        foreach (var fin in RightboneIds)
        {
            var bone = animator.GetBoneTransform(fin);
            if (bone != null)
            {
                count++;
                bone.transform.localRotation = new Quaternion(0, 0, 0, 1);
            }
        }
    }

    // Use this for initialization
    void Start() {
        if (body == null) {
            body = this.GetComponent<Body>();
        }
        if (avatorBones == null) {
            avatorBones = new Dictionary<HumanBodyBones, Transform>();
        }
        Fingers = new Dictionary<HumanBodyBones[], float>();
        Fingers.Add(LThumb, LThumbV);
        Fingers.Add(LIndex, LIndexV);
        Fingers.Add(LMiddle, LMiddleV);
        Fingers.Add(LRing, LRingV);
        Fingers.Add(LLittle, LLittleV);
        Fingers.Add(RThumb, RThumbV);
        Fingers.Add(RIndex, RIndexV);
        Fingers.Add(RMiddle, RMiddleV);
        Fingers.Add(RRing, RRingV);
        Fingers.Add(RLittle, RLittleV);

        var handPose = HandPoses.GetHandPosesAsset(filename);
        Pa = handPose.GetLocalLeftRightPa();
        Gu = handPose.GetLocalLeftRightGu();
    }

    // Update is called once per frame
    void Update() {
        if (!isLoaded) {
            if (body != null) {
                if (body.animator != null) {
                    foreach (var hbone in LeftboneIds) {
                        var tra = body.animator.GetBoneTransform(hbone);
                        avatorBones.Add(hbone, tra);
                    }
                    foreach (var hbone in RightboneIds) {
                        var tra = body.animator.GetBoneTransform(hbone);
                        avatorBones.Add(hbone, tra);
                    }
                    isLoaded = true;
                }
            }
        }
        if (isLoaded) {
            if (actionManager?.CurrentActions.Count != 0 && actionManager?.CurrentActions[0]?.Executer?.currentState != null) {
                LoadPreset(actionManager.CurrentActions[0].name+" "+actionManager.CurrentActions[0].Executer.currentState.name);
            }
            if (LeftFingers != 0) {
                LThumbV = LeftFingers;
                LIndexV = LeftFingers;
                LMiddleV = LeftFingers;
                LRingV = LeftFingers;
                LLittleV = LeftFingers;
            }
            if (RightFingers != 0) {
                RThumbV = RightFingers;
                RIndexV = RightFingers;
                RMiddleV = RightFingers;
                RRingV = RightFingers;
                RLittleV = RightFingers;
            }

            var LThumbVC = Mathf.Clamp(LThumbV, Fingers[LThumb] - ratio, Fingers[LThumb] + ratio);
            var LIndexVC = Mathf.Clamp(LIndexV, Fingers[LIndex] - ratio, Fingers[LIndex] + ratio);
            var LMiddleVC = Mathf.Clamp(LMiddleV, Fingers[LMiddle] - ratio, Fingers[LMiddle] + ratio);
            var LRingVC = Mathf.Clamp(LRingV, Fingers[LRing] - ratio, Fingers[LRing] + ratio);
            var LLittleVC = Mathf.Clamp(LLittleV, Fingers[LLittle] - ratio, Fingers[LLittle] + ratio);
            var RThumbVC = Mathf.Clamp(RThumbV, Fingers[RThumb] - ratio, Fingers[RThumb] + ratio);
            var RIndexVC = Mathf.Clamp(RIndexV, Fingers[RIndex] - ratio, Fingers[RIndex] + ratio);
            var RMiddleVC = Mathf.Clamp(RMiddleV, Fingers[RMiddle] - ratio, Fingers[RMiddle] + ratio);
            var RRingVC = Mathf.Clamp(RRingV, Fingers[RRing] - ratio, Fingers[RRing] + ratio);
            var RLittleVC = Mathf.Clamp(RLittleV, Fingers[RLittle] - ratio, Fingers[RLittle] + ratio);

            Fingers[LThumb] = Mathf.Clamp01(LThumbVC);
            Fingers[LIndex] = Mathf.Clamp01(LIndexVC);
            Fingers[LMiddle] = Mathf.Clamp01(LMiddleVC);
            Fingers[LRing] = Mathf.Clamp01(LRingVC);
            Fingers[LLittle] = Mathf.Clamp01(LLittleVC);
            Fingers[RThumb] = Mathf.Clamp01(RThumbVC);
            Fingers[RIndex] = Mathf.Clamp01(RIndexVC);
            Fingers[RMiddle] = Mathf.Clamp01(RMiddleVC);
            Fingers[RRing] = Mathf.Clamp01(RRingVC);
            Fingers[RLittle] = Mathf.Clamp01(RLittleVC);
            foreach (var finger in Fingers) {
                if (finger.Key.Length != 3) {
                    Debug.LogError("指がおかしい");
                }
                foreach (var finbone in finger.Key) {
                    if (body.animator != null) {
                        if (body[finbone] != null) {
                            body[finbone].transform.localRotation = Quaternion.Slerp(Pa[finbone], Gu[finbone], finger.Value);
                        } else {
                            avatorBones[finbone].localRotation = Quaternion.Slerp(Pa[finbone], Gu[finbone], finger.Value);
                        }
                    }
                }
            }
        }
    }

    public void SavePreset() {
        FingerPreset preset = new FingerPreset();
        preset.ratio = ratio;
        preset.LThumbV = LThumbV;
        preset.LIndexV = LIndexV;
        preset.LMiddleV = LMiddleV;
        preset.LRingV = LRingV;
        preset.LLittleV = LLittleV;
        preset.LeftFingers = LeftFingers;

        preset.RThumbV = RThumbV;
        preset.RIndexV = RIndexV;
        preset.RMiddleV = RMiddleV;
        preset.RRingV = RRingV;
        preset.RLittleV = RLittleV;
        preset.RightFingers = RightFingers;

        presets.Add(preset);
    }

    public void LoadPreset(string label) {
        foreach (var preset in presets) {
            if (preset.label.Contains(" ") && preset.label == label ||
                !preset.label.Contains(" ") && preset.label == Regex.Replace(label, " .*", "")) {
                ratio = preset.ratio;
                LThumbV = preset.LThumbV;
                LIndexV = preset.LIndexV;
                LMiddleV = preset.LMiddleV;
                LRingV = preset.LRingV;
                LLittleV = preset.LLittleV;
                LeftFingers = preset.LeftFingers;

                RThumbV = preset.RThumbV;
                RIndexV = preset.RIndexV;
                RMiddleV = preset.RMiddleV;
                RRingV = preset.RRingV;
                RLittleV = preset.RLittleV;
                RightFingers = preset.RightFingers;
            }
        }
    }

    public float FindCurrentDiff (FingerController.FINGERS finger, float val)
    {
        switch (finger)
        {
            case FingerController.FINGERS.LTHUMB:
                return Mathf.Abs(Fingers[LThumb] - val);

            case FingerController.FINGERS.LINDEX:
                return Mathf.Abs(Fingers[LIndex] - val);

            case FingerController.FINGERS.LMIDDLE:
                return Mathf.Abs(Fingers[LMiddle] - val);

            case FingerController.FINGERS.LRING:
                return Mathf.Abs(Fingers[LRing] - val);

            case FingerController.FINGERS.LLITTLE:
                return Mathf.Abs(Fingers[LLittle] - val);

            case FingerController.FINGERS.RTHUMB:
                return Mathf.Abs(Fingers[RThumb] - val);

            case FingerController.FINGERS.RINDEX:
                return Mathf.Abs(Fingers[RIndex] - val);

            case FingerController.FINGERS.RMIDDLE:
                return Mathf.Abs(Fingers[RMiddle] - val);

            case FingerController.FINGERS.RRING:
                return Mathf.Abs(Fingers[RRing] - val);

            case FingerController.FINGERS.RLITTLE:
                return Mathf.Abs(Fingers[RLittle] - val);
        }
        return -1f;
    }
}
