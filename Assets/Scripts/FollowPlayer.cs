using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Player;
    private Vector3 offset = new Vector3(0.03000021f, 3.430007f, -2.815302f);

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position = Player.transform.position + offset; 
    }
}
