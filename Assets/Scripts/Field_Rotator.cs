using UnityEngine;

public class Field_Rotator : MonoBehaviour
{
    public float rotationSpeed = 10f; // Speed of rotation in degrees per second    
    //public Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
