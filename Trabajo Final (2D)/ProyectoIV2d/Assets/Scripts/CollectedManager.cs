using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CollectedManager : MonoBehaviour
{
    private Text scoreText;
    private static int wilasCollected = 0;

    public int totalWilasRequired = 10;
    private bool sceneChanging = false; // Para evitar múltiples invocaciones

    void Start()
    {
        scoreText = GameObject.Find("Score").GetComponent<Text>();
        UpdateScoreText();
    }

    public void AddWila()
    {
        if (sceneChanging) return; // Evita que se siga sumando si ya va a cambiar la escena

        wilasCollected++;
        UpdateScoreText();

        if (wilasCollected >= totalWilasRequired && !sceneChanging)
        {
            sceneChanging = true;
            Invoke("ChangeScene", 0.5f);
        }
    }

    public void ResetWilasCount()
    {
        wilasCollected = 0;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Wilas Recogidas: " + wilasCollected;
        }
    }

    private void ChangeScene()
    {
        wilasCollected = 0; // Se reinicia solo al cambiar de escena
        SceneManager.LoadScene("Menu");
    }
}
