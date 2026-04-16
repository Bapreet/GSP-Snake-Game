using UnityEngine;

public class ScreenWrap2D : MonoBehaviour
{
    public float padding = 0.01f; // small buffer so it wraps cleanly

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 viewportPos = cam.WorldToViewportPoint(transform.position);

        bool wrapped = false;

        if (viewportPos.x < 0f - padding)
        {
            viewportPos.x = 1f + padding;
            wrapped = true;
        }
        else if (viewportPos.x > 1f + padding)
        {
            viewportPos.x = 0f - padding;
            wrapped = true;
        }

        if (viewportPos.y < 0f - padding)
        {
            viewportPos.y = 1f + padding;
            wrapped = true;
        }
        else if (viewportPos.y > 1f + padding)
        {
            viewportPos.y = 0f - padding;
            wrapped = true;
        }

        if (wrapped)
        {
            Vector3 newWorldPos = cam.ViewportToWorldPoint(viewportPos);
            newWorldPos.z = transform.position.z; // keep same z
            transform.position = newWorldPos;
        }
    }
}
