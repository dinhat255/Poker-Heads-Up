using System.Collections.Generic;
using System.Linq;
using models;

namespace service
{

    public class HandEvaluatorService
    {

        public (long score, string name, List<Card> bestCards) EvaluateDetailed(List<Card> cards)
        {
            var allCombos = Get5CardCombos(cards);

            long bestScore = -1;
            string bestName = "";
            List<Card> bestHand = null;

            foreach (var combo in allCombos)
            {
                var result = Evaluate5Cards(combo);

                if (result.score > bestScore)
                {
                    bestScore = result.score;
                    bestName = result.name;
                    bestHand = combo;
                }
            }

            return (bestScore, bestName, bestHand);
        }

        private (long score, string name) Evaluate5Cards(List<Card> cards)
        {

            List<int> ranks = cards.Select(c => (int)c.Rank).OrderByDescending(r => r).ToList();

            List<Suit> suits = cards.Select(c => c.Suit).ToList();

            bool isFlush = suits.All(s => s == suits[0]);

            bool isStraight = IsStraight(ranks, out int straightHigh);

            var groups = cards.GroupBy(c => (int)c.Rank)
                .Select(g => new { Rank = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ThenByDescending(g => g.Rank)
                .ToList();

            List<int> orderedRanks = new();

            foreach (var g in groups)
                for (int i = 0; i < g.Count; i++)
                    orderedRanks.Add(g.Rank);

            if (isFlush && isStraight && straightHigh == 14)
                return (EncodeScore(9, new List<int> { 14 }), "Royal Flush");

            if (isFlush && isStraight)
                return (EncodeScore(8, new List<int> { straightHigh }), "Straight Flush");

            if (groups[0].Count == 4)
                return (EncodeScore(7, orderedRanks), "Four of a Kind");

            if (groups[0].Count == 3 && groups[1].Count == 2)
                return (EncodeScore(6, orderedRanks), "Full House");

            if (isFlush)
                return (EncodeScore(5, ranks), "Flush");

            if (isStraight)
                return (EncodeScore(4, new List<int> { straightHigh }), "Straight");

            if (groups[0].Count == 3)
                return (EncodeScore(3, orderedRanks), "Three of a Kind");

            if (groups[0].Count == 2 && groups[1].Count == 2)
                return (EncodeScore(2, orderedRanks), "Two Pair");

            if (groups[0].Count == 2)
                return (EncodeScore(1, orderedRanks), "One Pair");

            return (EncodeScore(0, ranks), "High Card");
        }

        private bool IsStraight(List<int> ranks, out int highCard)
        {
            var distinct = ranks.Distinct().OrderByDescending(r => r).ToList();

            for (int i = 0; i <= distinct.Count - 5; i++)
            {
                if (distinct[i] - distinct[i + 4] == 4)
                {
                    highCard = distinct[i];
                    return true;
                }
            }

            if (distinct.Contains(14) &&
                distinct.Contains(2) &&
                distinct.Contains(3) &&
                distinct.Contains(4) &&
                distinct.Contains(5))
            {
                highCard = 5;
                return true;
            }

            highCard = 0;
            return false;
        }

        private List<List<Card>> Get5CardCombos(List<Card> cards)
        {
            var result = new List<List<Card>>();

            int n = cards.Count;

            for (int a = 0; a < n - 4; a++)
            for (int b = a + 1; b < n - 3; b++)
            for (int c = b + 1; c < n - 2; c++)
            for (int d = c + 1; d < n - 1; d++)
            for (int e = d + 1; e < n; e++)
            {
                result.Add(new List<Card>
                {
                    cards[a],
                    cards[b],
                    cards[c],
                    cards[d],
                    cards[e]
                });
            }

            return result;
        }

        private long EncodeScore(int handRank, List<int> ranks)
        {
            long score = handRank;

            foreach (var r in ranks)
            {
                score = score * 100 + r;
            }

            return score;
        }
    }
}
