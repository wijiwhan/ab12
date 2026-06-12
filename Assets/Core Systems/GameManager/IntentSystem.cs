[CreateAssetMenu(menuName = "Enemies/New Enemy")]
public class EnemyData : ScriptableObject
{
    public List<EnemyAction> actionPattern;
    public bool loopPattern = true;
}

[Serializable]
public class EnemyAction
{
    public EnemyActionType type;  // Attack, Block, Buff
    public int value;
    public Sprite intentIcon;
}

public class Enemy : Entity
{
    private int actionIndex = 0;

    public EnemyAction GetNextIntent()
        => enemyData.actionPattern[actionIndex % enemyData.actionPattern.Count];

    public void ExecuteIntent()
    {
        var action = GetNextIntent();
        switch (action.type)
        {
            case EnemyActionType.Attack:
                player.TakeDamage(CalculateAttack(action.value));
                break;
            case EnemyActionType.Block:
                AddBlock(action.value);
                break;
        }
        actionIndex++;
        // 다음 턴 의도를 UI에 미리 표시
        OnIntentChanged?.Invoke(GetNextIntent());
    }
}