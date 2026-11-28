using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class FPSController : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    [SerializeField] Transform cam;
    [SerializeField] float speed = 5f, look = 2f, gravity = -9.81f;

    float pitch, vY;

    void Start()

    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }


    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Debug.Log(string.Format("Horizontal: {0:F2} | Vertical: {1:F2}", horizontalInput, verticalInput));

        float mouseX = Input.GetAxis("Mouse X") * look;
        float mouseY = Input.GetAxis("Mouse Y") * look;

        transform.Rotate(Vector3.up * mouseX);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -89f, 89f);
        cam.localEulerAngles = new Vector3(pitch, 0f, 0f);

        Vector3 movement = transform.right * horizontalInput + transform.forward * verticalInput;

        if (movement.sqrMagnitude > 1f) 
            {
                movement.Normalize();
            }

        if (controller.isGrounded && vY < 0f)
        {
            vY = -2f;
        }
        
        vY += gravity * Time.deltaTime;
        movement.y = vY;
        
        controller.Move(movement * speed * Time.deltaTime);
    }
}
