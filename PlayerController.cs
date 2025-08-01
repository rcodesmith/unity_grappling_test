using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    
    [Header("Grappling Hook")]
    public GameObject grapplingHookPrefab;
    public Transform hookSpawnPoint;
    public float hookSpeed = 15f;
    public LineRenderer ropeRenderer;
    
    private Rigidbody2D rb;
    private bool isGrounded;
    private GameObject currentHook;
    private bool isGrappling;
    private DistanceJoint2D ropeJoint;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (ropeRenderer == null)
        {
            ropeRenderer = GetComponent<LineRenderer>();
        }
        
        if (ropeRenderer != null)
        {
            ropeRenderer.enabled = false;
            ropeRenderer.positionCount = 2;
        }
    }
    
    void Update()
    {
        HandleMovement();
        HandleGrapplingHook();
        UpdateRopeRenderer();
    }
    
    void HandleMovement()
    {
        if (!isGrappling)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
            
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }
    
    void HandleGrapplingHook()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (currentHook == null)
            {
                ShootGrapplingHook();
            }
            else
            {
                ReleaseGrapplingHook();
            }
        }
    }
    
    void ShootGrapplingHook()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        
        Vector2 direction = (mousePosition - hookSpawnPoint.position).normalized;
        
        GameObject hook = Instantiate(grapplingHookPrefab, hookSpawnPoint.position, Quaternion.identity);
        currentHook = hook;
        
        GrapplingHook hookScript = hook.GetComponent<GrapplingHook>();
        if (hookScript != null)
        {
            hookScript.Initialize(this, direction, hookSpeed);
        }
    }
    
    public void OnHookAttached(Vector3 attachPoint)
    {
        isGrappling = true;
        
        ropeJoint = gameObject.AddComponent<DistanceJoint2D>();
        ropeJoint.connectedBody = currentHook.GetComponent<Rigidbody2D>();
        ropeJoint.enableCollision = false;
        ropeJoint.distance = Vector2.Distance(transform.position, attachPoint);
        
        if (ropeRenderer != null)
        {
            ropeRenderer.enabled = true;
        }
    }
    
    public void ReleaseGrapplingHook()
    {
        isGrappling = false;
        
        if (ropeJoint != null)
        {
            Destroy(ropeJoint);
            ropeJoint = null;
        }
        
        if (currentHook != null)
        {
            Destroy(currentHook);
            currentHook = null;
        }
        
        if (ropeRenderer != null)
        {
            ropeRenderer.enabled = false;
        }
    }
    
    void UpdateRopeRenderer()
    {
        if (ropeRenderer != null && currentHook != null && ropeRenderer.enabled)
        {
            ropeRenderer.SetPosition(0, hookSpawnPoint.position);
            ropeRenderer.SetPosition(1, currentHook.transform.position);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}