using UnityEngine;
using StarterAssets;

public class DeathHandler : MonoBehaviour
{
    [SerializeField] Canvas gameOverUi;

    private void Start()
    {
        gameOverUi.enabled = false;
    }

    public void ProcessDeath()
    {
        gameOverUi.enabled = true;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GetComponent<FirstPersonController>().enabled = false;
        GetComponent<StarterAssetsInputs>().cursorLocked = false;
    }

}
