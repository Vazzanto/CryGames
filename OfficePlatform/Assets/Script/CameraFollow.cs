using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform target;
    private Vector3 offset;
    public float RotationSpeedO= 90f;
    public float RotationSpeedV = 90f;
    private float input0 = 0f;
    private float input1 = 0f;

    private float gradiO;
    private float gradiV;
    void Start()
    {
        offset = transform.position - target.position;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            input0 = -1f;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            input0 = 1f;
        }
        else
        {
            input0 = 0f;
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            input1 = 1f;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            input1 = -1f;
        }
        else
        {
            input1 = 0f;
        }
    }


    // Update is called once per frame
    void LateUpdate()
    {
        //Sposta la telecamera prendendo il riferimento e sommandolo a offset per mantenere sempre la stessa distanza
        transform.position = target.position + offset;

        if (input0 != 0f)
            {
            gradiO= input0 * RotationSpeedO * Time.deltaTime;
            //Comando per ruotare intorno a un asse [ transform.RotateAround(target.position, Vector3.up, gradi)]
            transform.RotateAround(target.position, Vector3.up, gradiO);
            offset = transform.position - target.position;
           
        }
        if (input1 != 0f)
        {
            gradiV = input1 * RotationSpeedV * Time.deltaTime;
            //Comando per ruotare intorno a un asse [ transform.RotateAround(target.position, Vector3.up, gradi)]
            transform.RotateAround(target.position, transform.right, gradiV);
            offset = transform.position - target.position;
        }
    }
}
