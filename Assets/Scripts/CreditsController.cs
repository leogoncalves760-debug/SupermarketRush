using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Credits screen: the Back button or the Menu/Back action (Esc) returns to the main menu.
public class CreditsController : MonoBehaviour
{
    InputAction back;

    void Start()
    {
        GetComponent<UIDocument>().rootVisualElement.Q<Button>("back-button").clicked += Back;
        (back = InputSystem.actions.FindAction("Menu/Back")).Enable();
    }

    void Update() { if (back.WasPressedThisFrame()) Back(); }

    void Back() => SceneManager.LoadScene("MainMenu");
}
