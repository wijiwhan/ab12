public class Entity : MonoBehaviour
{
    public int maxHp;
    public int currentHp;
    public int block;

    private Dictionary<StatType, int> stats = new();  // Strength, Dex, ...
    private List<StatusEffect> statusEffects = new();

    public void TakeDamage(int amount)
    {
        int absorbed = Mathf.Min(block, amount);
        block -= absorbed;
        int remaining = amount - absorbed;

        currentHp = Mathf.Max(0, currentHp - remaining);
        OnDamaged?.Invoke(remaining);

        if (currentHp <= 0) Die();
    }

    public void AddBlock(int amount)
    {
        block += amount;
        OnBlockChanged?.Invoke(block);
    }

    // 턴 시작마다 블록 초기화, 상태이상 처리
    public void OnTurnStart()
    {
        block = 0;
        foreach (var status in statusEffects)
            status.OnTurnStart(this);
    }

    public event Action<int> OnDamaged;
    public event Action<int> OnBlockChanged;
}