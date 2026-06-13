using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScorePan : MonoBehaviour
{
    public Text scoreTxt;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowPan()
    {
        Time.timeScale = 0;
        gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        CanvaSCR cs = GameObject.Find("Canvas").GetComponent<CanvaSCR>();
        scoreTxt.text = $"Score: {cs.kills.ToString()}";
    }
}
