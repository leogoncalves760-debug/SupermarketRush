using UnityEditor;
using UnityEditor.SceneManagement;

// Makes the editor's Play button always start from the MainMenu scene,
// whichever scene is open. Toggle it under Tools > Play From Main Menu.
[InitializeOnLoad]
public static class PlayFromMainMenu
{
    const string MenuPath = "Tools/Play From Main Menu";
    const string PrefKey = "SupermarketRush.PlayFromMainMenu";
    const string MainMenuPath = "Assets/Scenes/MainMenu.unity";

    static PlayFromMainMenu()
    {
        // Wait until the editor has finished loading before touching scenes.
        EditorApplication.delayCall += Apply;
    }

    static bool Enabled
    {
        get => EditorPrefs.GetBool(PrefKey, true);
        set => EditorPrefs.SetBool(PrefKey, value);
    }

    [MenuItem(MenuPath)]
    static void Toggle()
    {
        Enabled = !Enabled;
        Apply();
    }

    [MenuItem(MenuPath, true)]
    static bool ToggleValidate()
    {
        Menu.SetChecked(MenuPath, Enabled);
        return true;
    }

    static void Apply()
    {
        EditorSceneManager.playModeStartScene = Enabled
            ? AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuPath)
            : null;
    }
}
