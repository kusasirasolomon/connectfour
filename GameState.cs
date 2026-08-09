public class GameState
{
    public enum WinState { None, Player1_Wins, Player2_Wins, Tie }

    private int[,] board = new int[7, 6]; // [col, row], 0 = empty, 1 = P1, 2 = P2
    private int[] colHeights = new int[7];
    public int PlayerTurn { get; private set; } = 1;
    public int CurrentTurn { get; private set; } = 0; // index 0-41 into pieces array
    private int totalMoves = 0;

    public void ResetBoard()
    {
        board = new int[7, 6];
        colHeights = new int[7];
        PlayerTurn = 1;
        CurrentTurn = 0;
        totalMoves = 0;
    }

    public int PlayPiece(byte col)
    {
        if (col < 0 || col > 6)
            throw new ArgumentException("Invalid column.");
        if (colHeights[col] >= 6)
            throw new ArgumentException("Column is full.");

        int row = colHeights[col];
        board[col, row] = PlayerTurn;
        colHeights[col]++;
        CurrentTurn = totalMoves;
        totalMoves++;

        PlayerTurn = PlayerTurn == 1 ? 2 : 1;

        return row;
    }

    public WinState CheckForWin()
    {
        for (int c = 0; c < 7; c++)
            for (int r = 0; r < 6; r++)
            {
                int p = board[c, r];
                if (p == 0) continue;

                if (CheckDirection(c, r, 1, 0, p) || CheckDirection(c, r, 0, 1, p) ||
                    CheckDirection(c, r, 1, 1, p) || CheckDirection(c, r, 1, -1, p))
                {
                    return p == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }

        if (totalMoves >= 42) return WinState.Tie;
        return WinState.None;
    }

    private bool CheckDirection(int col, int row, int dCol, int dRow, int player)
    {
        int count = 0;
        for (int i = 0; i < 4; i++)
        {
            int c = col + dCol * i;
            int r = row + dRow * i;
            if (c < 0 || c > 6 || r < 0 || r > 5) return false;
            if (board[c, r] != player) return false;
            count++;
        }
        return count == 4;
    }
}