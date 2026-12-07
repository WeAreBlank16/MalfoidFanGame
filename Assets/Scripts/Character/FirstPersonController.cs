using UnityEngine;
using UnityEngine.Rendering;


[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6.0f;
    public float jumpHeight = 1.2f;
    public float gravity = -19.62f;
    
    [Header("Camera Settings")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2.0f;
    public float maximumXRotation = 90F;
    
    private CharacterController characterController;
    private Animator animator;
    private Vector3 velocity;
    private float xRotation = 0f;
    
    
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
    }

    void Update()
    {
        HandleLookDirection();
    }
    
    private void HandleLookDirection()
    {
        
        float horizontal = Input.GetAxis("Mouse X") * mouseSensitivity;
        float vertical =   Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        xRotation -= vertical;
        xRotation = Mathf.Clamp(xRotation, -maximumXRotation, maximumXRotation);
        
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * horizontal);
    }
}

