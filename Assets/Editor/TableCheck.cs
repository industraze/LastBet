using UnityEditor;
using UnityEditor.SceneManagement;

public static class TableCheck
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Casino.unity");
        EditorApplication.EnterPlaymode();
    }
}
