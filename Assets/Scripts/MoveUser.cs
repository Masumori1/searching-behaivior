using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveUser : MonoBehaviour {
    public GameObject hand;

    // ----- ----- ----- ----- -----

    private float distance = 3;
    private float angle = 0;

    // ----- ----- ----- ----- -----

    void Start() {
    }

    void Update() {
        // ----- ----- ----- ----- -----
        // 歩き回る

        if (Input.GetKey(KeyCode.UpArrow)) { distance -= 1.0f * Time.deltaTime; }
        if (Input.GetKey(KeyCode.DownArrow)) { distance += 1.0f * Time.deltaTime; }

        if (Input.GetKey(KeyCode.LeftArrow)) { angle += 90 * Time.deltaTime; }
        if (Input.GetKey(KeyCode.RightArrow)) { angle -= 90 * Time.deltaTime; }

        gameObject.transform.position = Quaternion.Euler(0, angle, 0) * new Vector3(0, 0, distance);
        gameObject.transform.rotation = Quaternion.Euler(0, angle, 0);

        // ----- ----- ----- ----- -----
        // 手の追従

        var position = Input.mousePosition;
        position.z = 1.0f;
        var screenToWorldPointPosition = Camera.main.ScreenToWorldPoint(position);
        hand.transform.position = screenToWorldPointPosition;
    }
}
