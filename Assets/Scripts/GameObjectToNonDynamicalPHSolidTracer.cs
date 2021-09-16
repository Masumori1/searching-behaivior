using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprUnity;
using SprCs;

public class GameObjectToNonDynamicalPHSolidTracer : MonoBehaviour {

    public GameObject srcObject;

    public PHSolidBehaviour destSolid;

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    void Start() {
    }

    void FixedUpdate() {
        Posed pose = srcObject.transform.ToPosed();
        destSolid.phSolid.SetPose(pose);

        destSolid.transform.position = srcObject.transform.position;
        destSolid.transform.rotation = srcObject.transform.rotation;
    }

}
