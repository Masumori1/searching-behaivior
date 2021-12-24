using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using SprCs;
using SprUnity;
using VGent;

public class TactileSensor : MonoBehaviour
{
    public Body body;
    public List<PHSolidIf> rightArm;
    private PHSolidBehaviour rightHand;
    Vec3d totalForceR = new Vec3d();
    List<GameObject> rightHandCollideWith = new List<GameObject>();

    void Start ()
    {
        rightArm = new List<PHSolidIf>();
        rightArm.Add(GameObject.Find("RightShoulder").GetComponent<PHSolidBehaviour>().phSolid);
        rightArm.Add(GameObject.Find("RightUpperArm").GetComponent<PHSolidBehaviour>().phSolid);
        rightArm.Add(GameObject.Find("RightLowerArm").GetComponent<PHSolidBehaviour>().phSolid);
        rightArm.Add(GameObject.Find("RightHandCollider").transform.parent.gameObject.GetComponent<PHSolidBehaviour>().phSolid);
        
        rightHand = GameObject.Find("RightHandCollider").transform.parent.gameObject.GetComponent<PHSolidBehaviour>();
    }

    void FixedUpdate()
    {
        MakeListForRightHand();
    }

    // 右手とぶつかっている物をリストにまとめる
    private void MakeListForRightHand()
    {
        PHSceneIf phScene = rightHand.phScene;
        List<GameObject> tempList = new List<GameObject>();

        int count = 0;
        for (int i = 0; i < phScene.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene.GetContact(i);
            
            // Debug.Log(SprBehaviour.GetBehaviour<PHSolidBehaviour>(contactPoint.GetSocketSolid()).transform.gameObject.name
            //    + ", " + SprBehaviour.GetBehaviour<PHSolidBehaviour>(contactPoint.GetPlugSolid()).transform.gameObject.name);
            // 体以外で右手とぶつかっている物があるか調べる
            if ((rightArm.IndexOf(contactPoint.GetSocketSolid()) >= 0)
                || (rightArm.IndexOf(contactPoint.GetPlugSolid()) >= 0))
            {
                PHSolidIf other = default;
                if (rightArm.IndexOf(contactPoint.GetSocketSolid()) >= 0)
                {
                    other = contactPoint.GetPlugSolid();
                }
                else if (rightArm.IndexOf(contactPoint.GetPlugSolid()) >= 0)
                {
                    other = contactPoint.GetSocketSolid();
                }

                if (IfIncludeBody(other))   // 当たっている物が体の一部なら何もしない
                {
                    return;
                }

                // ぶつかっている力を求める
                Vec3d force = new Vec3d();
                contactPoint.GetConstraintForce(force, new Vec3d());

                // 力が加わっていればリストに追加する
                if (force != new Vec3d(0, 0, 0))
                {
                    tempList.Add(SprBehaviour.GetBehaviour<PHSolidBehaviour>(other).transform.gameObject);
                }
            }
        }
        rightHandCollideWith = tempList;
    }

    private bool IfIncludeBody (PHSolidIf other)
    {
        // bodyの持つ全てのboneについてのforループ
        foreach (var bone in body.bones) {
            // boneから取り出したPHSolidがnullでなく、otherと合えばotherは体の一部
            if (bone.solid != null && bone.solid.phSolid == other)
            {
                return true;
            }
        }
        return false;
    }

    // 右手に触れている物があるか調べ、あればそれを返す
    public List<GameObject> CheckRightHandCollide()
    {
        return rightHandCollideWith;
    }

    // 右手にtargetが当たっているか調べる
    public bool CheckRightHandCollideWith(GameObject target)
    {
        if (rightHandCollideWith.IndexOf(target) != -1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
         