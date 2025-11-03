using UnityEngine;

public class Coin : MonoBehaviour
{
    public uint plusCount;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "CoinDestroyer")
        {
            FindObjectOfType<CoinShooter>().coinCount += plusCount;
            Destroy(this.gameObject);
        }
    }
}
