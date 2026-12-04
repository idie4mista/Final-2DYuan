using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer

    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float attackcooldown;

    [SerializeField] private bool falling;

    private bool _facingLeft;
    [SerializeField] private bool _isGrounded = true;
    private Collider collider;
    private float rotationX;
    private float rotationY;
    private float attacktime;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 
    private void Update()
    {
            if (rigidbody.linearVelocity.y < 0.0f)
            {
                falling = true;
            }
            else
            {
                falling = false;
            }
            //Detect A & D input for left and right movement
        rigidbody.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * _speed, rigidbody.linearVelocity.y);
       
        if (Input.GetKey(KeyCode.W) && _isGrounded && falling == false)
        {
            _isGrounded = false;
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, _jump);
            
        }
        attacktime -= Time.deltaTime; 
        if (Input.GetKey(KeyCode.Space) && attacktime <= 0.0f)
        {
            Kick();
        }
        if (Input.GetAxis("Horizontal") < 0.0f && !_facingLeft)
        {
            spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0.0f && _facingLeft)
        {
            spriteRenderer.flipX = false;
            _facingLeft = false;
        }
        

      
        animator.SetBool("Walk", rigidbody.linearVelocity.x != 0.0f);
        animator.SetBool("Jump", rigidbody.linearVelocity.y >= 0.15f);


    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        attacktime = attackcooldown;
        animator.SetTrigger("Attack");
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }

        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;
        if (tag.Equals("Ground") || tag.Equals("Platform") || tag.Equals("Lobster") || tag.Equals("Chicken") || tag.Equals("Kickable"))
        {
            _isGrounded = true;
        }
        
    }
}
