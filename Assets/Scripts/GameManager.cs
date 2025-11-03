using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Button resetButton;
    public Text countText;

    void Start()
    {
        resetButton.GetComponent<Button>().onClick.AddListener(Reset);
    }

    void Update()
    {
        countText.text = FindObjectOfType<CoinShooter>().coinCount.ToString();
    }

    public void Reset()
    {
        SceneManager.LoadScene("Sample");
    }
}
