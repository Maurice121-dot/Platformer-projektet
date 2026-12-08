using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
  [SerializeField]
  float jumpForce = 1000;

  [SerializeField]
  float walkSpeed = 50;

  [SerializeField]
  Transform groundChecker;

  [SerializeField]
  LayerMask groundLayer;

  float movementX = 0;

  Rigidbody2D rb;

  void Start()
  {
    rb = GetComponent<Rigidbody2D>();
  }

  void Update()
  {
    rb.linearVelocityX = movementX * walkSpeed;
      if (transform.position.y < -15)
  {
    transform.position = Vector2.zero;
  }
  }

  void OnJump(InputValue value)
  {
    if (Physics2D.OverlapPoint(groundChecker.position, groundLayer))
    {
      rb.AddForce(Vector2.up * jumpForce);
    }
  }

  void OnMove(InputValue value)
  {
    SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();

    movementX = value.Get<Vector2>().x;

    sr.flipX = movementX < 0;

  }
  void OnTriggerEnter2D(Collider2D other)
  {
    if (other.CompareTag("Coin"))
    {
      Destroy(other.gameObject);
    }
    if (other.CompareTag("Hazard")) transform.position = Vector2.zero;
  }
}
