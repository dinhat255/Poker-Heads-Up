# Poker Heads-Up (3D)

3D Texas Hold'em heads-up game in Unity (URP), 1v1 between Player and AI.

## Play & Demo

[https://dinhat255.itch.io/poker-heads-up](https://dinhat255.itch.io/poker-heads-up)

## Key features

- Turn flow: Pre-Flop, Flop, Turn, River, Showdown
- Betting system: call, raise, fold; pot and chips tracking
- 5/7-card hand evaluation with rank and kicker comparison
- Card and UI animations using DOTween

## Rules

- Each player gets 2 hole cards; 5 community cards are dealt across Pre-Flop, Flop, Turn, and River.
- You build the best 5-card hand from your 7 cards; higher rank wins, ties use kickers.
- Actions: call, raise, or fold; folding gives the pot to the opponent.
- Each turn has a timer; if it expires, you auto-fold.
- Win conditions:
  - Opponent folds -> you win the pot.
  - Showdown -> higher hand rank wins; if same rank, compare kickers from highest to lowest.
  - Exact tie -> split the pot.
- Hand ranks (high to low):
  - Royal Flush: 10-J-Q-K-A, same suit.
  - Straight Flush: five in a row, same suit.
  - Four of a Kind: four cards of the same rank.
  - Full House: three of a kind + one pair.
  - Flush: five cards, same suit.
  - Straight: five in a row (A can be low in A-2-3-4-5).
  - Three of a Kind: three cards of the same rank.
  - Two Pair: two different pairs.
  - One Pair: one pair.
  - High Card: none of the above.
