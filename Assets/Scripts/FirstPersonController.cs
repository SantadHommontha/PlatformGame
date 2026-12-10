using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
   [Header("Movement Settings")]
    [Tooltip("ความเร็วในการเดินปกติ")]
    [SerializeField] private float walkSpeed = 6.0f;
    [Tooltip("ความเร็วในการวิ่ง (กด Shift ค้าง)")]
    [SerializeField] private float runSpeed = 10.0f;

    [Header("Jump Settings")]
    [Tooltip("ความสูงในการกระโดด")]
    [SerializeField] private float jumpHeight = 3.0f;
    [Tooltip("จำนวนครั้งที่กระโดดได้สูงสุด (2 = ดับเบิลจัม)")]
    [SerializeField] private int maxJumps = 2;
    [Tooltip("แรงโน้มถ่วง")]
    [SerializeField] private float gravity = -22.0f;

    [Header("Coyote Time (ช่วงผ่อนผันเมื่อตกขอบ)")]
    [Tooltip("เวลาผ่อนผันให้ยังกดกระโดดได้แม้เดินตกขอบไปแล้ว (หน่วย: วินาที แนะนำ: 0.15 - 0.2f)")]
    [SerializeField] private float coyoteTime = 0.2f;

    [Header("Mouse Look Settings")]
    [Tooltip("ความไวของเมาส์")]
    [SerializeField] private float mouseSensitivity = 120.0f;
    [Tooltip("มุมก้มสูงสุด")]
    [SerializeField] private float minPitch = -85.0f;
    [Tooltip("มุมเงยสูงสุด")]
    [SerializeField] private float maxPitch = 85.0f;
    [Tooltip("กล้อง Main Camera ของตัวละคร")]
    [SerializeField] private Transform playerCamera;

    [Header("Ground Check")]
    [Tooltip("วัตถุเปล่าที่วางไว้ตรงเท้าตัวละครเพื่อเช็คพื้น")]
    [SerializeField] private Transform groundCheck;
    [Tooltip("รัศมีตรวจสอบพื้น")]
    [SerializeField] private float groundDistance = 0.3f;
    [Tooltip("Layer ของพื้น (เช่น Ground)")]
    [SerializeField] private LayerMask groundMask;

    // ตัวแปรภายใน
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private int jumpCount;
    private float xRotation = 0f;

    // ตัวจับเวลา Coyote Time
    private float coyoteTimeCounter;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // ล็อกเมาส์
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>()?.transform;
        }
    }

    void Update()
    {
        // 1. ตรวจสอบสถานะพื้น และคำนวณ Coyote Time
        CheckGroundAndCoyoteTime();

        // 2. หันเมาส์ (First-Person Look)
        HandleMouseLook();

        // 3. เคลื่อนที่ (เดิน/วิ่ง)
        HandleMovement();

        // 4. กระโดด + ดับเบิลจัม + Coyote Time
        HandleJump();

        // 5. คำนวณแรงโน้มถ่วง
        ApplyGravity();

        // กด Esc เพื่อปลดล็อกเมาส์ใน Unity Editor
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

    private void CheckGroundAndCoyoteTime()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            isGrounded = controller.isGrounded;
        }

        if (isGrounded)
        {
            // ถ้าอยู่บนพื้น: รีเซ็ตเวลา Coyote Time ให้เต็ม และรีเซ็ตจำนวนครั้งกระโดด
            coyoteTimeCounter = coyoteTime;
            jumpCount = 0;

            if (velocity.y < 0)
            {
                velocity.y = -2f; // ยึดตัวละครติดพื้น
            }
        }
        else
        {
            // ถ้าเดินออกจากพื้น: เวลาผ่อนผันจะเริ่มลดลงเรื่อยๆ
            coyoteTimeCounter -= Time.deltaTime;
        }
    }

    private void HandleMouseLook()
    {
        if (playerCamera == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * x + transform.forward * z).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            // กรณีที่ 1: เดินหลุดออกจากขอบพื้น แต่เวลายังไม่หมด (Coyote Time > 0)
            // ให้ถือว่าเป็นการกระโดด "ครั้งแรก" เสมือนกระโดดจากพื้นปกติ
            if (coyoteTimeCounter > 0f)
            {
                ExecuteJump();
                coyoteTimeCounter = 0f; // ใช้สิทธิ์ Coyote Time ไปแล้ว รีเซ็ตเป็น 0 ทันที
            }
            // กรณีที่ 2: ตกขอบพ้นเวลา Coyote Time ไปแล้ว หรือกระโดดไปแล้ว 1 ครั้ง
            // ตรวจสอบว่ายังมีโควต้า Double Jump เหลืออยู่หรือไม่
            else if (jumpCount < maxJumps)
            {
                // ถ้าตกขอบจนหมด Coyote Time แล้วกดกระโดดครั้งแรก จะนับเป็น Jump ที่ 2 (Double Jump) ทันที
                if (jumpCount == 0 && !isGrounded)
                {
                    jumpCount = 1; // ข้ามการกระโดดครั้งแรกไป
                }
                ExecuteJump();
            }
        }
    }


    private void ExecuteJump()
    {
        // คำนวณแรงกระโดด
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        jumpCount++;
    }

    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}
