using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using SprCs;
using SprUnity;
using VGent;

#if UNITY_EDITOR
using UnityEditor;


public class VisualSensor : MonoBehaviour
{
    private Character character;
    [SerializeField] private UseVRMLookAtForVGentLookController vrmLookController;

    private Vector3 currentEyeDir;
    private Transform headTransform;
    private Vector3 currentHeadPos;

    public struct VisualStruct
    {
        public GameObject target;
        public float angle;
    };

    private Vec3d zeros;

    // Start is called before the first frame update
    void Start()
    {
        character = GetComponent<Character>();
        headTransform = character.Body["Head"].transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // 視界の向き調整
        if (character == null)
        {
            Debug.Log("VisualSensorがCharacterを見つけてない");
            return;
        }
        if (vrmLookController == null)
        {
            Debug.Log("VisualSensorがUseVRMLookAtForVGentLookControllerを見つけてない");
            return;
        }
    }

    // 頭から記憶対象までと目の角度を視覚情報としてまとめて返す
    public List<VisualStruct> FindVisualInfo ()
    {
        List<VisualStruct> visuaList = new List<VisualStruct>();
        currentEyeDir = vrmLookController.FindEyeDir();
        currentHeadPos = headTransform.position;

        // 記憶対象に対して視覚情報を取る
        /*foreach (GameObject target in character.Memory.MemoryTargets)
        {
            VisualStruct temp = new VisualStruct();
            Vector3 targetPos = target.transform.position;
            Vector3 headToTarget = targetPos - currentHeadPos;
            temp.target = target;
            temp.angle = Vector3.Angle(currentEyeDir, headToTarget);
            visuaList.Add(temp);
        }*/
        return visuaList;
    }

    float FindAngle (Vector3 otherPos)
    {
        // 視界の方向と、目に対するオブジェクトの位置から角度を求める
        Vector3 eyeToOther = otherPos - currentHeadPos;
        float angle = Vector3.Angle(currentEyeDir, eyeToOther);
        return angle;
    }


    // 視線のギズモ表示
    void OnDrawGizmosSelected()
    {
        if (EditorApplication.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(character.Body["Head"].transform.position, vrmLookController.FindEyeDir() * 0.3f);
        }
    }
}
# endif