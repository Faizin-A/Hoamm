using UnityEngine;
using MoreMountains.TopDownEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject menuPanel;   // drag StartSplash

    bool menuActive = true;
    GameObject reticle;
    InputManager inputManager;

    void Start()
    {
        if (menuPanel != null) menuPanel.SetActive(true);
        Freeze();
    }

    void Update()
    {
        if (menuActive) Freeze();
    }

    void Freeze()
    {
        Time.timeScale = 0f;
        Cursor.visible = true;

        if (inputManager == null) inputManager = FindObjectOfType<InputManager>();
        if (inputManager != null) inputManager.InputDetectionActive = false;

        foreach (WeaponAim aim in FindObjectsOfType<WeaponAim>())
            aim.enabled = false;

        if (reticle == null) reticle = GameObject.Find("KoalaUIReticle(Clone)");
        if (reticle != null) reticle.SetActive(false);
    }

    public void OnPlayClicked()
    {
        menuActive = false;
        if (menuPanel != null) menuPanel.SetActive(false);

        if (inputManager != null) inputManager.InputDetectionActive = true;

        foreach (WeaponAim aim in FindObjectsOfType<WeaponAim>(true))
            aim.enabled = true;

        if (reticle != null) reticle.SetActive(true);

        Time.timeScale = 1f;
    }
}