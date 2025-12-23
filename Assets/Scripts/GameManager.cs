using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] List<GameObject> Roads=new List<GameObject>();
    [SerializeField] private Transform playerPrefab;
    [SerializeField] Transform carSpawn;
    

    private float previousPlayerZ;
    private float roadLenght = -3.1f;
    void Start()
    {
        // ilk zemini üret 
        Instantiate(Roads[0], transform.position, transform.rotation);
        for (int i = 1; i < Roads.Count; i++)
        {
            CreateRoad();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerPrefab.position.z > roadLenght -3.1f) 
        {
            CreateRoad();
        }   
    }

    private void FixedUpdate()
    {
        // oyuncunun z pozisyonundak deðiþimini hesaplama
        float deltaZ=playerPrefab.position.z - previousPlayerZ;

        // car spawner z eksenini yukarýdaki deðiþim kadar arttýrýr
        carSpawn.position += new Vector3(0, 0, deltaZ);

        // bir sonraki kare için önceki z pozisyonunu güncelle
        previousPlayerZ = playerPrefab.position.z;
    }
    void CreateRoad()
    {
        Instantiate(Roads[Random.Range(0,Roads.Count)],position:transform.forward*roadLenght,transform.rotation);
        roadLenght -= 3.1f;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(1);
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }
    
    public void odul()
    {
        SceneManager.LoadScene(3);
    }
}
