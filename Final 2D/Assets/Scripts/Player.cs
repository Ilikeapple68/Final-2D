using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickAttack;
    [SerializeField] private GameController _gameController;
    [SerializeField] private AudioSource _attackAudioSource;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.

    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private MeshRenderer _spriteRenderer;

    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private float horizontal;

    private bool _facingLeft = true;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.

    private void Update()
    {
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

        horizontal = Input.GetAxis("Horizontal");

        _rigidbody.linearVelocity = new Vector2(horizontal * _speed, _rigidbody.linearVelocity.y);

        if (!_facingLeft && horizontal > 0f || _facingLeft && horizontal < 0f)
        {
            _facingLeft = !_facingLeft;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;

        }

        if (Input.GetButtonDown("Jump") && _isGrounded)
        {
            _rigidbody.AddForce(Vector2.up * _jump, ForceMode2D.Impulse);
            _isGrounded = false;
        }

        if(!_isGrounded)
        {
            _animator.SetBool("Inair", true);
        } else
        {
            _animator.SetBool("Inair", false);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        if(_rigidbody.linearVelocity.x > 0.1f || _rigidbody.linearVelocity.x < -0.1f)
        {
            _animator.SetBool("Walking", true);
        }
        else
        {
            _animator.SetBool("Walking", false);
        }

    }

    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.

        // Either activate left or right kick based on character facing
        _kickAttack.SetActive(true);

        _animator.SetTrigger("Attack");

        // Play attack sound
        if (_attackAudioSource != null)
        {
            _attackAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }

    public bool IsFacingLeft()
    {
        return _facingLeft;
    }
}
