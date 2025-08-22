using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpPower = 7.5f;
    [SerializeField] private Vector2 boxCastSizeGround = new Vector2(.95f, 0.1f);
    [SerializeField] private float boxCastDistanceGround = .46f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Vector2 boxCastSizeWall = new Vector2(0.1f, .95f);
    [SerializeField] private float boxCastDistanceWall = .46f;
    [SerializeField] private LayerMask wallMask;
    private int jumpAmmountMax = 2;
    private int jumpAmmount = 0;
    private int wallJumpAmmountMax = 3;
    private int wallJumpAmmount = 0;
    private bool isHanging = false;
    private Rigidbody2D body;
    private BoxCollider2D coll;
    // private bool isGrounded = false;

    void Start()
    {
        body = this.GetComponent<Rigidbody2D>();
        coll = this.GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        // if (!transform.GetComponent<PlayerSpawnPlatform>().isBuilding)
        // {
        // }
        HandleJumpAmmount();
        HandleMovementInput();
        HandleRespawn();
    }

    private void HandleMovementInput()
    {
        if (Input.GetKey("right"))
        {
            // transform.position += transform.right * speed * Time.deltaTime;
            // body.MovePosition(body.position + (Vector2.right * speed * Time.deltaTime));
            body.velocity = new Vector2(speed, body.velocity.y);
        }
        if (Input.GetKey("left"))
        {
            // transform.position -= transform.right * speed * Time.deltaTime;
            // body.MovePosition(body.position - (Vector2.right * speed * Time.deltaTime));
            body.velocity = new Vector2(-speed, body.velocity.y);
        }
        if (Input.GetKeyUp("right") || Input.GetKeyUp("left"))
        {
            // transform.position += transform.right * speed * Time.deltaTime;
            // body.MovePosition(body.position + (Vector2.right * speed * Time.deltaTime));
            body.velocity = new Vector2(0, body.velocity.y);
        }
        if (Input.GetKeyDown("up") && jumpAmmount > 0)
        {
            body.velocity = new Vector2(body.velocity.x, 0);
            body.AddForce(new Vector2(0, jumpPower), ForceMode2D.Impulse);
            jumpAmmount--;
        }
    }

    private void HandleJumpAmmount()
    {
        if (jumpAmmount>jumpAmmountMax) {
            jumpAmmount = jumpAmmountMax;
        }
        if (Physics2D.BoxCast(transform.position, boxCastSizeGround, 0, -transform.up, boxCastDistanceGround, groundMask))
        {
            jumpAmmount = jumpAmmountMax;
            wallJumpAmmount = wallJumpAmmountMax;
        }
        if (Physics2D.BoxCast(transform.position, boxCastSizeWall, 0, transform.right, boxCastDistanceWall, wallMask) && wallJumpAmmount > 0 && !isHanging)
        {
            // jumpAmmount += 1;
            jumpAmmount = jumpAmmountMax;
            wallJumpAmmount -= 1;
            isHanging = true;
        }
        else if (!Physics2D.BoxCast(transform.position, boxCastSizeWall, 0, transform.right, boxCastDistanceWall, wallMask) && wallJumpAmmount > 0 && isHanging)
        {
            isHanging = false;
        }
    }

    private void HandleRespawn()
    {
        if (transform.position.y <= -10)
        {
            transform.position = new Vector3(-7, -1, 0);
            body.velocity=Vector2.zero;
        }
    }

    // private void OnDrawGizmos() {
    //     Gizmos.DrawCube(transform.position+transform.right*boxCastDistanceWall, boxCastSizeWall);
    // }

    // private void OnCollisionEnter2D(Collision2D other)
    // {
    //     if(other.gameObject.CompareTag("Wall")) /*isGrounded = true;*/ jumpAmmount += 1;
    // }

    // private void OnCollisionExit2D(Collision2D other) {
    //     if(other.gameObject.CompareTag("Ground")) isGrounded = false;
    // }
}
