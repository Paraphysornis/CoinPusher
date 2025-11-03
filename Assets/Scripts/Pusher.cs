using UnityEngine;

public class Pusher : MonoBehaviour
{
    public float amplitude, speed;
    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        float z = amplitude * Mathf.Sin(Time.time * speed);
        transform.localPosition = startPosition + new Vector3(0, 0, z);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            collision.gameObject.transform.parent = this.transform;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            collision.gameObject.transform.parent = null;
        }
    }
}
