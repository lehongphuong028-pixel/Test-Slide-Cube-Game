using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Khai báo chuyển động của camera di chuyển theo người chơi 
    public Transform player;
    // Khai báo vị trí của camera khi quan sát Player
    public Vector3 offset;

    void Update()
    {
        // Đặt vị trí của camera theo vị trí của Player
        transform.position = player.position + offset;
    }
}
