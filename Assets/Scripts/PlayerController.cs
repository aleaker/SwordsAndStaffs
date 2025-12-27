using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{

    public static PlayerController Instance { get; private set; }

    public event EventHandler<OnResourcePickUpArgs> OnResourcePickUp;
    public event EventHandler<bool> OnGrounded;
    public event EventHandler<bool> OnVerticalMovement;
    public event EventHandler<int> OnHorizontalMovement; 
    public event EventHandler<int> OnMousePoisitionChange;
    public class OnResourcePickUpArgs : EventArgs
    {
        public int resourceAmount;
    }

    private float flightForce = 6f;        
    private float moveForce = 60f;         
    private float maxHorizontalSpeed = 10f; 
    private float maxVerticalSpeed = 13f;   

    // Stats
    private float health = 100f;
    private float mana = 100f;
    private float maxMana = 100f;
    private float manaRegenRate = 5f;
    private float manaConsumptionOnFly = 2f;

    // Gravity Settings
    private float gravityScale = -60f;
    private float airResistance = 6f;

    // Rotation Settings
    private float rotationSpeed = 10f;

    // Internal state
    private Camera mainCamera;
    private Rigidbody rb;
    private int mouseDirection = 0;


    private float groundCheckDistance = 1.2f;
    private LayerMask groundLayerMask;


    private void Awake()
    {
        Instance = this;
        // Define ground layer mask, needed for ground check
        groundLayerMask = LayerMask.GetMask("Ground");
    }

    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                        RigidbodyConstraints.FreezeRotationZ |
                        RigidbodyConstraints.FreezePositionZ;
    }

    void Update()
    {
        HandleRotation();
    }

    private void FixedUpdate()
    {
        HandleMovement();
        ApplyGravity();
        ClampVelocity();
        ApplyAirFriction();


        if (IsGrounded())
        {
            OnGrounded?.Invoke(this, true);
            if (mana < maxMana)
            {
                mana = Mathf.Min(maxMana, mana + manaRegenRate);
            }
        }
        else
        {
            OnGrounded?.Invoke(this, false);
        }
        }

    private void HandleMovement()
    {
        // --- Gather input ---
        Vector3 input = Vector3.zero;

        // Horizontal
        if (Keyboard.current.aKey.isPressed) input.x = -1f;
        else if (Keyboard.current.dKey.isPressed) input.x = 1f;

        // Vertical (flight)
        if (Keyboard.current.wKey.isPressed) input.y = 1f;

        // --- Normalize diagonal input ---
        if (input.sqrMagnitude > 1f)
            input.Normalize();

        // --- Apply horizontal force ---
        if (input.x != 0)
        {

            Debug.Log("input.x: " + input.x);

            OnHorizontalMovement?.Invoke(this, (int)input.x);
            rb.AddForce(Vector3.right * input.x * moveForce, ForceMode.Force);
        }
        else
        {
            OnHorizontalMovement?.Invoke(this, 0);

        }

        // --- Apply vertical (flight) impulse ---


  
        if (input.y > 0 && mana > 0 && rb.linearVelocity.y < maxVerticalSpeed)
        {
            mana -= manaConsumptionOnFly;
            rb.AddForce(Vector3.up * flightForce, ForceMode.Impulse);
            OnVerticalMovement?.Invoke(this, true);
        }
        else
        {
            OnVerticalMovement?.Invoke(this, false);
        }

    }

    private void ApplyGravity()
    {
        // Apply manual gravity so we can tweak it easily
        rb.AddForce(Vector3.up * gravityScale, ForceMode.Acceleration);
    }


    private void ClampVelocity()
    {
        Vector3 v = rb.linearVelocity;

        v.x = Mathf.Clamp(v.x, -maxHorizontalSpeed, maxHorizontalSpeed);
        v.y = Mathf.Clamp(v.y, -Mathf.Abs(gravityScale) * 0.75f, maxVerticalSpeed);

        rb.linearVelocity = v;
    }
    private void ApplyAirFriction()
    {
        // Apply some horizontal drag when not pressing movement keys
        bool pressingHorizontal = Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed;

        if (!pressingHorizontal)
        {
            Vector3 v = rb.linearVelocity;
            v.x *= 1f - (Time.fixedDeltaTime * airResistance); 
            rb.linearVelocity = v;
        }
    }


    void HandleRotation()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 playerScreenPos = mainCamera.WorldToScreenPoint(transform.position);
        float deltaX = mouseScreenPos.x - playerScreenPos.x;

        int newDirection = 0;
        if (deltaX > 1f)
            newDirection = 1;
        else if (deltaX < -1f)
            newDirection = -1;

     
        if (newDirection != mouseDirection)
        {
            mouseDirection = newDirection;
            OnMousePoisitionChange?.Invoke(this,mouseDirection);
        }

        // Apply rotation if mouse is not centered
        if (newDirection != 0)
        {
            float targetRotation = newDirection > 0 ? 0f : 180f;
            // 180 is left, 0 is right

            float currentRotation = transform.eulerAngles.y;
            float newRotation = Mathf.LerpAngle(currentRotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0, newRotation, 0);
        }
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayerMask);
    }
    public float GetSpeed()
    {
        return rb.linearVelocity.magnitude;
    }

    public float GetHealth()
    {
        return health;
    }
 
    private void OnTriggerStay(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out ResourcePickUp resourcePickUp) && Keyboard.current.eKey.isPressed)
        {
            OnResourcePickUp?.Invoke(this, new OnResourcePickUpArgs
            {
                resourceAmount = 1,
            });
            resourcePickUp.DestroySelf();
            return;
        }

    }

    void OnCollisionEnter(Collision collision)
    {
        float impactThreshold = 10f;
        float impactMagnitudeMultiplier = 1.5f;


        if (collision.relativeVelocity.magnitude > impactThreshold)
        {
            health -= collision.relativeVelocity.magnitude * impactMagnitudeMultiplier;
            Debug.Log("Severe impact! Health reduced to: " + health);
        }


        ;
    }

    // Dev only, visualize velocity in editor
    void OnDrawGizmos()
    {
        if (rb != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, transform.position + rb.linearVelocity);
        }
    }
}