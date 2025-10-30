using UnityEngine;
using UnityEngine.UI;

public class LinkLine : MonoBehaviour
{
    public DraggableCard from;
    public DraggableCard to;

    private RectTransform rect;
    private Image img;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        img = GetComponent<Image>();
    }

    public void Bind(DraggableCard a, DraggableCard b)
    {
        from = a;
        to = b;
        Update();
    }

    void LateUpdate()
    {
        Update();
    }

    void Update()
    {
        if (!from || !to) { img.enabled = false; return; }
        img.enabled = true;

        Vector3 a = from.transform.position;
        Vector3 b = to.transform.position;
        Vector3 mid = (a + b) / 2f;

        rect.position = mid;

        Vector3 dir = b - a;
        float dist = dir.magnitude;
        rect.sizeDelta = new Vector2(dist, 4f);         // 4 px толщина
        rect.rotation = Quaternion.FromToRotation(Vector3.right, dir);
    }
}
