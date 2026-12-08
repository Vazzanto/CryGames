using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public Transform Camera;
    private Rigidbody rb;
    public float forzaSalto = 5f;
    public float velocitàMov = 4f;
    private bool aTerra = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
      
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //variabili per il movimento giocatore
        float inputX = 0f;
        float inputZ = 0f;
        //Richiamo valori posizione telecamera
        Vector3 forward = Camera.transform.forward;
        Vector3 right = Camera.transform.right;
        //facciamo in modo di non dare peso all' altezza, ...
        forward.y = 0f;
        right.y = 0f;
        //normalizziamo, quindi i valori sono tutti a 1, così la velocità dipende solo dal parametro da noi creato
        forward = forward.normalized;
        right = right.normalized;

        //impostiamo come cambiano le variabili per poterle usare per il movimento
        if (Input.GetKey(KeyCode.D))
        {
            inputX = 1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputX = -1f;
        }
        if (Input.GetKey(KeyCode.W))
        {
            inputZ = 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputZ = -1f;
        }

        //Creiamo un nuovo vettore che si muove nella direzione degli assi x e z corretti
        Vector3 movimento = (forward * inputZ) + (right * inputX);

        transform.position = transform.position + (movimento * velocitàMov * Time.deltaTime);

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
