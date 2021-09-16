using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VGent;

public class VisualSensorCol : MonoBehaviour
{
    //private VisualSensor visualSensor;

    private Transform axisTransform;
    private Transform tempTransform;
    private Vector3 tempRotation;
    private LookController lookController;

    // Start is called before the first frame update
    void Start()
    {

        //visualSensor = this.transform.parent.gameObject.GetComponent<VisualSensor>();


        axisTransform = this.transform.parent.gameObject.transform.parent.gameObject.transform;
        lookController = GameObject.Find("BodyPhysicsModel").GetComponent<LookController>();
    }

    // Update is called once per frame
    void Update()
    {
        // x, yの回転角が40度以下（0～40, 320～360）になるよう調整する
        tempTransform = axisTransform;
        if (lookController.target == null)
        {
            return;
        }

        tempTransform.LookAt(lookController.target.GetComponent<Transform>());
        
        tempRotation = tempTransform.rotation.eulerAngles;
        if (tempRotation.x < 180)
        {
            tempRotation.x = Mathf.Clamp(tempRotation.x, 0f, 50f);
        }
        else
        {
            tempRotation.x = Mathf.Clamp(tempRotation.x, 310f, 360f);
        }
        if (tempRotation.y < 180)
        {
            tempRotation.y = Mathf.Clamp(tempRotation.y, 0f, 50f);
        }
        else
        {
            tempRotation.y = Mathf.Clamp(tempRotation.y, 310f, 360f);
        }
        axisTransform.rotation = tempTransform.rotation;
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.GetComponent<Memory>() != null)
        {
            other.gameObject.GetComponent<Memory>().AddConfidence();
        }
    }
}