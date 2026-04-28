using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]

public class PlayerController : MonoBehaviour
{

    public float moveSpeed = 5f;

    public float mouseSensitivity = 2f;

    public Transform cameraHolder;

    public float backDistance = 2f;

    public float sideDistance = 1f;

    public float backDashDuration = 0.25f;

    public float sideDashDuration = 0.2f;

    public float gravity = -20f;

    public float minPitch = -80f;

    public float maxPitch = 80f;

    private CharacterController controller;

    private float pitch;

    private float verticalVelocity;

    private bool isDashing;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = false;



    }


    void Update()
    {

        Look();

        if (!isDashing)
        {
            Move();

            HandleJumpBack();
        }

        ApplyGravity();


    }


    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;

        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f);

        pitch -= mouseY;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (cameraHolder != null)
        {

            cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        }    
            
    }

    void Move()
    {
        float horison = Input.GetAxisRaw("Horizontal");

        float vert = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * horison + transform.forward * vert;

        move = move.normalized;

        controller.Move(move * moveSpeed * Time.deltaTime);
    }


    void HandleJumpBack()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
        {
            return;
        }

        if (Input.GetKey(KeyCode.A))
        {
            StartCoroutine(DashRoutine(-transform.right, sideDistance, sideDashDuration));
        }
        else if (Input.GetKey(KeyCode.D))
        {
            StartCoroutine(DashRoutine(transform.right, sideDistance, sideDashDuration));
        }
        else
        {
            StartCoroutine(DashRoutine(-transform.forward, backDistance, backDashDuration));
        }
    }

    IEnumerator DashRoutine(Vector3 direction, float distance, float duration)
    {
        isDashing = true;

        float elapsed = 0f;

        float previousOffset = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float curvedT = Mathf.SmoothStep(0f, 1f, t);

            float currentOffset = curvedT * distance;

            float frameOffset = currentOffset - previousOffset;

            previousOffset = currentOffset;

            controller.Move(direction.normalized * frameOffset);

            yield return null;
        }

        isDashing = false;

    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {

            verticalVelocity = -2f;

        }
            

        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

    }






}
