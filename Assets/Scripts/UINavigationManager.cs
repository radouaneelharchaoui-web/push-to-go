using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UINavigationManager : MonoBehaviour
{
    public static UINavigationManager Instance { get; private set; }
    public Image selectionHighlight;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!PlatformManager.UseGamepadNavigation)
        {
            if (selectionHighlight) selectionHighlight.gameObject.SetActive(false);
            return;
        }
        UpdateHighlight();
    }

    void UpdateHighlight()
    {
        if (EventSystem.current == null) return;
        var sel = EventSystem.current.currentSelectedGameObject;
        if (sel == null)
        {
            if (selectionHighlight) selectionHighlight.gameObject.SetActive(false);
            return;
        }
        if (selectionHighlight)
        {
            selectionHighlight.gameObject.SetActive(true);
            var r = sel.GetComponent<RectTransform>();
            if (r != null)
            {
                selectionHighlight.rectTransform.position = r.position;
                selectionHighlight.rectTransform.sizeDelta = r.sizeDelta + new Vector2(10f, 10f);
            }
        }
    }

    public static void SetFirstSelected(GameObject panel)
    {
        if (!PlatformManager.UseGamepadNavigation || EventSystem.current == null) return;
        foreach (Button btn in panel.GetComponentsInChildren<Button>(false))
        {
            if (btn.interactable && btn.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(btn.gameObject);
                return;
            }
        }
    }
}
