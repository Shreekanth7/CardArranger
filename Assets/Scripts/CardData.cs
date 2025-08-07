using System.Collections.Generic;

[System.Serializable]
public class DeckData
{
    public List<string> deck;
}

[System.Serializable]
public class RootData
{
    public DeckData data;
}
