using System.Collections.Generic;
using UnityEngine;
using VGent;

public class CharacterAI : MonoBehaviour {

    // Action Manager
    public ActionManager actionManager;

    // Look Controller
    public LookController lookController;

    // 触れようとするターゲット物体候補の一覧
    public List<MentalObject> targets = new List<MentalObject>();

    public MentalObject userHead, background;

    // ----- ----- ----- ----- -----

    private bool didWaveHand = false;

    // ----- ----- ----- ----- -----

    void Start() {
    }

    bool first = true;
    void Update() {
        if (first) {
            actionManager.Action("Rest_Side");
            first = false;
        }

        // ----- ----- ----- ----- -----

        bool didAction = false;

        // ----- ----- ----- ----- -----

        float nearestTargetDistance = 999; MentalObject nearestTarget = null;
        foreach (var target in targets) {
            float distance = Vector3.ProjectOnPlane(target.transform.position, Vector3.up).magnitude;
            if (distance < nearestTargetDistance) {
                nearestTarget = target;
                nearestTargetDistance = distance;
            }
        }

        if (nearestTarget != null && nearestTargetDistance < 0.5f) {
            actionManager.GetTargetGraph("LeftHandTouch").SetInput<GameObject>("Input Perception Object", nearestTarget.gameObject);
            actionManager.Action("LeftHandTouch");
            lookController.target = nearestTarget;
            didAction = true;
        } else {
            actionManager.QuitAction("LeftHandTouch");
        }

        // ----- ----- ----- ----- -----

        if (!didAction) {

            var userPos = userHead.transform.position; userPos.y = 0;

            if (userPos.magnitude < 2.0f) {
                if (!didWaveHand) {
                    actionManager.GetTargetGraph("WaveHand").SetInput<GameObject>("Input Perception Object", userHead.gameObject);
                    actionManager.Action("WaveHand");
                    didWaveHand = true;
                    didAction = true;
                }

                lookController.target = userHead;
            } else {
                lookController.target = background;
                didWaveHand = false;
            }
        }

    }
}
