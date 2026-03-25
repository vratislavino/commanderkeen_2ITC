using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class Spieler : MonoBehaviour
{
    Animator playerAnimator;
    Rigidbody2D playerRigidbody;
    SpriteRenderer playerRenderer;

    InputAction moveInputAction;
    [SerializeField]
    private float speed = 10; 
    [SerializeField]
    private float jumpForce = 10; 
    [SerializeField]
    private Transform groundpoint; 
    [SerializeField]
    private LayerMask groundLayermask; 

    private bool isGrounded;


    void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        playerRenderer = GetComponent<SpriteRenderer>();
        moveInputAction = InputSystem.actions.FindAction("Move");
    }

    void Start()
    {
        
    }

    private bool IsGrounded()
    {
        var collider = Physics2D.OverlapCircle(groundpoint.position, 0.2f, groundLayermask); 
        if(collider)
            Debug.Log(collider.name);
        return collider;
    }

    void Update()
    {
        isGrounded = IsGrounded();

        var move = moveInputAction.ReadValue<Vector2>();
        playerRigidbody.linearVelocityX = move.x * speed;
        if(isGrounded)
        {
            if(move.y > 0) Jump();
        }
        playerRenderer.flipX = playerRigidbody.linearVelocityX < 0;
        playerAnimator.SetFloat("xspeed", Mathf.Abs(playerRigidbody.linearVelocityX));
        playerAnimator.SetFloat("yspeed", playerRigidbody.linearVelocityY);
    }

    private void Jump()
    {
        playerRigidbody.linearVelocityY = jumpForce;
    }
}
