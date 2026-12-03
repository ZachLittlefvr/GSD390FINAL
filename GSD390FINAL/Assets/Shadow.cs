using UnityEngine;

public class Shadow : MonoBehaviour
{
    public Transform Player;
    public float height;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = new Vector3(Player.position.x,height ,Player.position.z);
    }
}
