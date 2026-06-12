public class MapGenerator : MonoBehaviour
{
    [Header("맵 설정")]
    public int floors = 15;
    public int width = 7;
    // 노드 타입별 등장 확률
    public float fightChance = 0.45f;
    public float eliteChance = 0.08f;
    public float eventChance = 0.22f;
    public float shopChance = 0.05f;
    // 나머지는 Rest Site

    public MapNode[,] GenerateMap()
    {
        var nodes = new MapNode[floors, width];

        for (int floor = 0; floor < floors; floor++)
        {
            // 층마다 2~3개 노드 활성화
            int nodeCount = Random.Range(2, 4);
            var positions = GetRandomPositions(width, nodeCount);

            foreach (int pos in positions)
            {
                nodes[floor, pos] = new MapNode
                {
                    type = DetermineNodeType(floor),
                    floor = floor,
                    column = pos
                };
            }
        }

        ConnectNodes(nodes); // 연결선 생성
        return nodes;
    }

    NodeType DetermineNodeType(int floor)
    {
        // 보스 층, 상점 층은 고정
        if (floor == floors - 1) return NodeType.Boss;
        if (floor == floors / 2) return NodeType.Shop;

        float roll = Random.value;
        if (roll < fightChance) return NodeType.Fight;
        else if (roll < fightChance + eliteChance) return NodeType.Elite;
        else if (roll < fightChance + eliteChance + eventChance) return NodeType.Event;
        else if (roll < fightChance + eliteChance + eventChance + shopChance) return NodeType.Shop;
        else return NodeType.Rest;
    }
}