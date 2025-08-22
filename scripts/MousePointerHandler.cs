using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class MousePointerHandler : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerClickHandler,
    IPointerEnterHandler,
    IPointerExitHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{

    public Action PointerDown;
    public Action PointerUp;

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Pointer Down on " + gameObject.name);
        PointerDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Pointer Up on " + gameObject.name);
        PointerUp?.Invoke();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Pointer Clicked on " + gameObject.name);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Pointer Entered " + gameObject.name);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Pointer Exited " + gameObject.name);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Begin Drag on " + gameObject.name);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Dragging " + gameObject.name);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("End Drag on " + gameObject.name);
    }
}
