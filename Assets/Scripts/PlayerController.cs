using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //ความเร็วการเดิน
    public float moveSpeed = 6f;
    //แรงโน้มถ่วง
    public float gravity = -20f;

    public float jumpHeight = 2f;
    //CharacterController
    private CharacterController controller;
    //
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // รับค่าปุ่ม WASD หรือลูกศรซ้าย-ขวา / หน้า-หลัง
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

       // Vector3 move = new Vector3(x, 0f, z);
        
       Vector3 move = (transform.right * x) + (transform.forward * z);
move.Normalize();
        // ถ้ายืนอยู่บนพื้นให้กดตัวละครให้ติดพื้น
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight *-2f * gravity);
        }


        verticalVelocity += gravity * Time.deltaTime;

        // สั่งเคลื่อนที่
        Vector3 finalMove =  (move * moveSpeed) + (Vector3.up * verticalVelocity);
        controller.Move(finalMove * Time.deltaTime);
    }
}
