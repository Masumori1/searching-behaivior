
using UnityEngine;
using SprUnity;
using SprCs;

public class TargetObject : MonoBehaviour
{
    private Transform handleTransform;
    private Transform rightHandTransform;

    private PHSpringBehavior phSpringBehaviour;
    private bool jointed;
    [SerializeField] private float grabSuccessRate;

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
        if (Vector3.Distance(handleTransform.position, rightHandTransform.position) > 0.1f)
        {
            Debug.Log(Vector3.Distance(handleTransform.position, rightHandTransform.position));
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
