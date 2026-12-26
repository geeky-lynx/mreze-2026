using System;
using System.Collections.Generic;
using System.IO;

namespace Common
{
    public enum TileType
    {
        Wall = '#',
        Floor = '.',
        Spawn = 'S',
        Exit = 'E',
    }

    public class Maze
    {
        public int Rows => _tiles.GetLength(0);
        public int Cols => _tiles.GetLength(1);
        public IReadOnlyList<Vector2> Spawns => _spawns;
        public Vector2 Exit => _exit;
        public TileType this[Vector2 position] => _tiles[position.Y, position.X];

        private TileType[,] _tiles;
        private List<Vector2> _spawns = new List<Vector2>();
        private Vector2 _exit;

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
            for (int y = 0; y < maze.Rows; y++)
            {
                if (lines[y].Length != maze.Cols)
                {
                    throw new InvalidDataException($"Row {y} has the wrong length.");
                }

                for (int x = 0; x < maze.Cols; x++)
                {
                    char symbol = lines[y][x];
                    if (!Enum.IsDefined(typeof(TileType), (int)symbol))
                    {
                        throw new InvalidDataException($"Invalid character '{symbol}' in maze file.");
                    }

                    maze.SetTile(new Vector2(x, y), (TileType)symbol);
                }
            }

            return maze;
        }

        /**
         * Set a tile in the maze and update spawns and exit positions.
         */
        private void SetTile(Vector2 position, TileType tile)
        {
            _tiles[position.Y, position.X] = tile;

            switch (tile)
            {
                case TileType.Spawn:
                    _spawns.Add(position);
                    _tiles[position.Y, position.X] = TileType.Floor;
                    break;
                case TileType.Exit:
                    _exit = position;
                    break;
            }
        }

        /**
         * Check if a position is within the maze bounds and not a wall.
         */
        public bool CanMoveTo(Vector2 position)
        {
            return position.X >= 0 && position.X < Cols
                && position.Y >= 0 && position.Y < Rows
                && this[position] != TileType.Wall;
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
                Vector2 position = new Vector2(i % maze.Cols, i / maze.Cols);
                maze.SetTile(position, (TileType)data[2 + i]);
            }

            return maze;
        }
    }
}