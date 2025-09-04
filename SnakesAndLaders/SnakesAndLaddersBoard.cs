namespace SnakesAndLaders
{
    internal class SnakesAndLaddersBoard
    {
        public static List<BoardCell> cells = new List<BoardCell>();
        public static void BoardSetup()
        {

            Queue<BoardCell> holds = new Queue<BoardCell>();
            holds.Enqueue(new BoardCell(2, 38));
            holds.Enqueue(new BoardCell(7, 14));
            holds.Enqueue(new BoardCell(8, 31));
            holds.Enqueue(new BoardCell(15, 26));
            holds.Enqueue(new BoardCell(16, 6));
            holds.Enqueue(new BoardCell(21, 42));
            holds.Enqueue(new BoardCell(28, 84));
            holds.Enqueue(new BoardCell(36, 44));
            holds.Enqueue(new BoardCell(46, 25));
            holds.Enqueue(new BoardCell(49, 11));
            holds.Enqueue(new BoardCell(51, 67));
            holds.Enqueue(new BoardCell(62, 19));
            holds.Enqueue(new BoardCell(64, 60));
            holds.Enqueue(new BoardCell(71, 91));
            holds.Enqueue(new BoardCell(74, 53));
            holds.Enqueue(new BoardCell(78, 98));
            holds.Enqueue(new BoardCell(87, 94));
            holds.Enqueue(new BoardCell(89, 68));
            holds.Enqueue(new BoardCell(92, 88));
            holds.Enqueue(new BoardCell(95, 75));
            holds.Enqueue(new BoardCell(99, 80));
            for(int i = 0; i <= 100; i++)
            {

                try
                {

                    BoardCell g = holds.Peek();
                    if(g.CellNumber == i)
                    {
                        BoardCell h = holds.Dequeue();
                        cells.Add(h);
                    }

                    else
                    {
                        cells.Add(new BoardCell(i, i+1));
                    }
                }
                catch(
                Exception e)
                {
                    cells.Add(new BoardCell(i, i+1));
                }
            }
        }
        public static void playerSetUP()
        {

            //Console.WriteLine();
            //foreach(BoardCell cell in cells)
            //{
            //    Console.WriteLine(cell);
            //}

            Player playerOne = new Player();
            playerOne.CellIndex = 0;
            playerOne.PlayerNumber = 1;
            Player playerTwo = new Player();
            playerTwo.CellIndex = 0;
            playerTwo.PlayerNumber = 2;

            Player activePlayer = new Player();
            activePlayer = playerOne;
            int BoardCount = 100;
            do
            {
                (int, int) playerRoll = activePlayer.RollDice();
                Console.WriteLine();
                Console.WriteLine($"Player {activePlayer.PlayerNumber} Start Cell: {activePlayer.CurrentCell}");
                Console.WriteLine($"Player Rolled: D1:{playerRoll.Item1} D2:{playerRoll.Item2} for = {playerRoll.Item1+ playerRoll.Item2}");

                int rollT = playerRoll.Item1+playerRoll.Item2;

                if((activePlayer.CellIndex + rollT) <= BoardCount)
                {

                    activePlayer.CellIndex += rollT;
                    //Console.WriteLine($"Player Under Index: {playerOne.CellIndex}");
                }
                else
                {
                    //Console.WriteLine($"Player Target: {activePlayer.CellIndex + rollT}");
                    int maxT = activePlayer.CellIndex + rollT -BoardCount;

                    //Console.WriteLine($"Player BounceA: {maxT} BounceT = {BoardCount - maxT}");
                    int tar = BoardCount-maxT;
                    activePlayer.CellIndex = tar;
                }
                activePlayer.CurrentCell = cells[activePlayer.CellIndex];
                //Console.WriteLine($"Player Middle Cell: {activePlayer.CurrentCell}");

                if(activePlayer.CurrentCell.CellJump != (activePlayer.CurrentCell.CellNumber+1))
                {
                    activePlayer.CellIndex =activePlayer.CurrentCell.CellJump;
                    activePlayer.CurrentCell = cells[activePlayer.CurrentCell.CellJump];
                }

                Console.WriteLine($"Player End Cell: {activePlayer.CellIndex}");

                if(playerRoll.Item1 == playerRoll.Item2)
                {
                    Console.WriteLine("Roll Again");
                    //playerOne = activePlayer;

                }
                else
                {
                    //                    Console.WriteLine("Player WOuld Switch");
                    Console.WriteLine();
                    //playerOne = activePlayer;
                    if(activePlayer.PlayerNumber ==1)
                    {
                        playerOne = activePlayer;
                        activePlayer = playerTwo;
                    }
                    else if(activePlayer.PlayerNumber == 2)
                    {
                        playerTwo = activePlayer;
                        activePlayer = playerOne;
                    }
                }
            } while(playerOne.CellIndex != BoardCount);
        }
    }
}
