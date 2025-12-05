using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    // 子物件 SideCollider 用來設定這四個狀態
    [HideInInspector] public bool blockUp = false;
    [HideInInspector] public bool blockDown = false;
    [HideInInspector] public bool blockLeft = false;
    [HideInInspector] public bool blockRight = false;

    // 記錄最後一次是哪一個方向接觸（如果要顯示在 Console）
    [HideInInspector] public SideCollider.Direction lastHitDirection;
}