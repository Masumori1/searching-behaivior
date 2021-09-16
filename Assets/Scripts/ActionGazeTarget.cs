using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VGent;

public class ActionGazeTarget : MonoBehaviour
{
    Bone gazeTargetBone = null;
    Body body;

    //private GameObject eyeTarget;
    public VRM.VRMLookAtHead vrmLookAt;

    // Start is called before the first frame update
    void Start()
    {
        if (gazeTargetBone == null) {
            gazeTargetBone = gameObject.GetComponent<Bone>();
            body = gazeTargetBone.body;
        }

        //eyeTarget = new GameObject("VRMEyeTarget");
        //eyeTarget.transform.parent = this.transform;

        vrmLookAt.Target = gazeTargetBone.transform;
        vrmLookAt.Head = body["Head"].transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!body.Initialized) { return; }
    }

    private void Initialize() {
        
    }
}
