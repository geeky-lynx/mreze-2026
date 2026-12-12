using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Common
{
    public enum TileType
    {
        Wall = '#',
        Floor = '.',
        Spawn = 'S',
        Exit = 'E',
    }

    public struct Position
    {
        public int Row { get; }
        public int Col { get; }
        public Position(int row, int col) { Row = row; Col = col; }
    }

    public class Maze
    {
        private readonly TileType[,] _tiles;
        private readonly List<Position> _starts = new List<Position>();

        public int Rows => _tiles.GetLength(0);
        public int Cols => _tiles.GetLength(1);
        public IReadOnlyList<Position> Starts => _starts;
        public Position Exit { get; private set; }

        public TileType this[int row, int col] => _tiles[row, col];

        private Maze(int rows, int cols)
        {
            _tiles = new TileType[rows, cols];
        }

        /**
         * Load a maze from a text file.
         */
        public static Maze Load(string path)
        {
            string fullPath = Path.Combine(AppContext.BaseDirectory, "Assets", path);
            string[] lines = null;
            try
            {
                lines = File.ReadAllLines(fullPath);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading maze from {fullPath}: {ex.Message}");
                return null;
            }

            if (lines.Length == 0)
            {
                throw new InvalidDataException("Maze file is empty.");
            }

            Maze maze = new Maze(lines.Length, lines[0].Length);
            for (int row = 0; row < maze.Rows; row++)
            {
                for (int col = 0; col < maze.Cols; col++)
                {
                    if (lines[row].Length != maze.Cols)
                    {
                        throw new InvalidDataException($"Row {row} has the wrong length.");
                    }

                    char symbol = lines[row][col];
                    if (!Enum.IsDefined(typeof(TileType), (int)symbol))
                    {
                        throw new InvalidDataException($"Invalid character '{symbol}' in maze file.");
                    }

                    TileType tile = (TileType)symbol;
                    maze._tiles[row, col] = tile;

                    switch (tile)
                    {
                        case TileType.Spawn:
                            maze._starts.Add(new Position(row, col));
                            break;
                        case TileType.Exit:
                            maze.Exit = new Position(row, col);
                            break;
                    }
                }
            }

            return maze;
        }

        /**
         * Check if a position is within the maze bounds and not a wall.
         */
        public bool CanMoveTo(int row, int col)
        {
            return row >= 0 && row < Rows && col >= 0 && col < Cols && _tiles[row, col] != TileType.Wall;
        }
    }
}
