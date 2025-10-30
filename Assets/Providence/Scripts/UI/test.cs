using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class UIRaycastProbe : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current == null) return;
        if (!Mouse.current.rightButton.wasPressedThisFrame &&
            !Mouse.current.leftButton.wasPressedThisFrame) return;

        var ped = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(ped, results);

        Debug.Log("----- UI Raycast results (top->bottom) -----");
        foreach (var r in results)
            Debug.Log($"{r.gameObject.name}  (rt:{r.module})");
    }
}
