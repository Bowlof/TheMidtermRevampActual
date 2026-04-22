
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro.Examples;
using Unity.VisualScripting;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    private Trail follow = null;

    private Rigidbody rb; 
    // Start is called before the first frame update
    public bool hasScored = false;

    public bool hasBeenCollected = false;

    CamPlayerFollow camFollow;

    private Stack<Collectable> collectables = new Stack<Collectable>();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        camFollow = Camera.main.GetComponent<CamPlayerFollow>();
    }
    public Trail following
    {

        set
        {
            if(!hasScored){
                follow = value;
            }
            else
            {
                follow = null;
            }
        }
        get
        {
            return follow;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (follow)
        {
            //x stays with trail
            Vector3 p  = transform.position;
            p.x = follow.position.x;
            p.z = follow.position.z;
            transform.position = p;
        }
        if (transform.position.y < 0)
        {
            Destroy(gameObject);
        }
        
    }

    void OnCollisionEnter(Collision other)
{
    if (other.gameObject.CompareTag("Ground"))
    {
        rb.AddForce(Vector3.up * 2f, ForceMode.VelocityChange);
    }
}
    public void Score()
    {
        if(hasScored) return;
        hasScored= true;

        Trail previousFollow = follow;
        follow = null;

        GoNext(previousFollow);
    }

    private Collectable FindNextCollectable()
    {
        Collectable[] all = FindObjectsOfType<Collectable>();

        foreach(var c in all)
        {
            if (!c.hasScored && c != this)
            {
                return c;
            }
            
        }
        return null;
    }
    private void GoNext(Trail previousFollow)
    {
        Collectable next = FindNextCollectable();

        if(next != null)
        {
            next.following = previousFollow;
        }
        
    }
}
