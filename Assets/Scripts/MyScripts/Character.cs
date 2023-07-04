using UnityEngine;

using SprCs;
using VGent;

namespace VGent
{
    public class Character : MonoBehaviour
    {
        [SerializeField] PHSceneIf phScene;
        public PHSceneIf PHScene
        {
            get { return phScene; }
        }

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
    }
}