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
        private Character character;
        public const string characterName = "Character";


        private PHSolidBehaviour rightHandSolid;
        [SerializeField] private GameObject table;
        [SerializeField] private float tableHight = 0.1f;
        [SerializeField] private GrabbedObj[] grabbedObjs;

        public struct GrabbedObj
        {
            public GameObject gameObject;
            public Transform handle;
            public SharedBool close;
            [HideInInspector] public Vector3 handleOffset;
            public float grabbableDistance;
        }

        public override void OnAwake()
        {
            base.OnAwake();
            ifAbove = (bool) this.Owner.GetVariable(ifAboveName).GetValue();
            character = (Character)this.Owner.GetVariable(characterName).GetValue();

            for (int i = 0; i < grabbedObjs.Length; i++)
            {
                if (grabbedObjs[i].grabbableDistance <= 0)
                {
                    grabbedObjs[i].grabbableDistance = 0.03f;
                }
                grabbedObjs[i].handleOffset = grabbedObjs[i].handle.position - grabbedObjs[i].gameObject.transform.position;
                grabbedObjs[i].gameObject.GetComponent<GrabbedObject>().grabbableDistance = grabbedObjs[i].grabbableDistance;
            }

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

            for (int i = 0; i < grabbedObjs.Length; i++)
            {
                bool isCloseTemp = (Vector3.Distance(handPos, character.Memory.GetPos(grabbedObjs[i].gameObject) + grabbedObjs[i].handleOffset) < grabbedObjs[i].grabbableDistance);
                if (isCloseTemp != grabbedObjs[i].close.Value)
                {
                    grabbedObjs[i].close.Value = isCloseTemp;
                }

            }

            return TaskStatus.Running;
        }

    }
}