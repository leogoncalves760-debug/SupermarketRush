using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

// Main menu buttons.
public class UIController : MonoBehaviour
{
    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.Q<Button>("start-button").clicked += () => SceneManager.LoadScene("LVL1");
        root.Q<Button>("credits-button").clicked += () => SceneManager.LoadScene("Credits");
        GameMenu.SetupQuit(root, root.Q<Button>("quit-button"));
    }
}
