
using UnityEngine;
using SprUnity;
using SprCs;

// 掴む対象に付けるクラス、掴まれた場合、手とバネで結ぶ
// バネのsocketとかを渡すのが面倒なので、複数キャラの場合はバネを増やしたい
// 他の方法も考えられるけど、とりあえずは簡単のため一人用、右手のみで作る
public class GrabbedObject : MonoBehaviour
{
    private Transform handleTransform;
    private Transform rightHandTransform;

    private PHSpringBehavior phSpringBehaviour;
    private bool jointed;
    [SerializeField] private float grabSuccessRate;

    public float grabbableDistance = 0.03f;

    private void Start()
    {
        handleTransform = transform.Find("Handle").transform;
        rightHandTransform = GameObject.Find("RightHandCollider").transform.parent.transform;

        phSpringBehaviour = GetComponent<PHSpringBehavior>();
        phSpringBehaviour.phSpring.Enable(false);
        jointed = false;
    }

    public bool Grabed()
    {
        if (Vector3.Distance(handleTransform.position, rightHandTransform.position) > grabbableDistance)
        {
            // Debug.Log(Vector3.Distance(handleTransform.position, rightHandTransform.position));
            return false;
        }

        if (Random.Range(0f,1.0f) <= grabSuccessRate)
        {
            // 右手とjointできる
            if (!jointed)
            {
                var springIf = phSpringBehaviour.phSpring;
                Posed posed = new Posed();
                springIf.GetSocketPose(posed);
                springIf.Enable(true);
                ResetPlugSocketPose();
                jointed = true;
            }
            return true;
        }

        return false;
    }

    public void Released()
    {
        if (jointed)
        {
            phSpringBehaviour.phSpring.Enable(false);
            jointed = false;
        }
    }

    void ResetPlugSocketPose()
    {
        var springIf = phSpringBehaviour.phSpring;
        var socket = springIf.GetSocketSolid();
        var plug = springIf.GetPlugSolid();
        // plugがJointの位置になるように調整
        springIf.SetPlugPose(new Posed());
        springIf.SetSocketPose(socket.GetPose().Inv() * plug.GetPose());
    }
}
