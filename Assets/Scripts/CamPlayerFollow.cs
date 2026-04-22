
using TMPro;
using UnityEngine;

public class CamPlayerFollow : MonoBehaviour
{
    // Start is called before the first frame update
    
    GameObject player;
    public playerController pc;
    [SerializeField] private TextMeshProUGUI camScore;
    public int Score = 0;
    
    void Awake()
    {

        player = GameObject.Find("player");
        if(player!= null)
        {
            pc = player.GetComponent<playerController>();
        }
    }
    // Update is called once per frame
    public void addScore(int amount)
    {
        Score += amount;
        
    }
     void FixedUpdate()
    {
        if (pc.CamFollow)
        {

        gameObject.transform.LookAt(player.transform.position, Vector3.up);
        gameObject.transform.position = player.transform.position + new Vector3(0,5,-10);

        camScore.text = "  SCORE: " + Score;
        }
        }
    
}
