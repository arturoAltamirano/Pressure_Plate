using UnityEngine;

public class PlateEntered : MonoBehaviour
{
    [SerializeField] GameObject Gate;
    [SerializeField] GameObject upPos;
    [SerializeField] GameObject downPos;
    [SerializeField]float speed;

    private float T = 0.0f;

    private Vector3 start, end;

    void Start()
    {
        //Debug.Log($"start");

        start = end = Gate.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //we need to update every frame - set this value to make it move
        T += speed * Time.deltaTime;

        //start, end, and T for lerp
        Gate.transform.position = Vector3.Lerp(start, end, T);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Stepped on plate.");

        T = 0;

        end = upPos.transform.position; 
        start = downPos.transform.position;
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"Stepped off plate.");

        T = 0;

        start = upPos.transform.position; 
        end = downPos.transform.position;
    }
}