using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VGent;

public class eyeTarget : MonoBehaviour
{
    ActionManager actionManager = new ActionManager();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (actionManager.CurrentActions[0].Executer.currentState.name == "LookDummy")
        {
            gameObject.transform.position = new Vector3(0, 2, 0.5f);
        }
    }
}
