using System.Collections.Generic;
using UnityEngine;

using SprCs;
using VGent;

public class TactileSensor : MonoBehaviour
{
    private Character character;
    private Vec3d zeros;
    [SerializeField] PHSolidBehaviour anyPHSolidBehaviour;

    public struct TactileStruct
    {
        public GameObject target;
        public float collisionForce;
    };

    void Start ()
    {
        character = GetComponent<Character>();
    }

    // 体とぶつかっている体以外の物をまとめる
    public List<TactileStruct> FindTactileInfo()
    {
        List<TactileStruct> tactileList = new List<TactileStruct>();
        PHSceneIf phScene = anyPHSolidBehaviour.phScene;


        // 衝突している内、体に当たっている体以外の物を、その力も含めてリストに入れる
        // 2重ループなので衝突点が多いと計算量が大きくなりすぎるかも
        for (int i = 0; i < phScene.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene.GetContact(i);
            GameObject other;

            // 体以外で体とぶつかっている物があるか調べる
            if (character.IfIncludeBody(contactPoint.GetSocketSolid()))
            {
                if (character.IfIncludeBody(contactPoint.GetPlugSolid()))
                {
                    continue;
                }
                else
                {
                    other = SprBehaviour.GetBehaviour<PHSolidBehaviour>(contactPoint.GetPlugSolid()).transform.gameObject;
                }
            }
            else
            {
                if (character.IfIncludeBody(contactPoint.GetPlugSolid()))
                {
                    other = SprBehaviour.GetBehaviour<PHSolidBehaviour>(contactPoint.GetSocketSolid()).transform.gameObject;
                }
                else
                {
                    continue;
                }
            }

            // ぶつかっている力を求める
            Vec3d force = new Vec3d();
            contactPoint.GetConstraintForce(force, new Vec3d());

            // 力が加わっていればリストに追加する
            if (force != zeros)
            {
                TactileStruct tactileComponent = new TactileStruct();
                tactileComponent.target = other;
                tactileComponent.collisionForce = (float) force.norm();
                tactileList.Add(tactileComponent);
            }
        }
        return tactileList;
    }
}