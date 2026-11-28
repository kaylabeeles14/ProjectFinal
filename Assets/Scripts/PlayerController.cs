using UnityEngine;

public class PlayerController : MonoBehaviour
{
   [SerializeField] private float speed = 10f;
   private Rigidbody rb;
   
   void Awake()
   {
    
    
   }

    void Start()
    {
       rb = GetComponent<Rigidbody>(); 
    }
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis ("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        rb.AddForce(movement * speed);
    }

}
