using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Credits screen: the Back button or Esc returns to the main menu.
public class CreditsController : MonoBehaviour
{
    void Start() => GetComponent<UIDocument>().rootVisualElement.Q<Button>("back-button").clicked += Back;

    void Update() { if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Back(); }

    void Back() => SceneManager.LoadScene("MainMenu");
}
