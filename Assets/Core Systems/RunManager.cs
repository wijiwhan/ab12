// 씬이 바뀌어도 유지되는 런 데이터
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public List<CardData> deck = new();     // 현재 덱
    public List<RelicData> relics = new(); // 유물
    public int gold;
    public int currentHp, maxHp;
    public int floor;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬 전환 시 유지
        }
        else Destroy(gameObject);
    }

    public void AddCard(CardData card) => deck.Add(card);
    public void RemoveCard(CardData card) => deck.Remove(card);
    public void AddRelic(RelicData relic)
    {
        relics.Add(relic);
        relic.OnObtained();  // 유물 획득 즉시 효과
    }
}