
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Collections;
using UnityEngine;

public class Collector : MonoBehaviour
{
    Stack<Collectable> collectables = new Stack<Collectable>();
    
    void Start()
    {
        if (!GetComponent<Trail>())
        {
            gameObject.AddComponent<Trail>();
        }
    }
    
    public void AddCollectable(Collectable c)
    {
        if(collectables.Count > 0)
        {
            c.following = collectables.Peek().GetComponent<Trail>();
        }
        else
        {
            c.following = GetComponent<Trail>();
        }
        c.hasBeenCollected = true;
        collectables.Push(c);
        Debug.Log("Collectables Collected: " + collectables.Count);
    }
    public void ScoreAll(CamPlayerFollow camFollow) //called when player reaches CollisionBox
    {
        while (collectables.Count >0)
        {
            Collectable c = collectables.Pop();
            if (!c.hasScored)
            {
                c.Score();
                c.hasBeenCollected = true; //has been collected
                camFollow.addScore(1);
                
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision Detected");
       Collectable c = other.GetComponent<Collectable>();
       if(c == null || c.hasScored)
        {
            return;
        }
        if(!c.hasBeenCollected)
        {
            AddCollectable(c);
        }
            
        
    }
     public void ResetChain()
    {
        collectables.Clear();
        
    }
    
}
