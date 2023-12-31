using UnityEngine;
using System.Collections.Generic;

using SprCs;
using VGent;
using BehaviorDesigner.Runtime.Tasks;

public class TactileSensor : MonoBehaviour
{
    private Character character;
    private Vec3d zeros;
    private PHSceneIf phScene;
    private PHSolidIf rightHand;
    private PHSolidIf leftHand;

    private List<Reflex> reflex;
    [SerializeField] private float recognizableMin = 5f;
    [SerializeField] private float allowableDiff = 10f;

    private List<(PHSolidIf, PHSolidIf, Vector3)> expectedCols; // １フレーム後の予測される手との衝突物

    // 記憶上の物それぞれに対する触覚情報
    // 今は要素が1つしかないけど、今後増えるかもしれないので構造体にしておく
    public struct TactileStruct
    {
        public bool isTactile;  // 右手に触れているか
    };

    void Start ()
    {
        character = GetComponent<Character>();
        phScene = character.PHScene;
        rightHand = character.Body[HumanBodyBones.RightHand].solid.phSolid;
        leftHand = character.Body[HumanBodyBones.LeftHand].solid.phSolid;
        expectedCols = new List<(PHSolidIf, PHSolidIf, Vector3)>();
    }

    private void FixedUpdate()
    {
        // 予測される衝突力との差が大きい場合、反射ノードに伝える
        List<(PHSolidIf, PHSolidIf, Vector3)> forces = FindHandsUnexpectedCollision();
        if (reflex != null)
        {
            foreach (Reflex node in reflex)
            {
                node.IfUnexpectedCollideWithHands(forces);
            }
        }

        FindHandsExpectedCollision();
    }

    // 右手か左手と予測と外れた接触をしている物があれば、接触している方の手と接触した物、衝突力のベクトルを返す
    public List<(PHSolidIf, PHSolidIf, Vector3)> FindHandsUnexpectedCollision ()
    {
        List<(PHSolidIf, PHSolidIf, Vector3)> realCols = FindHandsCollision();
        if (expectedCols == null)
        {
            return realCols;
        }

        List<(PHSolidIf, PHSolidIf, Vector3)> result = new List<(PHSolidIf, PHSolidIf, Vector3)>();

        // 予測の中に同じ衝突物がある場合、衝突力の差が大きければresultに加える
        // 予測の中に同じ衝突物がない場合、実際の衝突力が大きければresultに加える
        foreach ((PHSolidIf, PHSolidIf, Vector3) real in realCols)
        {
            if (Mathf.Abs(real.Item3.magnitude - FindForceInExpectedList(real.Item1, real.Item2).magnitude) > allowableDiff)
            {
                result.Add(real);
            }
        }
        return result;
    }

    // 予測される次ステップの手との衝突物のリストを作る
    private void FindHandsExpectedCollision ()
    {
        // 今の状態を保存する
        ObjectStatesIf state = ObjectStatesIf.Create();
        state.SaveState(character.PHScene);

        // 記憶位置にオブジェクトを置きなおす
        foreach (Memory.MemoryStruct component in character.Memory.Memories)
        {
            Vec3d memoryPos = new Vec3d(component.memoryPos.x, component.memoryPos.y, component.memoryPos.z);
            if (component.phSolidBehaviour == null)
            {
                Debug.Log(component.gameObject.name + " : PHSolidBehavior");
            }
            else if (component.phSolidBehaviour.phSolid == null)
            {
                Debug.Log("PHSolid");
            }
        }

        // １ステップ進めて次の予測感覚情報を受け取る
        character.PHScene.Step();
        expectedCols = FindHandsCollision();

        // 元の状態に戻す
        state.LoadState(character.PHScene);
    }

    public List<(PHSolidIf, PHSolidIf, Vector3)> FindHandsCollision ()
    {
        List<(PHSolidIf, PHSolidIf, Vector3)> result = new List<(PHSolidIf, PHSolidIf, Vector3)>();
        for (int i = 0; i < phScene.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene.GetContact(i);

            // ぶつかっている力を求める
            Vec3d force = new Vec3d();
            contactPoint.GetConstraintForce(force, new Vec3d());
            Vector3 forceVector3 = new Vector3((float)force.x, (float)force.y, (float)force.z);

            // 力の大きさが小さければリストに追加しないので飛ばす
            if (force.norm() <= recognizableMin)
            {
                continue;
            }

            // 体以外で手とぶつかっている物があればリストに追加
            if ((contactPoint.GetSocketSolid() == rightHand) && !IfIncludeBody(contactPoint.GetPlugSolid()))
            {
                result.Add((rightHand, contactPoint.GetPlugSolid(), forceVector3));
            }
            else if ((contactPoint.GetPlugSolid() == rightHand) && !IfIncludeBody(contactPoint.GetSocketSolid()))
            {
                result.Add((rightHand, contactPoint.GetSocketSolid(), -forceVector3));
            }
            else if ((contactPoint.GetSocketSolid() == leftHand) && !IfIncludeBody(contactPoint.GetPlugSolid()))
            {
                result.Add((leftHand, contactPoint.GetPlugSolid(), forceVector3));
            }
            else if ((contactPoint.GetPlugSolid() == leftHand) && !IfIncludeBody(contactPoint.GetSocketSolid()))
            {
                result.Add((leftHand, contactPoint.GetSocketSolid(), -forceVector3));
            }
        }

        return result;
    }

    // 右手とぶつかっている体以外の物をまとめる
    public TactileStruct[] FindTactileInfo ()
    {
        TactileStruct[] result = new TactileStruct[character.Memory.Memories.Count];

        // 衝突している内、手に当たっている体以外の物をリストに入れる
        for (int i = 0; i < phScene.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene.GetContact(i);
            GameObject other;

            // 右手以外で体とぶつかっている物があるか調べる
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
                    result[ind].isTactile = true;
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

    // handとotherの衝突が予測された手との衝突の中にあればその衝突力を、無ければ(0, 0, 0)を返す
    private Vector3 FindForceInExpectedList (PHSolidIf hand, PHSolidIf other)
    {
        foreach ((PHSolidIf, PHSolidIf, Vector3) temp in expectedCols)
        {
            if ((temp.Item1 == hand) && (temp.Item2 == other))
            {
                return temp.Item3;
            }
        }
        return default;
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

    public void AddToReflex (Reflex node)
    {
        if (reflex == null)
        {
            reflex = new List<Reflex>();
        }
        reflex.Add(node);
    }
}