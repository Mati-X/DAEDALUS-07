using DAEDALUS07.Core.Grid;

namespace DAEDALUS07.Core.Entities;

public class Entity
{
    public int X { get; set; }
    public int Y { get; set; }
    public string Name { get; }
    public char Glyph { get; set; } 
    public int MaxIntegrity { get; set; } 
    public int Integrity { get; set; }
    public int Size { get; set; } = 1;
    public byte Elevation { get; set; } = 0;
    public bool IsAlive => Integrity > 0;

    public bool TryMove(int dx, int dy, SubnetGrid grid)
    {
        int targetX = X + dx;
        int targetY = Y + dy;

        int currentFeetY = Y + (Size - 1);
        var currentNode = grid[X, currentFeetY];
        int feetY = targetY + (Size - 1);

        for (int cx = 0; cx < Size; cx++)
        {
            int checkX = targetX + cx;
            if (!grid.IsInBounds(checkX, feetY))
                return false;

            var targetNode = grid[checkX, feetY];
            if (!targetNode.IsPassable)
                return false;

            bool isStairsTransition = (targetNode.Type == SubnetNodeType.Stairs) || 
                                      (currentNode.Type == SubnetNodeType.Stairs);

            if (!isStairsTransition && targetNode.Elevation != this.Elevation)
                return false;
        }

        X = targetX;
        Y = targetY;

        var landedNode = grid[targetX, feetY];
        if (landedNode.Type != SubnetNodeType.Stairs)
        {
            Elevation = landedNode.Elevation;
        }

        return true;
    }
    
    public Entity(int x, int y, string name, char glyph = '@', int maxIntegrity = 100, int size = 1) 
    {
        this.X = x;
        this.Y = y;
        Name = name;
        Glyph = glyph;
        MaxIntegrity = maxIntegrity;
        Integrity = maxIntegrity;
        Size = size;
    }
}