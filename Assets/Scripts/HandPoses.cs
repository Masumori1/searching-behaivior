using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif
public class HandPoses : ScriptableObject {
    // Dictionaryは保存されないため内部的にはListとして持っておく
    public HumanBodyBones[] localLeftPaKey;
    public Quaternion[] localLeftPaVal;
    public HumanBodyBones[] localLeftGuKey;
    public Quaternion[] localLeftGuVal;
    public HumanBodyBones[] localRightPaKey;
    public Quaternion[] localRightPaVal;
    public HumanBodyBones[] localRightGuKey;
    public Quaternion[] localRightGuVal;
    public static HandPoses GetHandPosesAsset(string name) {
        HandPoses handPoses = null;
#if UNITY_EDITOR
        var handPath = "Assets/Scripts/HandPoses/";
        handPoses = AssetDatabase.LoadAssetAtPath<Object>(handPath + name + ".asset") as HandPoses;

        if (handPoses == null) {
            handPoses = CreateInstance<HandPoses>();
            AssetDatabase.CreateAsset(handPoses, handPath + name + ".asset");
            AssetDatabase.Refresh();
        }
#endif
        return handPoses;
    }
    public Dictionary<HumanBodyBones, Quaternion> GetLocalLeftPa() {
        Dictionary<HumanBodyBones, Quaternion> localPa = new Dictionary<HumanBodyBones, Quaternion>();
        if (localLeftPaKey != null && localLeftPaVal != null) {
            localPa = localLeftPaKey.Zip(localLeftPaVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }
        return localPa;
    }
    public Dictionary<HumanBodyBones, Quaternion> GetLocalLeftGu() {
        Dictionary<HumanBodyBones, Quaternion> localGu= new Dictionary<HumanBodyBones, Quaternion>();
        if (localLeftGuKey != null && localLeftGuVal != null) {
            localGu = localLeftGuKey.Zip(localLeftGuVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }
        return localGu;
    }
    public Dictionary<HumanBodyBones, Quaternion> GetLocalRightPa() {
        Dictionary<HumanBodyBones, Quaternion> localPa = new Dictionary<HumanBodyBones, Quaternion>();
        if (localRightPaKey != null && localRightPaVal != null) {
            localPa = localRightPaKey.Zip(localRightPaVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }
        return localPa;
    }
    public Dictionary<HumanBodyBones, Quaternion> GetLocalRightGu() {
        Dictionary<HumanBodyBones, Quaternion> localGu= new Dictionary<HumanBodyBones, Quaternion>();
        if (localRightGuKey != null && localRightGuVal != null) {
            localGu = localRightGuKey.Zip(localRightGuVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }
        return localGu;
    }
    public Dictionary<HumanBodyBones, Quaternion> GetLocalLeftRightGu() {
        Dictionary<HumanBodyBones, Quaternion> localRightGu= new Dictionary<HumanBodyBones, Quaternion>();
        if (localRightGuKey != null && localRightGuVal != null) {
            localRightGu = localRightGuKey.Zip(localRightGuVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }

        Dictionary<HumanBodyBones, Quaternion> localLeftGu= new Dictionary<HumanBodyBones, Quaternion>();
        if (localLeftPaKey != null && localLeftPaVal != null) {
            localLeftGu = localLeftGuKey.Zip(localLeftGuVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }
        
        return localLeftGu.Concat(localRightGu).ToDictionary(i => i.Key, i => i.Value);;
    }
    public Dictionary<HumanBodyBones, Quaternion> GetLocalLeftRightPa() {
        Dictionary<HumanBodyBones, Quaternion> localRightPa= new Dictionary<HumanBodyBones, Quaternion>();
        if (localRightPaKey != null && localRightPaVal != null) {
            localRightPa = localRightPaKey.Zip(localRightPaVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }

        Dictionary<HumanBodyBones, Quaternion> localLeftPa= new Dictionary<HumanBodyBones, Quaternion>();
        if (localLeftPaKey != null && localLeftPaVal != null) {
            localLeftPa = localLeftPaKey.Zip(localLeftPaVal, (k, v) => new { k, v }).ToDictionary(a => a.k, a => a.v);
        }
        
        return localLeftPa.Concat(localRightPa).ToDictionary(i => i.Key, i => i.Value);;
    }

    public void SaveLeftPa(Dictionary<HumanBodyBones, Quaternion> lpa) {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Change handPoses");
#endif
        localLeftPaKey = new HumanBodyBones[lpa.Keys.Count];
        lpa.Keys.CopyTo(localLeftPaKey, 0);
        localLeftPaVal = new Quaternion[lpa.Values.Count];
        lpa.Values.CopyTo(localLeftPaVal, 0);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
    public void SaveLeftGu(Dictionary<HumanBodyBones, Quaternion> lgu) {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Change handPoses");
#endif
        localLeftGuKey = new HumanBodyBones[lgu.Keys.Count];
        lgu.Keys.CopyTo(localLeftGuKey, 0);
        localLeftGuVal = new Quaternion[lgu.Values.Count];
        lgu.Values.CopyTo(localLeftGuVal, 0);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
    public void SaveRightPa(Dictionary<HumanBodyBones, Quaternion> lpa) {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Change handPoses");
#endif
        localRightPaKey = new HumanBodyBones[lpa.Keys.Count];
        lpa.Keys.CopyTo(localRightPaKey, 0);
        localRightPaVal = new Quaternion[lpa.Values.Count];
        lpa.Values.CopyTo(localRightPaVal, 0);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
    public void SaveRightGu(Dictionary<HumanBodyBones, Quaternion> lgu) {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Change handPoses");
#endif
        localRightGuKey = new HumanBodyBones[lgu.Keys.Count];
        lgu.Keys.CopyTo(localRightGuKey, 0);
        localRightGuVal = new Quaternion[lgu.Values.Count];
        lgu.Values.CopyTo(localRightGuVal, 0);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }
}
