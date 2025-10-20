var solution = new Solution();

// Test cases
Console.WriteLine($"Probability at (0, 0) after 1 move: {solution.KnightProbability(1, 0, 0):F6}"); // ~0.25
Console.WriteLine($"Probability at (0, 0) after 2 moves: {solution.KnightProbability(2, 0, 0):F6}"); // ~0.0625
Console.WriteLine($"Probability at (3, 3) after 3 moves: {solution.KnightProbability(3, 3, 3):F6}"); // ~0.52 (approx)

public class Solution
{
    private static readonly int[,] Moves = new int[,]
    {
        { -2, -1 }, { -2, 1 }, { -1, -2 }, { -1, 2 },
        { 1, -2 }, { 1, 2 }, { 2, -1 }, { 2, 1 }
    };

    public double KnightProbability(int k, int row, int col)
    {
        if (row < 0 || row >= 8 || col < 0 || col >= 8) return 0.0;

        // DP: dp[moves][row][col] = probability of being on board after 'moves' from (row, col)
        double[,,] dp = new double[k + 1, 8, 8];
        dp[0, row, col] = 1.0; // Initial position

        for (var moves = 1; moves <= k; moves++)
        {
            for (var i = 0; i < 8; i++)
            {
                for (var j = 0; j < 8; j++)
                {
                    var prevProb = dp[moves - 1, i, j];
                    if (prevProb == 0) continue; // Skip if no probability from previous state

                    var validMoves = 0;
                    var nextProbs = new double[8]; // Temporary storage for probabilities

                    for (var m = 0; m < 8; m++)
                    {
                        var nextRow = i + Moves[m, 0];
                        var nextCol = j + Moves[m, 1];
                        if (IsValid(nextRow, nextCol))
                        {
                            validMoves++;
                            nextProbs[m] = prevProb / 8.0; // Store probability for this move
                        }
                    }

                    if (validMoves == 0) continue; // No valid moves, skip

                    for (var m = 0; m < 8; m++)
                    {
                        var nextRow = i + Moves[m, 0];
                        var nextCol = j + Moves[m, 1];
                        if (IsValid(nextRow, nextCol))
                        {
                            dp[moves, nextRow, nextCol] += nextProbs[m]; // Apply stored probability
                        }
                    }
                }
            }
        }

        // Sum probabilities for all positions after k moves
        var probability = 0.0;
        for (var i = 0; i < 8; i++)
        {
            for (var j = 0; j < 8; j++)
            {
                probability += dp[k, i, j];
            }
        }

        return probability;
    }

    private bool IsValid(int row, int col)
    {
        return row >= 0 && row < 8 && col >= 0 && col < 8;
    }
}