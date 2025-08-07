using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image cardImage;
    public Toggle selectionToggle;

    private Transform originalParent;
    public Transform OriginalGroupParent { get; private set; }
    private CanvasGroup canvasGroup;
    
    public void Setup(CardInfo cardInfo)
    {
        cardImage.sprite = cardInfo.cardSprite;
    }

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        selectionToggle.onValueChanged.AddListener(OnSelectionToggleChanged);
    }

    private void OnSelectionToggleChanged(bool isOn)
    {
        ToggleSelectionAnimation(isOn);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        OriginalGroupParent = originalParent;
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        if (transform.parent == transform.root)
        {
            transform.SetParent(originalParent);
        }

        transform.localPosition = Vector3.zero;
    }

    public void ToggleSelectionAnimation(bool isSelected)
    {
        float targetY = isSelected ? -30f : 0f;
        transform.DOLocalMoveY(targetY, 0.2f).SetEase(Ease.OutQuad);
    }
}