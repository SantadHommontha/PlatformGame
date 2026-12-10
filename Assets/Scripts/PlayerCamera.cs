using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform playerBody;    
    public float mouseSensitivity = 150f;
    public float maxLookAngle = 80f;  // จำกัดมุมก้ม-เงยไม่ให้ตีลังกา

    private float xRotation = 0f;

    void Start()
    {
        // ซ่อนเคอร์เซอร์และล็อกไว้กลางจอขณะเล่น
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // ก้ม-เงย ต้องหมุนแกน X ที่กล้อง
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // หันซ้าย-ขวา หมุนแกน Y ที่ตัวละคร 
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
