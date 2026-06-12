public class CombatManager : MonoBehaviour
{
    public enum CombatState { PlayerTurn, EnemyTurn, Victory, Defeat }

    public CombatState State { get; private set; }
    public int mana, maxMana = 3;

    void StartPlayerTurn()
    {
        State = CombatState.PlayerTurn;
        mana = maxMana;
        player.OnTurnStart();
        deckManager.DrawCards(5);   // 매 턴 5장 드로우
    }

    public void EndPlayerTurn()
    {
        // 손패 전부 버리기
        deckManager.DiscardHand();
        StartEnemyTurn();
    }

    void StartEnemyTurn()
    {
        State = CombatState.EnemyTurn;
        foreach (var enemy in enemies)
        {
            enemy.OnTurnStart();
            enemy.ExecuteIntent();  // 적 의도 실행
        }
        StartPlayerTurn();
    }
}