using System;

namespace TheAdventure.GameObjects;

// tipurile clasice de piese din Tetris
public enum ShapeType { I, J, L, O, S, T, Z }

// clasa care modeleaza o piesa (forma, rotatie, pozitie si culoare)
public class Tetromino
{
    public ShapeType Type { get; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Rotation { get; private set; } // 0, 1, 2, 3

    public (byte R, byte G, byte B) Color { get; }

    // AI-generated
    // definirea matricilor 4x4 pentru structura fiecarei piese si a rotatiilor posibile
    private static readonly int[][,,] ShapeData = new int[][,,]
    {
        // I
        new int[4, 4, 4] {
            { {0,0,0,0}, {1,1,1,1}, {0,0,0,0}, {0,0,0,0} },
            { {0,0,1,0}, {0,0,1,0}, {0,0,1,0}, {0,0,1,0} },
            { {0,0,0,0}, {0,0,0,0}, {1,1,1,1}, {0,0,0,0} },
            { {0,1,0,0}, {0,1,0,0}, {0,1,0,0}, {0,1,0,0} }
        },
        // J
        new int[4, 4, 4] {
            { {1,0,0,0}, {1,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,1,0}, {0,1,0,0}, {0,1,0,0}, {0,0,0,0} },
            { {0,0,0,0}, {1,1,1,0}, {0,0,1,0}, {0,0,0,0} },
            { {0,1,0,0}, {0,1,0,0}, {1,1,0,0}, {0,0,0,0} }
        },
        // L
        new int[4, 4, 4] {
            { {0,0,1,0}, {1,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,0,0}, {0,1,0,0}, {0,1,1,0}, {0,0,0,0} },
            { {0,0,0,0}, {1,1,1,0}, {1,0,0,0}, {0,0,0,0} },
            { {1,1,0,0}, {0,1,0,0}, {0,1,0,0}, {0,0,0,0} }
        },
        // O
        new int[4, 4, 4] {
            { {0,1,1,0}, {0,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,1,0}, {0,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,1,0}, {0,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,1,0}, {0,1,1,0}, {0,0,0,0}, {0,0,0,0} }
        },
        // S
        new int[4, 4, 4] {
            { {0,1,1,0}, {1,1,0,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,0,0}, {0,1,1,0}, {0,0,1,0}, {0,0,0,0} },
            { {0,0,0,0}, {0,1,1,0}, {1,1,0,0}, {0,0,0,0} },
            { {1,0,0,0}, {1,1,0,0}, {0,1,0,0}, {0,0,0,0} }
        },
        // T
        new int[4, 4, 4] {
            { {0,1,0,0}, {1,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,1,0,0}, {0,1,1,0}, {0,1,0,0}, {0,0,0,0} },
            { {0,0,0,0}, {1,1,1,0}, {0,1,0,0}, {0,0,0,0} },
            { {0,1,0,0}, {1,1,0,0}, {0,1,0,0}, {0,0,0,0} }
        },
        // Z
        new int[4, 4, 4] {
            { {1,1,0,0}, {0,1,1,0}, {0,0,0,0}, {0,0,0,0} },
            { {0,0,1,0}, {0,1,1,0}, {0,1,0,0}, {0,0,0,0} },
            { {0,0,0,0}, {1,1,0,0}, {0,1,1,0}, {0,0,0,0} },
            { {0,1,0,0}, {1,1,0,0}, {1,0,0,0}, {0,0,0,0} }
        }
    };
    // end AI-generated

    // piesa distruge blocurile aflate sub ea
    public bool IsDrill { get; set; } = false;
    // piesa ofera de 10x mai mult gold
    public bool IsGolden { get; set; } = false;

    // definirea culorilor clasice pentru fiecare tip de piesa
    private static readonly (byte, byte, byte)[] Colors = new[]
    {
        ( (byte)0, (byte)255, (byte)255 ), // I Cyan
        ( (byte)0, (byte)0, (byte)255 ),   // J Blue
        ( (byte)255, (byte)165, (byte)0 ), // L Orange
        ( (byte)255, (byte)255, (byte)0 ), // O Yellow
        ( (byte)0, (byte)255, (byte)0 ),   // S Green
        ( (byte)128, (byte)0, (byte)128 ), // T Purple
        ( (byte)255, (byte)0, (byte)0 )    // Z Red
    };

    public Tetromino(ShapeType type)
    {
        Type = type;
        Color = Colors[(int)type];
        X = 3;
        Y = -1; // Spawns slightly above
        Rotation = 0;
    }

    // determina culoarea de randare (suprascrie daca e un bloc special tip drill sau aur)
    public (byte R, byte G, byte B) GetRenderColor()
    {
        if (IsGolden) return (255, 215, 0); // Golden
        if (IsDrill) return (255, 50, 50); // Red
        return Color;
    }

    // extrage valoarea din matricea 4x4 pentru a verifica formele si coliziunile
    public int GetCell(int r, int x, int y)
    {
        return ShapeData[(int)Type][r, y, x];
    }

    public void RotateClockwise()
    {
        Rotation = (Rotation + 1) % 4;
    }

    public void RotateCounterClockwise()
    {
        Rotation = (Rotation + 3) % 4;
    }
}
