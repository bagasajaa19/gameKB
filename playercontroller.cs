using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 200f;

    void Update()
    {
        float move = Input.GetAxis("Vertical");
        float rotate = Input.GetAxis("Horizontal");

        // Tambahkan log untuk cek input
        Debug.Log("Vertical: " + move + " | Horizontal: " + rotate);

        transform.Translate(0, 0, move * moveSpeed * Time.deltaTime);
        transform.Rotate(0, rotate * rotateSpeed * Time.deltaTime, 0);
    }
}
