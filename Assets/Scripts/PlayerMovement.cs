using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   [Header("Movement Settings")]
    [Tooltip("ความเร็วในการเดินปกติ")]
    [SerializeField] private float walkSpeed = 6.0f;
    [Tooltip("ความเร็วในการวิ่ง")]
    [SerializeField] private float runSpeed = 10.0f;
    [Tooltip("ความเร็วในการหมุนตัวละคร")]
    [SerializeField] private float rotationSpeed = 10.0f;

    [Header("Jump Settings")]
    [Tooltip("ความสูงในการกระโดด")]
    [SerializeField] private float jumpHeight = 3.0f;
    [Tooltip("จำนวนครั้งที่กระโดดได้ (2 = ดับเบิลจัม)")]
    [SerializeField] private int maxJumps = 2;
    [Tooltip("แรงโน้มถ่วงที่ใช้กับตัวละคร")]
    [SerializeField] private float gravity = -20.0f;

    [Header("Ground Check")]
    [Tooltip("Transform ที่ใช้วัดระยะถึงพื้น (อยู่บริเวณเท้าตัวละคร)")]
    [SerializeField] private Transform groundCheck;
    [Tooltip("รัศมีตรวจสอบพื้น")]
    [SerializeField] private float groundDistance = 0.3f;
    [Tooltip("Layer ของพื้น (เช่น Ground, Obstacle)")]
    [SerializeField] private LayerMask groundMask;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private int jumpCount;

    // เก็บค่าทิศทางกล้องเพื่อให้เคลื่อนที่ตามมุมกล้อง
    private Transform cameraTransform;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        // 1. ตรวจสอบว่าอยู่บนพื้นหรือไม่
        CheckGround();

        // 2. ประมวลผลการเคลื่อนที่ (เดิน / วิ่ง)
        HandleMovement();

        // 3. ประมวลผลการกระโดด & ดับเบิลจัม
        HandleJump();

        // 4. คำนวณและใช้แรงโน้มถ่วง
        ApplyGravity();
    }

    private void CheckGround()
    {
        if (groundCheck != null)
        {
            // ตรวจสอบพื้นด้วย Sphere
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            // ถ้าไม่ได้ตั้งค่า groundCheck ให้ใช้ของ CharacterController เป็นตัวสำรอง
            isGrounded = controller.isGrounded;
        }

        // ถ้าอยู่บนพื้นและกำลังตกลงมา ให้รีเซ็ตความเร็วแนวตั้งเป็นค่าลบเล็กน้อยเพื่อยึดเกาะพื้น
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            jumpCount = 0; // รีเซ็ตจำนวนครั้งที่กระโดด
        }
    }

    private void HandleMovement()
    {
        // รับ Input แกน X (A/D) และ Z (W/S)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            // ตรวจสอบว่ากดปุ่มวิ่ง (Left Shift) หรือไม่
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // คำนวณทิศทางตามมุมมองของกล้อง (สำคัญมากสำหรับเกม Obby)
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = camForward * direction.z + camRight * direction.x;

            // หมุนตัวละครไปยังทิศทางที่เคลื่อนที่
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // เคลื่อนที่ตัวละคร
            controller.Move(moveDirection * currentSpeed * Time.deltaTime);
        }
    }

    private void HandleJump()
    {
        // เมื่อกดปุ่ม Jump (Spacebar)
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded || jumpCount < maxJumps)
            {
                // สูตรฟิสิกส์คำนวณความเร็วแนวตั้งจากความสูง: v = sqrt(h * -2 * g)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpCount++;
            }
        }
    }

    private void ApplyGravity()
    {
        // คำนวณแรงโน้มถ่วงสะสม
        velocity.y += gravity * Time.deltaTime;

        // เคลื่อนที่ในแนวตั้ง (กระโดด & ตก)
        controller.Move(velocity * Time.deltaTime);
    }

    // วาดวงกลม Ground Check ใน Scene View เพื่อความสะดวกในการปรับแต่ง
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
    
}
