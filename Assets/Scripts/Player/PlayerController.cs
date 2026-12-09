using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float focusSpeedMultiplier = 0.5f;
    
    [Header("Screen Bounds")]
    [SerializeField] private float screenPadding = 0.3f;
    
    [Header("Hitbox")]
    [SerializeField] private GameObject hitboxVisual;
    
    private Rigidbody2D rb;

    private Vector2 movementInput;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        ReadInput();
        UpdateHitboxVisual();
    }
    
    private void FixedUpdate()
    {
        Move();
    }

    private void UpdateHitboxVisual()
    {
        bool isFocusMode = Input.GetKey(KeyCode.LeftShift);

        if (hitboxVisual != null)
        {
            hitboxVisual.SetActive(isFocusMode);
        }
    }

    private void ReadInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movementInput = new Vector2(horizontal, vertical).normalized;
    }

    
   
    
    private void Move()
    {
        float currentSpeed = moveSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed *= focusSpeedMultiplier;
        }

        Vector2 movement = movementInput * currentSpeed * Time.fixedDeltaTime;

        Vector2 newPosition = rb.position + movement;

        newPosition = ClampPosition(newPosition);

        rb.MovePosition(newPosition);
    }



    
    
    private Vector2 ClampPosition(Vector2 position)
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
            return position;

        Vector3 minBounds = mainCamera.ViewportToWorldPoint(
            new Vector3(0, 0, 0)
        );

        Vector3 maxBounds = mainCamera.ViewportToWorldPoint(
            new Vector3(1, 1, 0)
        );

        float halfWidth = transform.localScale.x / 2f;
        float halfHeight = transform.localScale.y / 2f;

        float clampedX = Mathf.Clamp(
            position.x,
            minBounds.x + halfWidth + screenPadding,
            maxBounds.x - halfWidth - screenPadding
        );

        float clampedY = Mathf.Clamp(
            position.y,
            minBounds.y + halfHeight + screenPadding,
            maxBounds.y - halfHeight - screenPadding
        );

        return new Vector2(clampedX, clampedY);
    }



}