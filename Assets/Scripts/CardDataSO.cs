using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardInfo
{
    public string cardCode;
    public Sprite cardSprite;
}

[CreateAssetMenu(fileName = "CardData", menuName = "Card Arrangement/Card Data", order = 1)]
public class CardDataSO : ScriptableObject
{
    public List<CardInfo> cards = new List<CardInfo>();
}
