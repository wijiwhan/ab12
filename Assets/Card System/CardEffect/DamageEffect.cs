public class BlockEffect : ICardEffect
{
    public void Execute(Entity user, Entity target, int value)
    {
        // target은 보통 자기 자신
        user.AddBlock(value + user.GetStat(StatType.Dexterity));
    }
}