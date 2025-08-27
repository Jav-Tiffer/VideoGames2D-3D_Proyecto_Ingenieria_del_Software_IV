using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSelect : MonoBehaviour
{
    public bool enableSelectCharacter;

    public enum Player { Economico, Todoterreno, Todoterreno1, Todoterreno2 }
    public Player playerSelected;

    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public RuntimeAnimatorController[] playerController;
    public Sprite[] playerRenderer;
    // Start is called before the first frame update
    void Start()
    {
        if (enableSelectCharacter)
        {
            ChangePlayerInMenu();
        }
        else
        {
            // Recuperar el personaje guardado
            string savedPlayer = PlayerPrefs.GetString("PlayerSelected", "Economico");

            switch (savedPlayer)
            {
                case "Economico":
                    spriteRenderer.sprite = playerRenderer[0];
                    animator.runtimeAnimatorController = playerController[0];
                    break;

                case "Todoterreno":
                    spriteRenderer.sprite = playerRenderer[1];
                    animator.runtimeAnimatorController = playerController[1];
                    break;

                case "Todoterreno1":
                    spriteRenderer.sprite = playerRenderer[2];
                    animator.runtimeAnimatorController = playerController[2];
                    break;

                case "Todoterreno2":
                    spriteRenderer.sprite = playerRenderer[3];
                    animator.runtimeAnimatorController = playerController[3];
                    break;

                default:
                    spriteRenderer.sprite = playerRenderer[0];  // Fallback a "Economico"
                    animator.runtimeAnimatorController = playerController[0];
                    break;
            }
        }
    }

    public void ChangePlayerInMenu()
    {
        switch (PlayerPrefs.GetString("PlayerSelected"))
        {
            case "Economico":
                spriteRenderer.sprite = playerRenderer[0];
                animator.runtimeAnimatorController = playerController[0];
                break;

            case "Todoterreno":
                spriteRenderer.sprite = playerRenderer[1];
                animator.runtimeAnimatorController = playerController[1];
                break;

            case "Todoterreno1":
                spriteRenderer.sprite = playerRenderer[2];
                animator.runtimeAnimatorController = playerController[2];
                break;

            case "Todoterreno2":
                spriteRenderer.sprite = playerRenderer[3];
                animator.runtimeAnimatorController = playerController[3];
                break;

            default:
                break;
        }
    }

}
