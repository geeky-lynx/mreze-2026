using Common;
using System;

namespace Server
{
    public class ExploredMap
    {
        private const int REVEAL_RADIUS = 2;
        private Maze _maze;
        private char[][] _tiles;

        public ExploredMap(Maze maze)
        {
            this._maze = maze;
            this._tiles = new char[maze.Rows][];

            for (int i = 0; i < maze.Rows; i++)
            {
                this._tiles[i] = new char[maze.Cols];
                Array.Fill(_tiles[i], '?');
            }
        }

        public void Discover(Player player)
        {
            // Since (0,0) is to left corner:
            // for Y axis -1 is Up, 1 is Down
            int discoverX, discoverY;
            switch (player.FacingDirection)
            {
                case Direction.Up:
                    discoverX = 0;
                    discoverY = -1;
                    break;
                case Direction.Down:
                    discoverX = 0;
                    discoverY = 1;
                    break;
                case Direction.Right:
                    discoverX = 1;
                    discoverY = 0;
                    break;
                default:
                    discoverX = -1;
                    discoverY = 0;
                    break;
            }

            foreach ((int stepX, int stepY) in new[] { (discoverX, discoverY), (discoverY, -discoverX), (-discoverY, discoverX) })
            {
                for (int i = 0; i <= REVEAL_RADIUS; i++)
                {
                    if (!RevealTile(player.Position.X + stepX * i, player.Position.Y + stepY * i)) break;
                }
            }
        }
        
        private bool RevealTile(int x, int y)
        {
            if (x < 0 || y < 0 || x >= _maze.Cols || y >= _maze.Rows) return false;

            TileType tile = _maze[new Vector2(x, y)];
            _tiles[y][x] = (char)tile;

            return tile != TileType.Wall; // Stop when we hit a wall
        }

        public string[] ToRows()
        {
            string[] rows = new string[_tiles.Length];
            for (int y = 0; y < _tiles.Length; y++)
            {
                rows[y] = new string(_tiles[y]);
            }

            return rows;
        }
    }
}
