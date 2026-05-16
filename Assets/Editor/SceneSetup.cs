using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;

public class SceneSetup
{
    [MenuItem("Tools/Setup Push to Go Scene")]
    public static void SetupScene()
    {
        // Find or create [Managers] GameObject
        GameObject managers = GameObject.Find("[Managers]");
        if (managers == null)
        {
            managers = new GameObject("[Managers]");
            Undo.RegisterCreatedObjectUndo(managers, "Create [Managers]");
        }

        // Add required components
        if (managers.GetComponent<PlatformManager>() == null)
            Undo.AddComponent<PlatformManager>(managers);

        if (managers.GetComponent<GamepadInputHandler>() == null)
            Undo.AddComponent<GamepadInputHandler>(managers);

        if (managers.GetComponent<UINavigationManager>() == null)
            Undo.AddComponent<UINavigationManager>(managers);

        // Find or create SelectionHighlight
        Transform highlightTransform = managers.transform.Find("SelectionHighlight");
        GameObject highlightObj = null;

        if (highlightTransform == null)
        {
            // Find the Canvas
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Error", "No Canvas found in scene. Please create a Canvas first.", "OK");
                return;
            }

            highlightObj = new GameObject("SelectionHighlight");
            Undo.RegisterCreatedObjectUndo(highlightObj, "Create SelectionHighlight");
            highlightObj.transform.SetParent(canvas.transform, false);

            // Add Image component
            Image img = Undo.AddComponent<Image>(highlightObj);
            img.color = new Color(1f, 1f, 0f, 0.5f); // Yellow, 50% alpha
            img.raycastTarget = false;

            // Add RectTransform
            RectTransform rect = highlightObj.GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(100f, 100f);
        }
        else
        {
            highlightObj = highlightTransform.gameObject;
        }

        // Assign to UINavigationManager
        UINavigationManager uiNav = managers.GetComponent<UINavigationManager>();
        if (uiNav != null)
        {
            uiNav.selectionHighlight = highlightObj.GetComponent<Image>();
            EditorUtility.SetDirty(uiNav);
        }

        // Ensure all Buttons have automatic navigation
        Button[] buttons = Object.FindObjectsOfType<Button>();
        foreach (Button btn in buttons)
        {
            if (btn.navigation.mode == Navigation.Mode.None)
            {
                Navigation nav = btn.navigation;
                nav.mode = Navigation.Mode.Automatic;
                btn.navigation = nav;
                EditorUtility.SetDirty(btn);
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Success", "Scene setup complete!\n\n✓ [Managers] GameObject created\n✓ PlatformManager, GamepadInputHandler, UINavigationManager added\n✓ SelectionHighlight Image created\n✓ All Buttons set to Automatic navigation", "OK");
    }
}
