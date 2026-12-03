using UnityEngine;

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
    private float verticalRotation = 0f;
}
