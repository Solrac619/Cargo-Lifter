using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    [Header("Fuerzas")]
    public float thrustForce = 10f;
    public float lateralForce = 5f;

    [Header("Propulsor")]
    public Renderer thrusterRenderer;
    public Color activeColor = Color.yellow;

    [Header("Carga")]
    public CargoGravity cargo;

    private Color originalColor;
    private Rigidbody2D rb;

    private bool isThrusting = false;
    private float steerValue = 0f;
    public bool gameStarted = false;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalColor = thrusterRenderer.material.color;

        rb.gravityScale = 0;
    }


    public void OnThrust(InputAction.CallbackContext context)
    {
        if (context.started && !gameStarted)
        {
            rb.gravityScale = 1;
            gameStarted = true;

            if (cargo != null)
            {
                cargo.ActivateGravity();
            }
        }

        if (context.performed)
        {
            isThrusting = true;
            thrusterRenderer.material.color = activeColor;
        }
        else if (context.canceled)
        {
            isThrusting = false;
            thrusterRenderer.material.color = originalColor;
        }
    }


    public void OnSteer(InputAction.CallbackContext context)
    {
        steerValue = context.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        if (isThrusting)
        {
            rb.AddForce(Vector2.up * thrustForce, ForceMode2D.Force);
        }


        if (steerValue != 0)
        {
            rb.AddForce(Vector2.right * steerValue * lateralForce, ForceMode2D.Force);
        }
    }
}