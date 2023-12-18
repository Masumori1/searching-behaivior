using UnityEditor;
using UnityEngine;
using VGent;
using System;
using System.Collections;

namespace BehaviorDesigner.Runtime.Tasks
{
    public class VariablesController : Action
    {
        private bool ifAbove;
        public const string ifAboveName = "aboveTable";
        private bool isClose;
        public const string isCloseName = "closeToGrab";
        private bool isGrabbing;
        public const string isGrabbingName = "grabbing";
        private Character character;
        public const string characterName = "Character";


        private PHSolidBehaviour rightHandSolid;
        [SerializeField] private GameObject table;
        [SerializeField] private GameObject grabTarget;
        [SerializeField] private Transform handleTransform;
        private Vector3 handleOffset;
        [SerializeField] private float tableHight = 0.1f;
        [SerializeField] private float grabbableDistance = 0.1f;

        public override void OnAwake()
        {
            base.OnAwake();
            ifAbove = (bool) this.Owner.GetVariable(ifAboveName).GetValue();
            isClose = (bool)this.Owner.GetVariable(isCloseName).GetValue();
            isGrabbing = (bool)this.Owner.GetVariable(isGrabbingName).GetValue();
            character = (Character)this.Owner.GetVariable(characterName).GetValue();

            rightHandSolid = character.Body[HumanBodyBones.RightHand].solid;
        }

        public override TaskStatus OnUpdate()
        {
            SprCs.Posed handPose = rightHandSolid.phSolid.GetPose();
            Vector3 handPos = new Vector3((float)handPose.px, (float)handPose.py, (float)handPose.pz);

            bool ifAboveTemp = handPos.y > (character.Memory.GetPos(table).y + tableHight);
            if (ifAbove != ifAboveTemp)
            {
                ifAbove = !ifAbove;
                this.Owner.GetVariable(ifAboveName).SetValue(ifAbove);
            }

            handleOffset = handleTransform.position - grabTarget.transform.position;
            bool isCloseTemp = grabbableDistance > Vector3.Distance(handPos, character.Memory.GetPos(grabTarget) + handleOffset);
            if (isClose != isCloseTemp)
            {
                isClose = !isClose;
                this.Owner.GetVariable(isCloseName).SetValue(isClose);
            }

            bool isGrabbingTemp = character.GrabController.IfGrab(grabTarget);
            if (isGrabbing != isGrabbingTemp)
            {
                isGrabbing = !isGrabbing;
                this.Owner.GetVariable(isGrabbingName).SetValue(isGrabbing);
            }
            return TaskStatus.Running;
        }

    }
}