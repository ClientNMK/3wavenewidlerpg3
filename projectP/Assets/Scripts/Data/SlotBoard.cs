using System;
using System.Collections.Generic;
using System.Linq;

public class SlotPrize
{
    public EquipPart Part;
    public Rarity Rarity;
    public int[] Cells;
    // 화면에 선으로 그을 줄. 각 줄은 칸 번호가 순서대로 들어 있다.
    public int[][] Lines;
    // 6줄은 1개, 8줄은 2개의 신화를 다른 부위로 더 준다. 7줄은 나올 수 없다.
    public int BonusCount;
    // 여러 번 돌린 결과 중 화면에 보여 줄 판을 고르는 순서. 희귀도가 같으면 주머니가 먼저다.
    public int Score => ((int)Rarity + BonusCount) * 2 + ((int)Part < Define.EquipCount ? 0 : 1);
}

public static class SlotBoard
{
    static readonly int[][] lines =
    {
        new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
        new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
        new[] { 0, 4, 8 }, new[] { 2, 4, 6 }
    };

    // 같은 문양의 완성 줄 수가 희귀도가 되고, 가운데 가로줄에 2개만 맞으면 일반 장비가 된다.
    public static List<SlotPrize> Evaluate(EquipPart[] _board)
    {
        List<SlotPrize> prizes = lines
            .Where(line => line.All(cell => _board[cell] == _board[line[0]]))
            .GroupBy(line => _board[line[0]])
            .Select(group => new SlotPrize
            {
                Part = group.Key,
                Rarity = (Rarity)Math.Min((int)Rarity.Myth, group.Count()),
                Cells = group.SelectMany(line => line).Distinct().ToArray(),
                Lines = group.ToArray(),
                BonusCount = group.Count() >= 8 ? 2 : group.Count() >= 6 ? 1 : 0
            }).ToList();

        var pair = lines[1].GroupBy(cell => _board[cell]).FirstOrDefault(group => group.Count() == 2);
        if (pair != null)
            prizes.Add(new SlotPrize { Part = pair.Key, Rarity = Rarity.Common, Cells = pair.ToArray(), Lines = new[] { pair.ToArray() } });

        return prizes;
    }
}
