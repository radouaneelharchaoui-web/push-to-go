
using UnityEngine;

public class CameraScaler : MonoBehaviour
{
    public bool maintainWidth = true;
    [Range(-1, 1)]
    public float adaptPosition;
    float defaultWidth;
    float defaultHeight;
    Vector3 CameraPos;

    void Start()
    {
        Application.targetFrameRate = 60;

        CameraPos = Camera.main.transform.position;

        defaultHeight = 8.15f;
        defaultWidth = 8.15f * 1280f/720f;

        if (maintainWidth)
        {
            Camera.main.orthographicSize = defaultWidth / Camera.main.aspect;
            Camera.main.transform.position = new Vector3(CameraPos.x, CameraPos.y + adaptPosition * (defaultHeight - Camera.main.orthographicSize), CameraPos.z);
        }
        else
        {
            Camera.main.transform.position = new Vector3(CameraPos.x + adaptPosition * (defaultWidth - Camera.main.orthographicSize * Camera.main.aspect), CameraPos.y, CameraPos.z);
        }
    }
}
