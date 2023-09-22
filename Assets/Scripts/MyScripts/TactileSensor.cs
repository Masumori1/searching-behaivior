using UnityEngine;
using System.Collections.Generic;

using SprCs;
using VGent;

public class TactileSensor : MonoBehaviour
{
    private Character character;
    private Vec3d zeros;
    private PHSceneIf phScene;
    private PHSolidIf rightHand;

    // 記憶上の物それぞれに対する触覚情報
    // 今は要素が1つしかないけど、今後増えるかもしれないので構造体にしておく
    public struct TactileStruct
    {
        public bool ifTactile;  // 右手に触れているか
    };

    void Start ()
    {
        character = GetComponent<Character>();
        phScene = character.PHScene;

    }

    // 体とぶつかっている体以外の物をまとめる
    public TactileStruct[] FindTactileInfo ()
    {
        TactileStruct[] result = new TactileStruct[character.Memory.Memories.Count];

        // 衝突している内、手に当たっている体以外の物をリストに入れる
        for (int i = 0; i < phScene.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene.GetContact(i);
            GameObject other;

            // 体以外で体とぶつかっている物があるか調べる
            if (contactPoint.GetSocketSolid() == rightHand)
            {
                if (IfIncludeBody(contactPoint.GetPlugSolid()))
                {
                    // 体同士の衝突なので無視
                    continue;
                }
                else
                {
                    other = SprBehaviour.GetBehaviour<PHSolidBehaviour>(contactPoint.GetPlugSolid()).transform.gameObject;
                }
            }
            else
            {
                if (contactPoint.GetPlugSolid() == rightHand)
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

            // 力が加わっていて、記憶の対象ならリストに追加する
            if (force != zeros)
            {
                int ind = FindIndexOfMemories(other);
                if (ind >= 0)
                {
                    result[ind].ifTactile = true;
                }
            }
        }
        return result;
    }

    // otherが体に含まれるか調べる
    private bool IfIncludeBody(PHSolidIf other)
    {
        // bodyの持つ全てのboneについてのforループ
        foreach (var bone in character.Body.bones)
        {
            // boneから取り出したPHSolidがnullでなく、otherと合えばotherは体の一部
            if (bone.solid != null && bone.solid.phSolid == other)
            {
                return true;
            }
        }
        return false;
    }

    // otherが記憶対象に含まれていればインデックスを、含まれていなければ-1を返す
    private int FindIndexOfMemories (GameObject other)
    {
        for (int i = 0; i < character.Memory.Memories.Count; i++)
        {
            if (character.Memory.Memories[i].gameObject == other)
            {
                return i;
            }
        }
        return -1;
    }
}