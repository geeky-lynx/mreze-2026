namespace Common;

public class Player
{
    private Position _position;
    private readonly char _figure;
    private readonly string _asciiColor;

    public Player(char figure, string asciiColor, int posX = 0, int posY = 0)
    {
        _position = new Position(posX, posY);
        _figure = figure;
        _asciiColor = asciiColor;
    }

    public Position Pos
    {
        get => _position;
        set => _position = value;
    }

    public char Figure { get => _figure; }

    public string Color { get => _asciiColor; }

    public string Character { get => $"{_asciiColor}{_figure}\x1b[0m"; }
}
