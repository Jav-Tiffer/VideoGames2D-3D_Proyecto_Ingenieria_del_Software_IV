using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeSkin : MonoBehaviour
{
    public GameObject skinPanel;
    private bool inDoor = false;
    public GameObject player;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            skinPanel.gameObject.SetActive(true);
            inDoor = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            skinPanel.gameObject.SetActive(false);
            inDoor = false;
        }

    }

    public void SetPlayerEconomico()
    {
        PlayerPrefs.SetString("PlayerSelected", "Economico");
        ResetPlayerSkin();

    }

    public void SetPlayerTodoterreno()
    {
        PlayerPrefs.SetString("PlayerSelected", "Todoterreno");
        ResetPlayerSkin();

    }

    public void SetPlayerTodoterreno1l()
    {
        PlayerPrefs.SetString("PlayerSelected", "Todoterreno1");
        ResetPlayerSkin();

    }

    public void SetPlayerTodoterreno2()
    {
        PlayerPrefs.SetString("PlayerSelected", "Todoterreno2");
        ResetPlayerSkin();

    }

    private void ResetPlayerSkin()
    {
        skinPanel.gameObject.SetActive(false);
        player.GetComponent<PlayerSelect>().ChangePlayerInMenu();


    }

}
