using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// The Menu/Pause action (Esc) pauses the level and opens the pause menu in the HUD. HUDController adds this automatically.
public class PauseMenu : MonoBehaviour
{
    VisualElement pauseMenu, quitConfirm, resultOverlay;
    InputAction pause;

    void Awake()
    {
        pause = InputSystem.actions.FindAction("Menu/Pause");
        var root = GetComponent<UIDocument>().rootVisualElement;
        pauseMenu = root.Q("pause-menu");
        quitConfirm = root.Q("quit-confirm");
        resultOverlay = root.Q("ResultOverlay");

        root.Q<Button>("resume-button").clicked += () => SetPaused(false);
        root.Q<Button>("main-menu-button").clicked += () => SceneManager.LoadScene("MainMenu");
        GameMenu.SetupQuit(root, root.Q<Button>("pause-quit-button"));
    }

    // No pausing while the level's result screen is showing.
    void OnEnable() => pause.Enable();

    void Update() { if (pause.WasPressedThisFrame() && resultOverlay.style.display != DisplayStyle.Flex) SetPaused(Time.timeScale > 0); }

    void SetPaused(bool paused)
    {
        Time.timeScale = paused ? 0 : 1;
        GameMenu.Show(pauseMenu, paused);
        GameMenu.Show(quitConfirm, false);
        foreach (var player in PlayerInput.all) { if (paused) player.DeactivateInput(); else player.ActivateInput(); }
        pause.Enable(); // deactivating the player turns off the whole actions asset, Menu map included
    }

    void OnDestroy() => Time.timeScale = 1; // leaving the level while paused must not freeze the next scene
}
