using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewPlayerMovement : MonoBehaviour
{
     [Header("เดิน / วิ่ง")]
    public float walkSpeed = 5f;      // ความเร็วเดิน
    public float runSpeed = 9f;       // ความเร็ววิ่ง (กด Shift ซ้าย)
 
    [Header("กระโดด")]
    public float jumpHeight = 1.5f;   // ความสูงการกระโดด
    public float gravity = -20f;      // แรงโน้มถ่วง (ต้องติดลบ)
    public int extraJumps = 1;        // กระโดดกลางอากาศได้กี่ครั้ง (1 = ดับเบิลจัมป์)
    public float coyoteTime = 0.15f;  // เดินตกขอบแล้ว ยังกระโดดได้อีกกี่วินาที
 
    [Header("กล้อง")]
    public Transform playerCamera;       // ลาก Main Camera มาใส่ช่องนี้
    public float mouseSensitivity = 2f;  // ความไวเมาส์
    public float maxLookAngle = 85f;     // ก้ม/เงยได้สูงสุดกี่องศา
 
    private CharacterController controller;
    private float verticalVelocity;  // ความเร็วแนวตั้ง (บวก = ขึ้น, ลบ = ตก)
    private float coyoteTimer;       // เวลา coyote ที่เหลือ
    private int extraJumpsLeft;      // จำนวนกระโดดกลางอากาศที่เหลือ
    private float cameraAngle;       // มุมก้ม/เงยของกล้อง
 
    void Start()
    {
        controller = GetComponent<CharacterController>();
 
        // ล็อกเมาส์ไว้กลางจอ และซ่อนเมาส์
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
 
    void Update()
    {
        Look();
        CheckGround();
        CheckJump();
        Move();
    }
 
    // หันกล้องด้วยเมาส์
    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
 
        // ซ้าย-ขวา: หมุนทั้งตัวผู้เล่น
        transform.Rotate(0f, mouseX, 0f);
 
        // ก้ม-เงย: หมุนเฉพาะกล้อง
        cameraAngle -= mouseY;
        cameraAngle = Mathf.Clamp(cameraAngle, -maxLookAngle, maxLookAngle);
        playerCamera.localRotation = Quaternion.Euler(cameraAngle, 0f, 0f);
    }
 
    // เช็กว่าอยู่บนพื้นไหม และนับเวลา coyote
    void CheckGround()
    {
        if (controller.isGrounded && verticalVelocity <= 0f)
        {
            coyoteTimer = coyoteTime;     // เติมเวลาให้เต็ม
            extraJumpsLeft = extraJumps;  // เติมจำนวนดับเบิลจัมป์
            verticalVelocity = -2f;       // กดตัวให้ติดพื้นเล็กน้อย
        }
        else
        {
            coyoteTimer -= Time.deltaTime;  // ลอยอยู่ เวลาค่อยๆ หมด
        }
    }
 
    // กดปุ่มกระโดด (Space)
    void CheckJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            if (coyoteTimer > 0f)
            {
                // อยู่บนพื้น หรือยังอยู่ในช่วง coyote
                Jump();
            }
            else if (extraJumpsLeft > 0)
            {
                // กระโดดกลางอากาศ
                extraJumpsLeft--;
                Jump();
            }
        }
    }
 
    void Jump()
    {
        // สูตรคำนวณแรงกระโดดจากความสูงที่ต้องการ
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        coyoteTimer = 0f;  // ใช้สิทธิ์กระโดดจากพื้นไปแล้ว
    }
 
    // เดิน วิ่ง และตกตามแรงโน้มถ่วง
    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");  // ปุ่ม A, D
        float z = Input.GetAxisRaw("Vertical");    // ปุ่ม W, S
 
        Vector3 direction = transform.right * x + transform.forward * z;
        direction = Vector3.ClampMagnitude(direction, 1f);  // กันเดินเฉียงแล้วเร็วเกิน
 
        float speed = walkSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = runSpeed;
        }
 
        verticalVelocity += gravity * Time.deltaTime;
 
        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;
 
        controller.Move(velocity * Time.deltaTime);
 
        // ถ้าหัวชนเพดาน ให้หยุดพุ่งขึ้น
        if ((controller.collisionFlags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }
}
