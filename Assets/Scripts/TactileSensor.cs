using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprCs;
using SprUnity;

public class TactileSensor : MonoBehaviour
{
    public PHSolidBehaviour body;   // ボディこれじゃダメらしい
    public PHSolidBehaviour rightHand;
    Vec3d totalForceR = new Vec3d();
    List<GameObject> rightHandCollideWith = new List<GameObject>();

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

            // 体以外で右手とぶつかっている物があるか調べる
            if ((contactPoint.GetSocketSolid() == rightHand.phSolid && contactPoint.GetPlugSolid() != body.phSolid)
                || (contactPoint.GetPlugSolid() == rightHand.phSolid && contactPoint.GetSocketSolid() != body.phSolid))
            {
                PHSolidIf other = default;
                if (contactPoint.GetSocketSolid() == rightHand.phSolid)
                {
                    other = contactPoint.GetPlugSolid();
                }
                else if (contactPoint.GetPlugSolid() == rightHand.phSolid)
                {
                    other = contactPoint.GetSocketSolid();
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