using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
public class DropZone : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        if (dropped != null && dropped.GetComponent<CardView>() != null)
        {
            var cardView = dropped.GetComponent<CardView>();
            Transform oldGroup = cardView.OriginalGroupParent;
            dropped.transform.SetParent(transform);
            dropped.transform.localScale = Vector3.one;
            var layoutGroup = GetComponent<UnityEngine.UI.LayoutGroup>();
            if (layoutGroup == null)
            {
                dropped.transform.localPosition = Vector3.zero;
                var cardRectTransform2 = dropped.transform as RectTransform;
                if (cardRectTransform2 != null)
                    cardRectTransform2.anchoredPosition = Vector2.zero;
            }
            else
            {
                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
            }
            var canvasGroup = dropped.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
                canvasGroup.blocksRaycasts = true;
            if (oldGroup != null && oldGroup != transform)
            {
                StartCoroutine(DeleteGroupIfEmptyNextFrame(oldGroup));
            }
        }
    }

    private IEnumerator DeleteGroupIfEmptyNextFrame(Transform group)
    {
        yield return new WaitForEndOfFrame();
        if (group.childCount == 0)
        {
            Destroy(group.gameObject);
        }
    }
}