
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Tạo phím tắt cho cái script chuyển động PlayerMovement
    public PlayerMovement movement;
    
    // Tạo bảng thông báo lỗi khi Player chạm vào vật thể
    private void OnCollisionEnter(Collision collisionInfo)
    {
        // lệnh nằm trong if nghĩa là tên của vật thể khi ta chạm vào
        // Nếu thêm == "Tên của vật thể ta chọn" thì nó sẽ hiển thị thông báo
        // !Lưu ý: Nếu "tên vật thể mà ta chọn" không trùng khớp với tên vật thể ở trong Unity thì nó ko hiển thị thông báo!
        if (collisionInfo.collider.tag == "Obstacle")
        {
            // Ta có thể thay chữ name trong collider.name thành collider.tag nếu ta thêm tag cho vật thể Obstacle
            // Tạo bảng thông báo
            Debug.Log("We hit an obstacle!");
            // Tắt đi script PlayerMovement sau khi ta chạm vào vật thể Obstacle
            movement.enabled = false;
        }
        
    }
}
