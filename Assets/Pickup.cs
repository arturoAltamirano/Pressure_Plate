using TMPro;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    //to cast ray need object
    //[SerializeField] GameObject playerObject;
    [SerializeField] TextMeshPro pickupKeyText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //pickupKeyText
        
    }

    // Update is called once per frame
    void Update()
    {
        //continously cast a ray of limited length, determining if we are looking at our key 
        //could also use collider - trying to account for anything and practice use layers 

        //project our ray from viewport
        Ray ray = new Ray(transform.position, transform.forward);

        //use from personal project
        int KeyMask = LayerMask.GetMask("Key");

        //if we are in range of 10 and looking at key 
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, KeyMask))
        {
            Debug.Log("Looking at key");
            
            //set ui like in benga using serialize field 
            //serialize everything...box collider everything...
            pickupKeyText.text = "Press 'P' Key to pickup the Key!";

            if (Input.GetMouseButtonDown('P'))
            {
                pickupKeyText.enabled = false;

            }
        }
    }
}
