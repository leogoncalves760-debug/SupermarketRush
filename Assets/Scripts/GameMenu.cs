using UnityEngine;
using UnityEngine.UIElements;

// Shared menu helpers: showing overlays and the "Are you sure?" quit dialog.
public static class GameMenu
{
    public static void Show(VisualElement element, bool show) => element.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;

    // Makes quitButton open the "quit-confirm" dialog in root; Yes quits, No closes it.
    public static void SetupQuit(VisualElement root, Button quitButton)
    {
        var dialog = root.Q("quit-confirm");
        quitButton.clicked += () => Show(dialog, true);
        root.Q<Button>("quit-no").clicked += () => Show(dialog, false);
        root.Q<Button>("quit-yes").clicked += Quit;
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // the editor can't close the game, so stop Play mode
#else
        Application.Quit();
#endif
    }
}
