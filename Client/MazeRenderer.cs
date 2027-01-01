using System;
using Common;

namespace Client
{
    public class MazeRenderer
    {
        private Maze _maze;
        private Player[] _players;

        public MazeRenderer(Maze maze, Player player1, Player player2)
        {
            this._maze = maze;
            _players = [player1, player2];
        }

        public void Render()
        {
            Console.SetCursorPosition(0, 0);

            for (int row = 0; row < _maze.Rows; row++)
            {
                for (int col = 0; col < _maze.Cols; col++)
                {
                    var pos1 = _players[0].Pos;
                    var pos2 = _players[1].Pos;
                    if (pos1.Row == row && pos1.Col == col)
                        Console.Write(_players[0].Character);
                    else if (pos2.Row == row && pos2.Col == col)
                        Console.Write(_players[1].Character);
                    else
                        Console.Write((char)_maze[row, col]);
                }

                Console.WriteLine();
            }
        }
    }
}
