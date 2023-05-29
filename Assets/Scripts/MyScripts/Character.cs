using UnityEngine;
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
    }
}