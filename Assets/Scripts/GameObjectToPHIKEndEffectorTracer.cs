using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprUnity;
using SprCs;

public class GameObjectToPHIKEndEffectorTracer : MonoBehaviour {

    public GameObject srcObject;

    public PHIKEndEffectorBehaviour destIKEndEffector;

    // ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- ----- -----

    void Start() {
    }

    void FixedUpdate() {
        Posed pose = srcObject.transform.ToPosed();
        destIKEndEffector.phIKEndEffector.SetTargetPosition(pose.Pos());
        destIKEndEffector.phIKEndEffector.SetTargetOrientation(pose.Ori());
    }

}
