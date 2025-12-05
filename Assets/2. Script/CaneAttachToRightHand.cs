using UnityEngine;

public class CaneAttachToRightHand : MonoBehaviour
{
    [Header("要跟隨的手（RightHandAnchor）")]
    public Transform rightHandAnchor;   // 在 Inspector 指定 RightHandAnchor

    [Header("在手座標系中的位置偏移")]
    public Vector3 localPositionOffset = new Vector3(0f, -0.1f, 0.5f);

    [Header("在手座標系中的旋轉偏移（歐拉角）")]
    public Vector3 localRotationOffsetEuler = Vector3.zero;

    void Start()
    {
        // 如果沒手動指定，就用名字自動找
        if (rightHandAnchor == null)
        {
            GameObject handObj = GameObject.Find("RightHandAnchor");
            if (handObj != null)
            {
                rightHandAnchor = handObj.transform;
            }
            else
            {
                Debug.LogWarning("找不到 RightHandAnchor，請在 Inspector 手動指定。");
            }
        }

        // 有找到的話，直接把導盲杖設為 hand 的子物件
        if (rightHandAnchor != null)
        {
            transform.SetParent(rightHandAnchor);
            transform.localPosition = localPositionOffset;
            transform.localRotation = Quaternion.Euler(localRotationOffsetEuler);
        }
    }

    void LateUpdate()
    {
        // 如果有特殊需求（例如之後想要做動態晃動），可以在這裡再調整
        if (rightHandAnchor == null) return;

        // 保證每一幀都維持你設定好的 localOffset
        transform.localPosition = localPositionOffset;
        transform.localRotation = Quaternion.Euler(localRotationOffsetEuler);
    }
}
