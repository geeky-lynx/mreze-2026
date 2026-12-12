using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;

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
        public int Rows => _tiles.GetLength(0);
        public int Cols => _tiles.GetLength(1);
        public IReadOnlyList<Position> Spawns => _spawns;
        public Position Exit => _exit;
        public TileType this[int row, int col] => _tiles[row, col];

        private TileType[,] _tiles;
        private List<Position> _spawns = new List<Position>();
        private Position _exit;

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
                    maze.SetTile(row, col, tile);
                }
            }

            return maze;
        }

        /**
         * Set a tile in the maze and update spawns and exit positions.
         */
        private void SetTile(int row, int col, TileType tile)
        {
            _tiles[row, col] = tile;

            switch (tile)
            {
                case TileType.Spawn:
                    _spawns.Add(new Position(row, col));
                    break;
                case TileType.Exit:
                    _exit = new Position(row, col);
                    break;
            }
        }

        /**
         * Check if a position is within the maze bounds and not a wall.
         */
        public bool CanMoveTo(int row, int col)
        {
            return row >= 0 && row < Rows && col >= 0 && col < Cols && _tiles[row, col] != TileType.Wall;
        }

        /**
         * Convert from Maze object to byte array.
         */
        public byte[] ToBytes()
        {
            // Setting first 2 bytes as Rows count and Cols count.
            byte[] data = new byte[2 + Rows * Cols];
            data[0] = (byte)Rows;
            data[1] = (byte)Cols;

            // The rest of the bytes are the tiles.
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    data[2 + row * Cols + col] = (byte)_tiles[row, col];
                }
            }

            return data;
        }

        /**
         * Convert from byte array to Maze object.
         */
        public static Maze FromBytes(byte[] data)
        {
            // First 2 bytes are Rows count and Cols count.
            Maze maze = new Maze(data[0], data[1]);

            // The rest of the bytes are the tiles.
            for (int i = 0; i < maze.Rows * maze.Cols; i++)
            {
                maze.SetTile(i / maze.Cols, i % maze.Cols, (TileType)data[2 + i]);
            }

            return maze;
        }
    }
}
