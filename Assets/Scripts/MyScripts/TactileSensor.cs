using UnityEngine;
using System.Collections.Generic;

using SprCs;
using VGent;

public class TactileSensor : MonoBehaviour
{
    private Character character;
    private Vec3d zeros;
    private PHSceneIf phScene;

    public struct TactileStruct
    {
        public List<GameObject> other;
        public List<float> collisionForce;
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
        for (int i = 0; i < result.Length; i++)
        {
            result[i].other = new List<GameObject>();
            result[i].collisionForce = new List<float>();

        }

        // 衝突している内、体に当たっている体以外の物を、その力も含めてリストに入れる
        // 2重ループなので衝突点が多いと計算量が大きくなりすぎるかも
        for (int i = 0; i < phScene.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene.GetContact(i);
            GameObject other;

            // 体以外で体とぶつかっている物があるか調べる
            if (IfIncludeBody(contactPoint.GetSocketSolid()))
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
                if (IfIncludeBody(contactPoint.GetPlugSolid()))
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
                    result[ind].other.Add(other);
                    result[ind].collisionForce.Add((float)force.norm());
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