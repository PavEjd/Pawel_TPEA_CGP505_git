using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;

    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMult;
    bool readyToJump;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public LayerMask MovingItems;

    bool grounded;
    bool grounded_item;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    private HoldingCheck holdingCheck;

    private void Start()
    {
        // Stops player from falling over
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        holdingCheck = GameObject.Find("Player").GetComponent<HoldingCheck>();
    }
    private void Update()
    {
        //floor check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);
        grounded_item = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, MovingItems);

        MyInput();
        SpeedControl();
        // drag if floor
        if (grounded || grounded_item)
            rb.drag = groundDrag;
            
        else
            rb.drag = 0;
        //rest jump
        if ((grounded || grounded_item) && !readyToJump)
            ResetJump();
  
    }
    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        //Jump check
        if (Input.GetKeyDown(jumpKey) && readyToJump && (grounded || grounded_item) && (holdingCheck.Holding_Check == false))
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);

        }
    }

    private void MovePlayer()
    {
        // movement direction calculations
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        //Ground check
        if((grounded || grounded_item))
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        // in air
        else if (!(grounded && grounded_item))
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMult, ForceMode.Force);

    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if(flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }
    private void Jump()
    {
        //rest y vel
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    private void ResetJump()
    {
        readyToJump = true;
    }
}

