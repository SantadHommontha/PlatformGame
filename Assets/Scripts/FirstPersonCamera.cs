using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
  [Header("Camera Sensitivity")]
    [Tooltip("ความไวในการหันเมาส์")]
    [SerializeField] private float mouseSensitivity = 150f;

    [Header("References")]
    [Tooltip("ลากตัวละคร (Player) มาใส่ตรงนี้ เพื่อให้กล้องหมุนตัวละครในแนวนอน")]
    [SerializeField] private Transform playerBody;

    [Header("Constraints")]
    [Tooltip("มุมก้มสูงสุด (องศา)")]
    [SerializeField] private float minPitch = -85f;
    [Tooltip("มุมเงยสูงสุด (องศา)")]
    [SerializeField] private float maxPitch = 85f;

    private float xRotation = 0f;

    void Start()
    {
        // ล็อกเมาส์ไว้ตรงกลางหน้าจอและซ่อนเคอร์เซอร์ขณะเล่น
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerBody == null)
        {
            // ถ้าลืมลาก Player มาใส่ ให้พยายามหาจาก parent
            playerBody = transform.parent;
        }
    }

    void Update()
    {
        // รับค่า input เมาส์ X (แนวนอน) และ Y (แนวตั้ง)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // คำนวณมุมก้ม-เงย (แนวตั้ง) พร้อมจำกัดมุมไม่ให้เงยหรือก้มเกินไป (Clamp)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        // หมุนเฉพาะตัวกล้องในแนวตั้ง (ก้ม-เงย)
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // หมุนตัวละครทั้งตัวในแนวนอน (หันซ้าย-ขวา)
        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }

        // ปลดล็อกเมาส์ชั่วคราวเมื่อกดปุ่ม Escape (สำหรับทดสอบใน Editor)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
