using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
public class Player_Movement : MonoBehaviour
{
    [SerializeField] private float speed;

    [SerializeField] private float screnBorder;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private Vector2 smoothedMovementInput;
    private Vector2 movementInputSmoothVelocity;
    private Camera _camera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _camera = Camera.main;
    }

    private void FixedUpdate()
    {
       smoothedMovementInput = Vector2.SmoothDamp(
                smoothedMovementInput,
                movementInput,
                ref movementInputSmoothVelocity,
                0.1f);

        rb.linearVelocity = smoothedMovementInput * speed;

        PreventPlayerGoingOffScreen();
    }

    private void PreventPlayerGoingOffScreen()
    {
        Vector2 screenPosition = _camera.WorldToScreenPoint(transform.position);

        if ((screenPosition.x < screnBorder && rb.linearVelocity.x < 0) ||
            (screenPosition.x > _camera.pixelWidth - screnBorder && rb.linearVelocity.x >0))
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if ((screenPosition.y < screnBorder && rb.linearVelocity.y < 0) ||
            (screenPosition.y > _camera.pixelHeight - screnBorder && rb.linearVelocity.y >0))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        }
    }

    private void OnMove(InputValue inputValue)
    {
        movementInput = inputValue.Get<Vector2>();
    }
}
