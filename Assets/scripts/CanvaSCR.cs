using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CanvaSCR : MonoBehaviour
{
    public Text txtKills;
    public Text txtTimer;
    private float tt = 0;
    public int kills;
    int hui;
    //public GameObject winlock;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine("Timer");
        //hui = Random.Range(10, 25);
        //Invoke("WinLock", hui);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
            Cursor.lockState = CursorLockMode.None;
        }
        txtTimer.text = $"Time: {tt.ToString()}";
        txtKills.text = $"Kills: {kills.ToString()}";
    }
    private void FixedUpdate()
    {
        
    }
    IEnumerator Timer()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            tt++;
        }
    }
    /*
    private void WinLock()
    {
        Cursor.lockState = CursorLockMode.None;
        winlock.SetActive(true);
        StartCoroutine("Ebat");
    }
    
    private IEnumerator Ebat()
    {
        while (true)
        {
            AudioSource AS = winlock.GetComponentInParent<AudioSource>();
            AS.PlayOneShot(AS.clip);
            yield return new WaitForSeconds(0.2f);
        }
        
    }
    */
}
