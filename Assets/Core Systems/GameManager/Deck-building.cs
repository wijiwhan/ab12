public class DeckManager : MonoBehaviour
{
    private List<CardData> drawPile = new();
    private List<CardData> hand = new();
    private List<CardData> discardPile = new();

    public void DrawCards(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (drawPile.Count == 0)
                ShuffleDiscardIntoDraw();

            if (drawPile.Count == 0) break; // 카드 없으면 종료

            var card = drawPile[0];
            drawPile.RemoveAt(0);
            hand.Add(card);
            OnCardDrawn?.Invoke(card);
        }
    }

    public void PlayCard(CardData card, Entity target)
    {
        if (!hand.Contains(card)) return;

        hand.Remove(card);

        // 효과 실행
        foreach (var effectData in card.effects)
        {
            var effect = EffectFactory.Create(effectData.effectType);
            for (int i = 0; i < effectData.times; i++)
                effect.Execute(player, target, effectData.value);
        }

        discardPile.Add(card);
    }

    private void ShuffleDiscardIntoDraw()
    {
        drawPile.AddRange(discardPile);
        discardPile.Clear();
        drawPile = drawPile.OrderBy(_ => Random.value).ToList(); // 셔플
    }

    public event Action<CardData> OnCardDrawn;
}