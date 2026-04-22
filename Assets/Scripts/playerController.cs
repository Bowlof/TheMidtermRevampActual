
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class playerController : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float moveSpeed;
    [SerializeField] float jumpStrength;

    [SerializeField] private Transform picnic;
    bool tryJump = false;
    bool isGrounded = false;
    public bool CamFollow = true;
    Vector3 deltaMove;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    public void OnJump(InputValue value)
    {
        tryJump = value.isPressed;
        
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        deltaMove = new Vector3(input.x, 0f, input.y);
    }
    void FixedUpdate()
{
    // Apply horizontal force
    Vector3 targetForce = deltaMove * moveSpeed;
    rb.AddForce(targetForce, ForceMode.VelocityChange);

    // Jump
    if (isGrounded && tryJump)
    {
        rb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);
        isGrounded = false;
        tryJump = false;
    }
}
    void Update()
    {
        if(transform.position.y < -5f)
        {
            Respawn();
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        
    }
    void Respawn()
    {
       transform.position = picnic.position;
       rb.velocity = Vector3.zero; //stop falling
       rb.angularVelocity = Vector3.zero; //stop momentum
    }
}
