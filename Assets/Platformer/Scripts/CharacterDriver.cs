using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class CharacterDriver : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float groundAcceleration = 15f;
    public float apexHeight = 4.5f;
    public float apexTime = 0.5f;

    [SerializeField] private GameManager manager;

    public Animator _animator;
    Vector2 _velocity;
    CharacterController _controller; //"_" convention

    Quaternion facingRight;
    Quaternion facingLeft;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        facingRight = Quaternion.Euler(0f,90f,0f);
        facingLeft = Quaternion.Euler(0f,270f,0f);
        _controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        //Get direction of keyboard pressed
        float direction = 0f;
        float gravityModifier = 1f;
//Keyboard Input
        if (Keyboard.current.dKey.isPressed)
        {
            direction += 1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            direction -= 1f;
        }

        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;

        if (_controller.isGrounded)
        {
            //update velocity.x if direction not 0
            if(direction != 0){
                if(Mathf.Sign(direction) != Mathf.Sign(_velocity.x))
                {
                     _velocity.x = 0f;
                }
                _velocity.x += direction * groundAcceleration * Time.deltaTime;
                _velocity.x = Mathf.Clamp(_velocity.x, -walkSpeed, walkSpeed);

                transform.rotation = (direction > 0f) ? facingRight : facingLeft;
            }
            else
            {
                //reduce velocity if no direction is pressed
                _velocity.x = Mathf.MoveTowards(_velocity.x, 0f, groundAcceleration * Time.deltaTime);
            }

            if (jumpPressedThisFrame)
            {
                _velocity.y = 2f * apexHeight / apexTime;
            }
        }
        else
        {
//even if not grounded, direction change in the air 
            if(direction != 0){
                if(Mathf.Sign(direction) != Mathf.Sign(_velocity.x))
                {
                     _velocity.x = 0f;
                }
                _velocity.x += direction * groundAcceleration * Time.deltaTime;
                _velocity.x = Mathf.Clamp(_velocity.x, -walkSpeed, walkSpeed);

                transform.rotation = (direction > 0f) ? facingRight : facingLeft;
            }
            if (!jumpHeld)
            {
                gravityModifier = 2f;
            }
        }

        //calc gravity and update y velocity
        float gravity = 2f * apexHeight / (apexTime * apexTime);
        _velocity.y -= gravity * gravityModifier * Time.deltaTime;
        

        //update position of character
        float deltaX = _velocity.x * Time.deltaTime;
        float deltaY = _velocity.y * Time.deltaTime;

        Vector3 deltaPosition = new(deltaX,deltaY,0f);
        CollisionFlags collisions = _controller.Move(deltaPosition);

        if((collisions & CollisionFlags.CollidedAbove) != 0)
        {
            _velocity.y = -1f;
        }

        if((collisions & CollisionFlags.CollidedSides) != 0)
        {
            _velocity.x = 0f;
        }

        //Debug.Log($"Grounded: {_controller.isGrounded}");
//Update animation parameters to transition between animations
        _animator.SetFloat("Speed", Mathf.Abs(_velocity.x));
        _animator.SetBool("Grounded", _controller.isGrounded);
    }

    //Since using Character Controller, this detects collision and gets reference to object collided with
    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if(!hit.gameObject.CompareTag("Rock"))
        manager.CharacterCollision(hit.gameObject);
    }
}
