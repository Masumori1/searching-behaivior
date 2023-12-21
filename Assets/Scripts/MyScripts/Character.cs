using UnityEngine;

using SprCs;

namespace VGent
{
    [DefaultExecutionOrder(-1)]
    public class Character : MonoBehaviour
    {
        [SerializeField] PHSceneBehaviour phSceneBehaviour;
        public PHSceneIf PHScene
        {
            get { return phSceneBehaviour.phScene; }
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

        KalmanFilter filter;
        public KalmanFilter Filter
        {
            get
            {
                if (filter == null)
                {
                    filter = GetComponent<KalmanFilter>();
                }
                return filter;
            }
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

        AttentionController attentionController;
        public AttentionController AttentionController
        {
            get
            {
                if (attentionController == null)
                {
                    attentionController = GetComponent<AttentionController>();
                }
                return attentionController;
            }
        }


        GrabController grabController;
        public GrabController GrabController
        {
            get
            {
                if (grabController == null)
                {
                    grabController = GetComponent<GrabController>();
                }
                return grabController;
            }
        }

        FingerController fingerController;
        public FingerController FingerController
        {
            get
            {
                if (fingerController == null)
                {
                    fingerController = GetComponent<FingerController>();
                }
                return fingerController;
            }
        }

        // 与える誤差の大きさとそれに関するフィルターの値のスケール、1がちょうど良いようにする
        // 感覚情報に与える誤差の割合（フィルターのRの大きさにも使う）
        [SerializeField] private float sensorErrorRate = 1f;
        public float SensorErrorRate
        {
            get
            {
                return sensorErrorRate;
            }
        }

        // 運動の目標位置に与える誤差の割合
        [SerializeField] private float actionErrorRate = 1f;
        public float ActionErrorRate
        {
            get
            {
                return actionErrorRate;
            }
        }
    }
}