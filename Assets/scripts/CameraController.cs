using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    public float mouseSensitivity = 2f;
    public Transform playerBody;

    float xRotation = 0f;

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime * 100;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime * 100;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);

        RaycastHit ray;
        if(Physics.Raycast(transform.position, transform.forward, out ray, 100))
        {
            Transform obj = ray.transform;
            if (Input.GetMouseButtonDown(0))
            {
                AudioSource AS = gameObject.GetComponent<AudioSource>();
                AS.PlayOneShot(AS.clip);
                if (obj.CompareTag("Enemy"))
                {
                    Debug.Log("svs");
                    obj.GetComponent<EnemyScr>().TakeDamage(50);
                }
            }  
        }
    }

}