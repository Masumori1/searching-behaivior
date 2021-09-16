using UnityEngine;

public class TargetObject : MonoBehaviour
{
    private Transform handleTransform;
    private Transform rightHandTransform;

    private FixedJoint joint;
    private bool jointr;
    [SerializeField] private float grabSuccessRate;

    private void Start()
    {
        handleTransform = transform.Find("Handle").GetComponent<Transform>();
        rightHandTransform = GameObject.Find("RightHandCollider").GetComponent<Transform>();
        jointr = false;
    }

    public bool Grabed()
    {
        if (Vector3.Distance(handleTransform.position, rightHandTransform.position) > 0.1f)
        {
            return false;
        }


        if (Random.Range(0f,1.0f) < grabSuccessRate)
        {
            // 右手とjointできる
            if (!jointr)
            {
                joint = gameObject.AddComponent<FixedJoint>();
                joint.connectedBody = rightHandTransform.gameObject.GetComponent<Rigidbody>();
                jointr = true;
            }
            return true;
        }

        return false;
    }

    public void Released()
    {
        if (jointr)
        {
            Destroy(joint);
            jointr = false;
        }
    }
}
