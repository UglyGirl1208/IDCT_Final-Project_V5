using UnityEngine;

public class SideCollider : MonoBehaviour
{
    public enum Direction { U, D, L, R }
    public Direction direction;

    private PlayerMove player;
    private Rigidbody rb;

    void Start()
    {
        // 找到父物件上的 PlayerMove 和 Rigidbody
        player = GetComponentInParent<PlayerMove>();
        rb = GetComponentInParent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // 牆本身不需要是 Trigger，只處理非 Trigger 的碰撞對象
        if (other.isTrigger) return;
        if (player == null) return;

        // 碰到後不能移動
        switch (direction)
        {
            case Direction.U:
                player.blockUp = true;
                break;
            case Direction.D:
                player.blockDown = true;
                break;
            case Direction.L:
                player.blockLeft = true;
                break;
            case Direction.R:
                player.blockRight = true;
                break;
        }

        // 估算碰撞力（F=ma）
        if (rb != null)
        {
            float mass = rb.mass;
            float speed = rb.velocity.magnitude;   // 當下移動速度（m/s）
            float force = 0f;

            // 避免除以 0
            if (Time.fixedDeltaTime > 0f)
            {
                force = mass * speed / Time.fixedDeltaTime;
            }

            Debug.Log(
                $"{direction} 面觸發碰撞 → 撞到 {other.gameObject.name}, " +
                $"F ≈ {force:F2} N (mass = {mass}, speed = {speed:F2} m/s)"
            );
        }
        else
        {
            Debug.Log($"{direction} 面觸發碰撞 → 撞到 {other.gameObject.name}（找不到 Rigidbody, 無法估算力) ");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.isTrigger) return;
        if (player == null) return;

        // 解除擋住不能動
        switch (direction)
        {
            case Direction.U:
                player.blockUp = false;
                break;
            case Direction.D:
                player.blockDown = false;
                break;
            case Direction.L:
                player.blockLeft = false;
                break;
            case Direction.R:
                player.blockRight = false;
                break;
        }

        Debug.Log($"{direction} 面離開 {other.gameObject.name}");
    }
}
