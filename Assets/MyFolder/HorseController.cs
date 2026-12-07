using UnityEngine;

public class HorseController : MonoBehaviour
{
    [Header("Hastighedsindstillinger")]
    public float maxForwardSpeed = 12f;  
    public float maxBackwardSpeed = -2f; 
    public float acceleration = 3f;      
    public float brakingSpeed = 5f;     
    public float rotationSpeed = 60f;    

    [Header("Springindstillinger")]
    public float jumpForce = 16f;               // Højere = mere opadgående løft (øget fra 9.5)
    public float jumpGravityMultiplier = 2.2f;  // Over 1.0 = stærkere tyngdekraft på vej op
    public float fallGravityMultiplier = 2.8f;  // Endnu hurtigere nedad på vej ned i landingen
    public KeyCode jumpKey = KeyCode.Space; 

    [Header("Jord-tjek Indstillinger")]
    public LayerMask groundLayer = ~0;         
    public float groundCheckRadius = 0.35f;

    [Header("Manuel Animator Reference")]
    public Animator customAnimator;

    private Rigidbody rb;
    private BoxCollider boxCol;
    private float currentSpeed = 0f;
    private bool isGrounded = false;
    private float lastJumpTime = -1f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        boxCol = GetComponent<BoxCollider>();
        
        if (customAnimator == null)
        {
            customAnimator = GetComponentInChildren<Animator>();
        }
        
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    [System.Obsolete]
    void Update()
    {
        // 1. TJEK OM HESTEN ER PÅ JORDEN
        CheckGround();

        // 2. STYRING AF FART (W og S)
        bool pressedW = Input.GetKey(KeyCode.W) || (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.wKey.isPressed);
        bool pressedS = Input.GetKey(KeyCode.S) || (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.sKey.isPressed);

        if (pressedW)
        {
            currentSpeed += acceleration * Time.deltaTime;
        }
        else if (pressedS)
        {
            currentSpeed -= brakingSpeed * Time.deltaTime;
        }

        currentSpeed = Mathf.Clamp(currentSpeed, maxBackwardSpeed, maxForwardSpeed);

        // 3. DREJNING (A og D)
        float turnInput = Input.GetAxis("Horizontal"); 
        float turnAmount = turnInput * rotationSpeed * Time.deltaTime;
        transform.Rotate(0, turnAmount, 0);

        // 4. SPRING (Mellemrum)
        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            isGrounded = false;
            lastJumpTime = Time.time;
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
            
            if (customAnimator != null)
            {
                customAnimator.ResetTrigger("Jump");
                customAnimator.SetTrigger("Jump");
            }
        }

        // 5. OPDATER ANIMATIONER
        if (customAnimator != null)
        {
            customAnimator.SetFloat("Speed", currentSpeed);
            customAnimator.SetBool("IsGrounded", isGrounded);
        }
    }

    [System.Obsolete]
    void FixedUpdate()
    {
        // 6. FYSISK BEVÆGELSE
        Vector3 moveDirection = transform.forward * currentSpeed;
        rb.velocity = new Vector3(moveDirection.x, rb.velocity.y, moveDirection.z);

        // 7. KRAFTIGERE TYNGDEKRAFT I LUFTEN (Hurtigere op og ned)
        if (!isGrounded)
        {
            float currentMultiplier = rb.velocity.y < 0 ? fallGravityMultiplier : jumpGravityMultiplier;
            Vector3 extraGravity = Physics.gravity * (currentMultiplier - 1f);
            rb.AddForce(extraGravity, ForceMode.Acceleration);
        }
    }

    private void CheckGround()
    {
        if (Time.time - lastJumpTime < 0.25f)
        {
            isGrounded = false;
            return;
        }

        Vector3 checkPos = transform.position;
        if (boxCol != null)
        {
            checkPos = transform.TransformPoint(boxCol.center - new Vector3(0f, boxCol.size.y * 0.5f, 0f));
        }

        Collider[] hits = Physics.OverlapSphere(checkPos, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
        isGrounded = false;
        foreach (Collider hit in hits)
        {
            if (hit.transform.root != transform.root)
            {
                isGrounded = true;
                break;
            }
        }
    }
}
