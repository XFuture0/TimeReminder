using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDrager : MonoBehaviour, IDragHandler,IBeginDragHandler, IEndDragHandler
{
    public bool IsDrag = false;
    public void OnBeginDrag(PointerEventData eventData)
    {
        IsDrag = true;
        gameObject.transform.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        gameObject.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        gameObject.transform.position = eventData.position;
        IsDrag = false;
    }
}
