using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    private PlayerController playerController;
    private Rigidbody2D rb;
    private bool hasAttached = false;
    private Vector2 targetDirection;
    private float speed;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    public void Initialize(PlayerController player, Vector2 direction, float hookSpeed)
    {
        playerController = player;
        targetDirection = direction;
        speed = hookSpeed;
        
        rb.velocity = direction * speed;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasAttached && !collision.gameObject.CompareTag("Player"))
        {
            AttachToSurface(collision);
        }
    }
    
    void AttachToSurface(Collision2D collision)
    {
        hasAttached = true;
        
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        
        Vector3 attachPoint = collision.contacts[0].point;
        transform.position = attachPoint;
        
        if (playerController != null)
        {
            playerController.OnHookAttached(attachPoint);
        }
    }
    
    void Update()
    {
        if (!hasAttached)
        {
            float maxDistance = 20f;
            if (Vector2.Distance(transform.position, playerController.transform.position) > maxDistance)
            {
                playerController.ReleaseGrapplingHook();
            }
        }
    }
}