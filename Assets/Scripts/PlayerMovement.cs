using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Thêm vật lý vô khối Player để di chuyển trên nền Ground
    public Rigidbody rb;
    // Khai báo tốc độ chạy theo đường thẳng của Player
    public float forwardForce = 2000f;
    // Khai báo tốc độ chạy ngang của Player
    public float sidewaysForce = 500f;
    void FixedUpdate()
    {
        // Điều chỉnh tốc độ của khối Player
        rb.AddForce(0, 0, forwardForce * Time.deltaTime);
        // Lệnh if là sẽ áp dụng cho mỗi trường hợp xảy ra thành 2 hay nhiều hướng khác nhau
        // Lệnh input.getkey áp dụng cho nút bấm trên bàn phím
        if (Input.GetKey("d"))
        { 
            // Sẽ chạy khi gặp đúng trường hợp 
            rb.AddForce(sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        // Để điều khiển Player thì cập nhật các nút hoạt động trong dấu " "
        if (Input.GetKey("a"))
        {
            rb.AddForce(-sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
    }
}
