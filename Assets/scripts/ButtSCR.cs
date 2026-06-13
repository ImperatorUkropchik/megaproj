using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtSCR : MonoBehaviour
{
    private SpawnerScr[] SS;
    // Start is called before the first frame update
    void Start()
    {
        SS = FindObjectsOfType<SpawnerScr>();
        Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Light()
    {
        ChangeMode(15, 20);
    }
    public void Medium()
    {
        ChangeMode(10, 15);
    }
    public void Hard()
    {
        ChangeMode(5, 10);
    }
    private void ChangeMode(int min, int max)
    {
        foreach (SpawnerScr ss in SS)
        {
            ss.min = min;
            ss.max = max;
            ss.StartInvoke();
        }
        Cursor.lockState = CursorLockMode.Locked;
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }
}
