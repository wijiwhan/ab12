// CardData.cs
[CreateAssetMenu(menuName = "Cards/New Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    public string description;
    public Sprite artwork;
    public int cost;          // 마나 비용
    public CardType type;     // Attack, Skill, Power
    public List<CardEffectData> effects;
}

[Serializable]
public class CardEffectData
{
    public CardEffectType effectType; // Deal Damage, Block, Draw, etc.
    public int value;
    public int times = 1;
}