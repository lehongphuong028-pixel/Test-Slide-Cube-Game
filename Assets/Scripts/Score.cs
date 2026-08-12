using UnityEngine;
using UnityEngine.UI; // !Lưu ý: Text và TextMeshPro là 2 cái text khác biệt
using TMPro;
public class Score : MonoBehaviour
{
    public Transform player;
    // Khai báo điểm số khi người chơi dành dc
    // Nếu khai báo Text thì xài: using UnityEngine.UI;. còn xài TMP thì xài: using TMPro;
    public TextMeshProUGUI scoreText;
    void Update()
    {
        // Cho phép thay đổi size của font, màu của font, hay là các chữ hiển thị bằng lệnh: .Fontsize,.color, .text
        // Lệnh tính điểm dựa trên chuyển dộng của người chơi khi di chuyển 
        // Có thể túy chỉnh điểm số khi bắt dầu game tại ô ToString(" ");
        scoreText.text = player.position.z.ToString("0");
    }
}
