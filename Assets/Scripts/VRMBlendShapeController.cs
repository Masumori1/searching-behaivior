using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using VRM;
using SprUnity;
using VGent;

#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[CustomEditor(typeof(VRMBlendShapeController))]
public class VRMBlendControllerEditor : Editor
{
    public override void OnInspectorGUI() {
        var bl = (VRMBlendShapeController)target;
        base.OnInspectorGUI();
        if (bl.vrmBlendShapeProxy != null) {
            //foreach (var clip in ai.blendS.BlendShapeAvatar.Clips) {
            for (int i = 0; i < bl.vrmBlendShapeProxy.BlendShapeAvatar.Clips.Count; i++) {
                var clip = bl.vrmBlendShapeProxy.BlendShapeAvatar.Clips[i];
                GUILayout.BeginHorizontal();
                //GUILayout.Label(clip.BlendShapeName,GUILayout.Width(100));
                if (!bl.conflicts.ContainsKey(clip.BlendShapeName.ToUpper())) {
                    bl.conflicts.Add(clip.BlendShapeName.ToUpper(), (FacePart)(-1));
                }

                bl.conflicts[clip.BlendShapeName.ToUpper()] =
                    (FacePart)EditorGUILayout.EnumFlagsField(
                        clip.BlendShapeName.ToUpper(), bl.conflicts[clip.BlendShapeName.ToUpper()]);
                GUILayout.EndHorizontal();
            }
            if (!bl.conflicts.ContainsKey("")) {
                bl.conflicts.Add("", 0);
            }
            bl.conflicts[""] = (FacePart)EditorGUILayout.EnumFlagsField("\"\"", bl.conflicts[""]);
        }

        if (GUILayout.Button("create blendS Conflict")) {
            bl.createConflict(bl.conflictName);
        }
        if (GUILayout.Button("save blendS Conflict")) {
            BlendShapeConflict bsc = BlendShapeConflict.GetBlendShapeConflict(bl.conflictName);
            if (bsc != null) {
                bsc.Save(bl.conflicts);
            }
        }
        if (GUILayout.Button("change upper")) {
            BlendShapeConflict bsc = BlendShapeConflict.GetBlendShapeConflict(bl.conflictName);
            for (int i = 0; i < bsc.blendShapeNames.Count(); i++) {
                bsc.blendShapeNames[i] = bsc.blendShapeNames[i].ToUpper();
            }
        }
        if (GUILayout.Button("Load blendS Conflict")) {
            BlendShapeConflict bsc = BlendShapeConflict.GetBlendShapeConflict(bl.conflictName);
            if (bsc != null) {
                bl.conflicts = bsc.GetDictionary();
            }
        }
        if (GUILayout.Button("Load default blendS")) {
            bl.conflicts["NEUTRAL"] = (FacePart)(-1);
            bl.conflicts["A"] = FacePart.Mouth;
            bl.conflicts["I"] = FacePart.Mouth;
            bl.conflicts["U"] = FacePart.Mouth;
            bl.conflicts["E"] = FacePart.Mouth;
            bl.conflicts["O"] = FacePart.Mouth;
            bl.conflicts["BLINK"] = FacePart.Eyes;
            bl.conflicts["BLINK_L"] = FacePart.Eyes;
            bl.conflicts["BLINK_R"] = FacePart.Eyes;
            bl.conflicts["ANGRY"] = (FacePart)(-1);
            bl.conflicts["FUN"] = (FacePart)(-1);
            bl.conflicts["JOY"] = (FacePart)(-1);
            bl.conflicts["SORROW"] = (FacePart)(-1);
            bl.conflicts["SURPRISED"] = (FacePart)(-1);
            bl.conflicts["EXTRA"] = (FacePart)(-1);
            bl.conflicts[""] = (FacePart)(-1);
        }

    }
    public void OnEnable() {
        var bl = (BlendShapeController)target;
        if (bl.conflicts == null) {
            BlendShapeConflict bsc = BlendShapeConflict.GetBlendShapeConflict(bl.conflictName);
            if (bsc != null) {
                bl.conflicts = bsc.GetDictionary();
            }
        }
    }
}
#endif

public class VRMBlendShapeController : BlendShapeController
{

    // VRMBlendShapeProxyがないとBlendShapeConflictの設定ができないBodyを経由できない
    public VRMBlendShapeProxy vrmBlendShapeProxy;
    // Use this for initialization
    void Start() {
        BlendShapeConflict bsc = BlendShapeConflict.GetBlendShapeConflict(conflictName);
        body = FindObjectOfType<Body>();
        if (bsc != null) {
            conflicts = bsc.GetDictionary();
        }
        exeList = new List<exeBlendShape>();
    }

    // Update is called once per frame
    void Update() {
        if (body.Initialized) {
            if (vrmBlendShapeProxy != null) {
                currTime += Time.deltaTime;
                // 時間が経ったBlendShapeMovementを削除
                List<BlendShapeMovement> deleteBSMs = new List<BlendShapeMovement>();
                foreach (var blend in blendTrajectory) {
                    if (blend.addedTime + blend.time < Time.time) {
                        deleteBSMs.Add(blend);
                    }
                }
                foreach (var delete in deleteBSMs) {
                    blendTrajectory.Remove(delete);
                }

                List<BlendShapeMovement> exeBlends = new List<BlendShapeMovement>();
                foreach (var blend in blendTrajectory) {
                    // 実行リストexeListに追加する際にコンフリクトがある物があれば待つ
                    bool isConflict = false;
                    foreach (var exe in exeList) {
                        if (!conflicts.ContainsKey(exe.blendShapeMovement.name.ToUpper()) ||
                            !conflicts.ContainsKey(blend.name.ToUpper()) ||
                            (conflicts[exe.blendShapeMovement.name.ToUpper()] &
                             conflicts[blend.name.ToUpper()]) != 0) {
                            isConflict = true;
                        }
                    }
                    // 追加するexeBlendsとのコンフリクトも見る,これをすると小刻みに呼ばれるActionがあるとそのActionのBlendShapeしか実行されない
                    foreach (var exe in exeBlends) {
                        if (!conflicts.ContainsKey(exe.name.ToUpper()) ||
                            !conflicts.ContainsKey(blend.name.ToUpper()) ||
                            (conflicts[exe.name.ToUpper()] &
                             conflicts[blend.name.ToUpper()]) != 0) {
                            isConflict = true;
                        }
                    }

                    /*
                    foreach (var exe in exeList) {
                        if (conflicts.ContainsKey(exe.blendShapeMovement.name.ToUpper()) && conflicts.ContainsKey(blendTrajectory.First().name.ToUpper()) &&
                            (conflicts[exe.blendShapeMovement.name.ToUpper()] & conflicts[blendTrajectory.First().name.ToUpper()]) != 0) {
                            deleteList.Add(exe);
                        }
                    }
                    foreach (var deleteObj in deleteList) {
                        exeList.Remove(deleteObj);
                    }
                    deleteList.Clear();
                    */
                    // コンフリクトしてない場合は
                    if (!isConflict) {
                        exeBlends.Add(blend);
                    }
                }
                /*
                foreach (var blend in exeBlends) {
                    blendTrajectory.Remove(blend);
                    var newexe = new exeBlendShape();
                    newexe.startTime = currTime;

                    newexe.blendShapeMovement = blend;
                    newexe.velocity =
                        (newexe.blendShapeMovement.value -
                         vrmBlendShapeProxy.GetValue(newexe.blendShapeMovement.name.ToUpper())) /
                        newexe.blendShapeMovement.time;
                    newexe.resetVelocity = 1 / newexe.blendShapeMovement.time;
                    newexe.interpolateRate.p0 = new Vector3(vrmBlendShapeProxy.GetValue(newexe.blendShapeMovement.name.ToUpper()), 0, 0);
                    newexe.interpolateRate.p1 = new Vector3(newexe.blendShapeMovement.value, 0, 0);
                    newexe.interpolateRate.t0 = currTime;
                    newexe.interpolateRate.t1 = currTime + blend.time;
                    exeList.Add(newexe);
                }

                foreach (var exe in exeList) {
                    float nowblend = vrmBlendShapeProxy.GetValue(exe.blendShapeMovement.name.ToUpper());
                    foreach (var oneb in vrmBlendShapeProxy.GetValues()) {
                        // ConflictしているBlendShapeを0にするための処理
                        if (oneb.Key.ToString().ToUpper() != exe.blendShapeMovement.name.ToUpper() &&
                            (!conflicts.ContainsKey(exe.blendShapeMovement.name.ToUpper()) ||
                            !conflicts.ContainsKey(oneb.Key.Name.ToUpper()) ||
                            ((conflicts[exe.blendShapeMovement.name.ToUpper()] & conflicts[oneb.Key.Name.ToUpper()]) != 0))) {
                            //Debug.Log("setvalue: " + oneb.Key.ToString().ToUpper() + " " + exe.bsm.blend.ToUpper() + " " +
                            //    conflicts[exe.bsm.blend.ToUpper()] + " " + conflicts[oneb.Key.Name.ToUpper()] + " " + (conflicts[exe.bsm.blend.ToUpper()] & conflicts[oneb.Key.Name.ToUpper()]));
                            vrmBlendShapeProxy.ImmediatelySetValue(oneb.Key, Mathf.Clamp01(oneb.Value - exe.resetVelocity * Time.deltaTime));
                        }
                    }
                    nowblend += exe.velocity * Time.deltaTime;
                    if (exe.blendShapeMovement.name.ToUpper() != "") {
                        vrmBlendShapeProxy.ImmediatelySetValue(exe.blendShapeMovement.name.ToUpper(), Mathf.Clamp01(nowblend));
                    }
                    if (currTime - exe.startTime > exe.blendShapeMovement.time) {
                        if (exe.blendShapeMovement.name.ToUpper() != "") {
                            vrmBlendShapeProxy.ImmediatelySetValue(exe.blendShapeMovement.name.ToUpper(), Mathf.Clamp01(exe.blendShapeMovement.value));
                        }
                        deleteList.Add(exe);
                    }
                }
                */
                foreach (var blend in exeBlends) {
                    blendTrajectory.Remove(blend);
                    var newexe = new exeBlendShape();
                    newexe.startTime = currTime;

                    newexe.blendShapeMovement = blend;
                    newexe.velocity =
                        (newexe.blendShapeMovement.value -
                         vrmBlendShapeProxy.GetValue(newexe.blendShapeMovement.name.ToUpper())) /
                        newexe.blendShapeMovement.time;
                    newexe.resetVelocity = 1 / newexe.blendShapeMovement.time;
                    newexe.interpolateRate.p0 = new Vector3(vrmBlendShapeProxy.GetValue(newexe.blendShapeMovement.name.ToUpper()), 0, 0);
                    newexe.interpolateRate.p1 = new Vector3(newexe.blendShapeMovement.value, 0, 0);
                    newexe.interpolateRate.t0 = currTime;
                    newexe.interpolateRate.t1 = currTime + blend.time;
                    exeList.Add(newexe);
                    foreach (var oneb in vrmBlendShapeProxy.GetValues()) {
                        // ConflictしているBlendShapeを0にするための処理
                        if (oneb.Key.ToString().ToUpper() != newexe.blendShapeMovement.name.ToUpper() &&
                            (!conflicts.ContainsKey(newexe.blendShapeMovement.name.ToUpper()) ||
                            !conflicts.ContainsKey(oneb.Key.Name.ToUpper()) ||
                            ((conflicts[newexe.blendShapeMovement.name.ToUpper()] & conflicts[oneb.Key.Name.ToUpper()]) != 0))) {
                            if (vrmBlendShapeProxy.GetValue(oneb.Key) > 0) {
                                var confexe = new exeBlendShape();
                                confexe.startTime = currTime;
                                confexe.blendShapeMovement = new BlendShapeMovement(oneb.Key.ToString(), 0f, blend.time);
                                confexe.interpolateRate.p0 = new Vector3(vrmBlendShapeProxy.GetValue(oneb.Key), 0, 0);
                                confexe.interpolateRate.p1 = Vector3.zero;
                                confexe.interpolateRate.t0 = currTime;
                                confexe.interpolateRate.t1 = currTime + blend.time;
                                exeList.Add(confexe);
                            }
                        }
                    }
                }

                foreach (var exe in exeList) {
                    float nowrate = exe.interpolateRate.GetCurrentCompletion(currTime);
                    float nowblend = exe.interpolateRate.p0.x * (1 - nowrate) + exe.interpolateRate.p1.x * nowrate;
                    if (exe.blendShapeMovement.name.ToUpper() != "") {
                        vrmBlendShapeProxy.ImmediatelySetValue(exe.blendShapeMovement.name.ToUpper(), Mathf.Clamp01(nowblend));
                    }
                    if (currTime - exe.startTime > exe.blendShapeMovement.time) {
                        if (exe.blendShapeMovement.name.ToUpper() != "") {
                            vrmBlendShapeProxy.ImmediatelySetValue(exe.blendShapeMovement.name.ToUpper(), Mathf.Clamp01(exe.blendShapeMovement.value));
                        }
                        deleteList.Add(exe);
                    }
                }
                foreach (var deleteObj in deleteList) {
                    exeList.Remove(deleteObj);
                }
                deleteList.Clear();
            } else {
                if (body.Initialized) {
                    vrmBlendShapeProxy = body.animator.GetComponent<VRMBlendShapeProxy>();
                }
            }
        }
    }

    public void createConflict(string name) {
        BlendShapeConflict.GetBlendShapeConflict(name);
    }
    public override void BlendSet(float interval, string blend, float blendv, float time) {
        StartCoroutine(coBlendSet(interval, blend.ToUpper(), blendv, time));
    }
    private IEnumerator coBlendSet(float interval, string blend, float blendv, float time) {
        yield return new WaitForSeconds(interval);
        BlendShapeMovement newbsm = new BlendShapeMovement(blend.ToUpper(), blendv, time);
        blendTrajectory.Add(newbsm);
    }
}
