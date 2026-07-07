using UnityEngine;

public class MouseLook : MonoBehaviour
{
    //чувствительность мышки
    public float mouseSensitivity = 100f;
    [SerializeField] private Transform playerBody;
    private float xRotation = 0f;
    private float clampAngle = 90;

    [SerializeField] private GameInput gameInput;
    void Start()
    {
        //заблокировать курсор, чтобы его не было видно
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 inputVector = gameInput.GetPlayerMouseVector();
        float mouseX = inputVector.x * mouseSensitivity * Time.deltaTime;
        float mouseY = inputVector.y * mouseSensitivity * Time.deltaTime;

        playerBody.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -clampAngle, clampAngle);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}