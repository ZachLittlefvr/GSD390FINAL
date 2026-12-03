using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class EnemySpawning : MonoBehaviour
{
    public Rigidbody enemy;
    private float SpawnX;
    private float SpawnZ;
    public Transform player;
    private int spawnTimer;
    public int EndTimer;
    private int spawnFaster;
    public TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTimer = 0;
        spawnFaster = 2;
        EndTimer = 2000;
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Keep Staying Alive!";
        spawnTimer = spawnTimer + 1;
        if((10000 - spawnFaster) < 0)
        {
            scoreText.text = "Survive For:" + EndTimer;
            spawnTimer = 500;
            EndTimer = EndTimer - 1;
            Debug.Log(EndTimer);
            if(EndTimer < 0)
            {
                SceneManager.LoadScene("GameWin");
            }

            
        }
        if(spawnTimer > 500 - spawnFaster)
        {
            
        int Side = Random.Range(1,2);
        if(Side == 1)
        {
            SpawnX = Random.Range(player.position.x - 50f,player.position.x - 10f);
        }
        else
        {
            SpawnX = Random.Range(player.position.x + 10f,player.position.x + 50f);
        }
        Side = Random.Range(1,2);
        if(Side == 1)
        {
            SpawnZ = Random.Range(player.position.z - 50f,player.position.z - 10f);
        }
        else
        {
            SpawnZ = Random.Range(player.position.z + 10f,player.position.z + 50f);
        }
        Vector3 SpawnLocation = new Vector3(SpawnX, 1, SpawnZ);

        Rigidbody spawned = Instantiate(enemy, SpawnLocation, transform.rotation);
        spawnTimer = 0;
        
        spawnFaster = spawnFaster + 10;
        }
    }
}
