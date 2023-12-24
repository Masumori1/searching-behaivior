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
        private bool isClosePot;
        public const string isClosePotName = "closeToGrabPot";
        private bool isGrabbingPot;
        public const string isGrabbingPotName = "grabbingPot";
        private Character character;
        public const string characterName = "Character";


        private PHSolidBehaviour rightHandSolid;
        [SerializeField] private GameObject table;
        [SerializeField] private GameObject teacup;
        [SerializeField] private Transform handleTransform;
        private Vector3 handleOffset;
        [SerializeField] private GameObject pot;
        [SerializeField] private Transform potHandleTransform;
        private Vector3 potHandleOffset;
        [SerializeField] private float tableHight = 0.1f;
        [SerializeField] private float grabbableDistance = 0.1f;

        public override void OnAwake()
        {
            base.OnAwake();
            ifAbove = (bool) this.Owner.GetVariable(ifAboveName).GetValue();
            isClose = (bool)this.Owner.GetVariable(isCloseName).GetValue();
            isGrabbing = (bool)this.Owner.GetVariable(isGrabbingName).GetValue();
            isGrabbingPot = (bool)this.Owner.GetVariable(isGrabbingPotName).GetValue();
            character = (Character)this.Owner.GetVariable(characterName).GetValue();

            handleOffset = handleTransform.position - teacup.transform.position;
            potHandleOffset = potHandleTransform.position - pot.transform.position;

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

            bool isCloseTemp = grabbableDistance > Vector3.Distance(handPos, character.Memory.GetPos(teacup) + handleOffset);
            if (isClose != isCloseTemp)
            {
                isClose = !isClose;
                this.Owner.GetVariable(isCloseName).SetValue(isClose);
            }

            if (pot != null)
            {
                bool isClosePotTemp = grabbableDistance > Vector3.Distance(handPos, character.Memory.GetPos(pot) + potHandleOffset);
                if (isClosePot != isClosePotTemp)
                {
                    isClosePot = !isClosePot;
                    this.Owner.GetVariable(isClosePotName).SetValue(isClosePot);
                }


                bool isGrabbingPotTemp = character.GrabController.IfGrab(pot);
                if (isGrabbingPot != isGrabbingPotTemp)
                {
                    isGrabbingPot = !isGrabbingPot;
                    this.Owner.GetVariable(isGrabbingPotName).SetValue(isGrabbingPot);
                }
            }

            bool isGrabbingTemp = character.GrabController.IfGrab(teacup);
            if (isGrabbing != isGrabbingTemp)
            {
                isGrabbing = !isGrabbing;
                this.Owner.GetVariable(isGrabbingName).SetValue(isGrabbing);
            }
            return TaskStatus.Running;
        }

    }
}