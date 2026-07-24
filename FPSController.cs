using UnityEngine;

public class FPSController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public float jumpPower = 5f;
    public float gravity = -9.81f;

    CharacterController controller;
    Transform cam;

    float xRotation = 0f;
    float yVelocity = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // プレイヤーの子にあるカメラを取得
        cam = GetComponentInChildren<Camera>().transform;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 視点操作 ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 上下視点（カメラ）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 左右視点（プレイヤー）
        transform.Rotate(Vector3.up * mouseX);

        // --- 移動 ---
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;

        // --- ジャンプ ---
        if (controller.isGrounded)
        {
            yVelocity = -2f;

            if (Input.GetButtonDown("Jump"))
            {
                yVelocity = jumpPower;
            }
        }
        else
        {
            yVelocity += gravity * Time.deltaTime;
        }

        move.y = yVelocity;

        controller.Move(move * moveSpeed * Time.deltaTime);
    }
}
