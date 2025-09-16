using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class ClickandDragRotate : MonoBehaviour
{
    public float rotationSpeed = 1f;

    bool dragging = false;
    float lastMouseX;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {            
            if (IsPointerOverBlockingUI())
            {
                dragging = false;
                return;
            }

            dragging = true;
            lastMouseX = Input.mousePosition.x;
        }

        if (Input.GetMouseButtonUp(0))
            dragging = false;

        if (dragging)
        {
            float dx = Input.mousePosition.x - lastMouseX;
            transform.Rotate(0f, -dx * rotationSpeed, 0f, Space.World);
            lastMouseX = Input.mousePosition.x;
        }
    }

    bool IsPointerOverBlockingUI()
    {
        if (EventSystem.current == null)
            return false;

        var data = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        for (int i = 0; i < results.Count; i++)
        {
            var go = results[i].gameObject;
                    
            var cg = go.GetComponentInParent<CanvasGroup>();
            if (cg != null && cg.blocksRaycasts == false)
                continue;
            
            if (go.GetComponentInParent<Selectable>() != null)
                return true;
          
            if (go.GetComponentInParent<ScrollRect>() != null)
                return true;
        }

        return false;
    }
}

//using UnityEngine;

//public class ClickandDragRotate : MonoBehaviour
//{
//    public float rotationSpeed = 1f; 

//    bool dragging = false;
//    float lastMouseX;

//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            dragging = true;
//            lastMouseX = Input.mousePosition.x;
//        }

//        if (Input.GetMouseButtonUp(0)) 
//        {
//            dragging = false;
//        }

//        if (dragging)
//        {
//            float deltaX = Input.mousePosition.x - lastMouseX;

//            transform.Rotate(0f, -deltaX * rotationSpeed, 0f, Space.World);
//            lastMouseX = Input.mousePosition.x;
//        }
//    }
//}
