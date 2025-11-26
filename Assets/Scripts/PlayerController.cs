using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed; 
    public float groundDist;
    public LayerMask terrainLayer;
    public Rigidbody rb;
    public SpriteRenderer sr; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // ===== RAYCAST =====

        RaycastHit hit; 
        Vector3 castPos = transform.position;
        castPos.y += 1; 
        
        if (Physics.Raycast(castPos, -transform.up, out hit, Mathf.Infinity, terrainLayer))
        {
            if (hit.collider != null)   
            {
                Vector3 movePos = transform.position;
                movePos.y = hit.point.y + groundDist;
                transform.position = movePos;
            }
        }
    
        // ===== MOVIMIENTO =====
        float x = Input.GetAxisRaw("Horizontal"); // <-- Usa GetAxisRaw
        float y = Input.GetAxisRaw("Vertical");   // <-- Usa GetAxisRaw

        Vector3 moveDir = new Vector3(x, 0, y);
        rb.linearVelocity = moveDir * speed;   

        if (x != 0 && x < 0)
        {
            sr.flipX = true;
        }
        else if (x != 0 && x > 0)
        {
            sr.flipX = false;
        }
    }
}
