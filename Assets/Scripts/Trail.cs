using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trail : MonoBehaviour
{
    Queue<Vector3> positions = new Queue<Vector3>();
    // Start is called before the first frame update
    void Start()
    {
        positions.Enqueue(transform.position); //starting position
    }
    public Vector3 position { get { return positions.Peek();}} //returns a vector3
    // Update is called once per frame
    void FixedUpdate()
    {
        positions.Enqueue(transform.position);
        while(positions.Count > 50)
        {
            positions.Dequeue(); //pop/ throw away the oldest position
        }

    }
}
