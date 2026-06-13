using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScr : MonoBehaviour
{
    public GameObject enemy;
    public int min;
    public int max;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void StartInvoke()
    {
        InvokeRepeating("SpawnEnemy", 0f, Random.Range(min, max));
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    private void SpawnEnemy()
    {
        Instantiate(enemy, gameObject.transform);
    }

}
