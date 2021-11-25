using UnityEngine;

public class Memory : MonoBehaviour
{
    public float confidence;
    public float falureReductionRate;
    private bool touched, looked;
    private GameObject dummyObject;
    private TactileSensor getContact;

    private void Start()
    {
        touched = false;
        looked = false;
        dummyObject = GameObject.Find(gameObject.name + "Dummy");
        getContact = GameObject.Find("GoalManager").GetComponent<TactileSensor>();
    }

    private void FixedUpdate()
    {
        touched = getContact.CheckRightHandCollideWith(this.gameObject);

        if (looked || touched)
        {
            AddConfidence();
            dummyObject.transform.position = this.transform.position;
        }
        else if (!touched && confidence > 0)
        {
            confidence -= Time.deltaTime * 0.1f;
        }
        SetError();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "VisualSensorCollider")
        {
            looked = true;
        }
    }

    private void SetError()
    {
        float randRate = (100 - confidence) / 10000f;
        Vector3 errorPosition = randRate * new Vector3(Random.Range(-2.0f, 2.0f), Random.Range(-1.0f, 1.0f), Random.Range(-2.0f, 2.0f));
        dummyObject.transform.position = dummyObject.transform.position + errorPosition;
    }

    public void AddConfidence()
    {
        confidence = Mathf.Clamp(confidence + 20 * Time.deltaTime, 0, 100f);
    }

    public void MinusConfidence()
    {
        confidence = Mathf.Clamp(confidence - falureReductionRate, 0f, 100f);
    }
}
