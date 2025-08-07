using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
public class CardManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform contentParent;
    public Button groupButton;
    public GameObject groupPanelPrefab;
    public Transform groupsParent;

    public CardDataSO cardDataSO; // Reference to the ScriptableObject asset

    private List<CardView> allCards = new List<CardView>();
    private List<CardView> selectedCards = new List<CardView>();

    void Start()
    {
        LoadCards();
    }

    void LoadCards()
    {
        if (cardDataSO == null || cardDataSO.cards == null)
        {
            Debug.LogError("CardDataSO asset not assigned or empty.");
            return;
        }
        foreach (var cardInfo in cardDataSO.cards)
        {
            GameObject cardGO = Instantiate(cardPrefab, contentParent);
            var view = cardGO.GetComponent<CardView>();
            view.Setup(cardInfo);
            allCards.Add(view);

            view.selectionToggle.onValueChanged.AddListener((isOn) =>
            {
                if (isOn)
                    selectedCards.Add(view);
                else
                    selectedCards.Remove(view);

                groupButton.gameObject.SetActive(selectedCards.Count > 1);
            });
        }
    }

    public void OnGroupButtonClicked()
    {
        if (selectedCards.Count < 2) return;

        GameObject newGroup = Instantiate(groupPanelPrefab, groupsParent);

        // Copy selectedCards to avoid modifying the collection during iteration
        var cardsToGroup = new List<CardView>(selectedCards);
        foreach (var card in cardsToGroup)
        {
            card.transform.SetParent(newGroup.transform);
            card.selectionToggle.isOn = false;
        }

        selectedCards.Clear();
        groupButton.gameObject.SetActive(false);

        DeleteEmptyGroups(); // Call after grouping
    }

    private void DeleteEmptyGroups()
    {
        // Iterate over all child groups and destroy if empty
        for (int i = groupsParent.childCount - 1; i >= 0; i--)
        {
            Transform group = groupsParent.GetChild(i);
            if (group.childCount == 0)
            {
                Destroy(group.gameObject);
            }
        }
    }
}