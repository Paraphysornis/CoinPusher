using UnityEngine;

public class CoinShooter : MonoBehaviour
{
    public GameObject goldPrefab, silverPrefab;
    public float shootForce = 500.0f;
    public uint coinCount = 100;
    public float speed = 5.0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (coinCount != 0)
            {
                Shoot();
            }
        }

        if (Input.GetKey(KeyCode.LeftArrow) && this.transform.position.x < 5)
        {
            this.transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
        }

        if (Input.GetKey(KeyCode.RightArrow) && this.transform.position.x > -5)
        {
            this.transform.position -= new Vector3(speed * Time.deltaTime, 0, 0);
        }
    }

    void Shoot()
    {
        coinCount--;
        GameObject coin;
        int r = Random.Range(0, 20);

        if (r == 0)
        {
            coin = Instantiate(goldPrefab, transform.position, transform.rotation);
        }
        else
        {
            coin = Instantiate(silverPrefab, transform.position, transform.rotation);
        }

        Rigidbody rb = coin.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * shootForce);
    }
}
