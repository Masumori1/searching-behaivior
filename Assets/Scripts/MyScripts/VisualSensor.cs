using System.Collections.Generic;
using UnityEngine;

using SprCs;
using VGent;

#if UNITY_EDITOR
using UnityEditor;


public class VisualSensor : MonoBehaviour
{
    private Character character;
    [SerializeField] private UseVRMLookAtForVGentLookController vrmLookController;
    [SerializeField] private float viewingAngle = 30;

    private Vector3 currentEyeDir;
    private Transform headTransform;
    private Vector3 currentHeadPos;

    public struct VisualStruct
    {
        public bool isVisual;   // 見えているか
        public float angle;     // 視線からの角度（これがviewingAngle以下なら見える）
    };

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
        foreach (Memory.MemoryStruct memory in character.Memory.Memories)
        {
            VisualStruct temp = new VisualStruct();
            Vector3 targetPos = memory.transform.position;
            Vector3 headToTarget = targetPos - currentHeadPos;
            temp.angle = Vector3.Angle(currentEyeDir, headToTarget);
            if (temp.angle <= viewingAngle)
            {
                temp.isVisual = true;
            }
            else
            {
                temp.isVisual = false;
            }
            visuaList.Add(temp);
        }
        return visuaList;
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