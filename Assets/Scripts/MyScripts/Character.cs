using UnityEngine;

using SprCs;
using VGent;

namespace VGent
{
    public class Character : MonoBehaviour
    {
        [SerializeField] Body body;
        public Body Body
        {
            get { return body; }
        }

        [SerializeField] Memory memory;
        public Memory Memory
        {
            get { return memory; }
        }

        VisualSensor visualSensor;
        public VisualSensor VisualSensor
        {
            get
            {
                if (visualSensor == null)
                {
                    visualSensor = GetComponent<VisualSensor>();
                }
                return visualSensor;
            }
        }


        TactileSensor tactileSensor;
        public TactileSensor TactileSensor
        {
            get
            {
                if (tactileSensor == null)
                {
                    tactileSensor = GetComponent<TactileSensor>();
                }
                return tactileSensor;
            }
        }

        public bool IfIncludeBody(PHSolidIf other)
        {
            // bodyの持つ全てのboneについてのforループ
            foreach (var bone in body.bones)
            {
                // boneから取り出したPHSolidがnullでなく、otherと合えばotherは体の一部
                if (bone.solid != null && bone.solid.phSolid == other)
                {
                    return true;
                }
            }
            return false;
        }
    }
}