using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprUnity;

public class SpringTest : MonoBehaviour
{
    PHSpringBehavior phspringBehaviour;

    // Start is called before the first frame update
    void Start()
    {
        phspringBehaviour = GetComponent<PHSpringBehavior>();
    }

    // Update is called once per frame
    void Update()
    {
        phspringBehaviour.phSpring.Enable(false);
    }
}
