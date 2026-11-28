using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private Rigidbody rb;
    public float forzaSalto = 5f;
    public float velocità = 4f;
    private bool aTerra = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
      
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        Vector3 direzione = new Vector3(inputX, 0f, inputZ);
        transform.Translate(direzione * velocità * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && aTerra)
        {
            rb.AddForce(Vector3.up * forzaSalto, ForceMode.Impulse);
            aTerra = false;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) 
        {
            aTerra = true;
        }
    }
}
