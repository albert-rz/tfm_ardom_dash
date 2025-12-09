using System;
using System.Collections.Generic;
using Random = System.Random; // fix ambiguity with UnityEngine.Random
using Debug = UnityEngine.Debug;

namespace ARdomDash
{
    public enum Direction
    {
        UNKNOWN,
        NORTH,
        SOUTH,
        WEST,
        EAST
    }

    public enum Code
    {
        EMPTY,
        STRAIGHT,
        TURN_RIGHT,
        TURN_LEFT
    }

    public enum CellType
    {
        UNKNOWN = 0,
        INNER = 1,
        WALL = 2,
        CORNER = 3
    }

    public enum Corner
    {
        NONE = 0,
        TOP_LEFT = 1,
        TOP_RIGHT = 2,
        BOTTOM_LEFT = 3,
        BOTTOM_RIGHT = 4
    }


    public static class CodesExtensions
    {
        public static char ToChar(this Code code)
        {
            return code switch
            {
                Code.EMPTY => '-',
                Code.STRAIGHT => '#',
                Code.TURN_RIGHT => 'R',
                Code.TURN_LEFT => 'L',
                _ => '?'
            };
        }
    }

    public class Cell
    {
        // Attributes
        private int _row;
        public int Row => _row;

        private int _col;
        public int Col => _col;

        private Code _code;
        public Code Code => _code;

        private Direction _direction;
        public Direction Direction => _direction;

        public Cell(int row, int col, Code code, Direction direction)
        {
            _row = row;
            _col = col;
            _code = code;
            _direction = direction;
        }

        public override string ToString()
        {
            return $"Cell: ({Row},{Col}) {Code} {Direction}";
        }
    }


    public class PathGenerator
    {
        private Code[,] _board;
        private Direction _direction;
        private readonly List<Cell> _visibleCells;
        private readonly Random _random;

        public int SIZE { get; }
        public int NUM_VISIBLE { get; }
        public int MIN_STRAIGHT { get; }
        public int BOUND_INNER { get; }
        public int BOUND_WALL { get; }

        public PathGenerator(int size = 11, int numVisible = 7)
        {
            SIZE = size;
            NUM_VISIBLE = numVisible;
            MIN_STRAIGHT = 2;
            BOUND_INNER = 8;
            BOUND_WALL = 2;

            _visibleCells = new List<Cell>();
            _random = new Random();
        }

        public int FirstCellRow => _visibleCells[0].Row;
        public int FirstCellCol => _visibleCells[0].Col;

        public int LastCellRow => _visibleCells[^1].Row;
        public int LastCellCol => _visibleCells[^1].Col;
        public Code LastCellCode => _visibleCells[^1].Code;

        public int SecondLastCellRow => _visibleCells[^2].Row;
        public int SecondLastCellCol => _visibleCells[^2].Col;

        public Direction Direction => _direction;

        public List<Cell> VisibleCells => _visibleCells;
        // {
        //     get
        //     {
        //         var list = new List<Cell>();
        //         foreach (var (r, c, code, direction) in _visibleCells)
        //             list.Add(new Cell(r, c, code, direction));
        //         return list;
        //     }
        // }

        public Code[,] Board => _board;

        public void Start()
        {
            _board = new Code[SIZE, SIZE];

            for (int r = 0; r < SIZE; r++)
                for (int c = 0; c < SIZE; c++)
                    _board[r, c] = Code.EMPTY;

            _direction = Direction.NORTH;
            _visibleCells.Clear();

            int center = SIZE / 2;
            Append(center, center, Code.STRAIGHT);
            NewCell();
            NewCell();
            NewCell();
            NewCell();
            NewCell();
            NewCell();
        }

        public Cell NewCell()
        {
            int row = LastCellRow;
            int col = LastCellCol;

            switch (_direction)
            {
                case Direction.NORTH: row -= 1; break;
                case Direction.SOUTH: row += 1; break;
                case Direction.EAST:  col += 1; break;
                case Direction.WEST:  col -= 1; break;
            }

            if (!IsEmpty(row, col))
                throw new Exception($"Cell ({row}, {col}) is not empty!");

            Cell cell;

            switch (CellType(row, col))
            {
                case ARdomDash.CellType.INNER:
                    cell = AppendInner(row, col);
                    break;
                case ARdomDash.CellType.WALL:
                    cell = AppendWall(row, col);
                    break;
                case ARdomDash.CellType.CORNER:
                    cell = AppendCorner(row, col);
                    break;
                default:
                    throw new Exception("Unknown cell type!");
            }

            return cell;
        }

        public void Show(bool verbose = false)
        {
            string msg = "Showing path\n";

            if (verbose)
            {
                msg += $"Direction: {_direction}\n";

                var parts = new List<string>();
                foreach (var cell in _visibleCells)
                    parts.Add(CellToString(cell));

                msg += $"Visible cells: {string.Join(" ", parts)}\n";
                msg += $"Max straight inner: {BOUND_INNER}\n";
                msg += $"Max straight wall: {BOUND_WALL}\n";
            }

            var header = new List<string>();
            for (int i = 0; i < SIZE; i++)
                header.Add(i.ToString());

            msg += "\t" + string.Join(" ", header);
            msg += "\n";

            for (int r = 0; r < SIZE; r++)
            {
                var rowParts = new List<string>();
                for (int c = 0; c < SIZE; c++)
                {
                    rowParts.Add(_board[r, c].ToChar().ToString());
                }

                msg += $"{r}\t{string.Join(" ", rowParts)}\n";
            }

            Debug.Log(msg);
        }

        public Cell Append(int row, int col, Code code, bool autopop = true)
        {
            Cell cell = new Cell(row, col, code, _direction);
            Debug.Log(cell.ToString());
            _visibleCells.Add(cell);

            _board[row, col] = code;

            UpdateDirection();

            if (autopop && _visibleCells.Count > NUM_VISIBLE)
            {
                var first = _visibleCells[0];
                _board[first.Row, first.Col] = Code.EMPTY;
                _visibleCells.RemoveAt(0);
            }

            return cell;
        }

        private Cell AppendInner(int row, int col)
        {
            int minStraight = _random.Next(MIN_STRAIGHT, BOUND_INNER + 1);
            Code code = RandomTurn(minStraight);
            return Append(row, col, code);
        }

        private Cell AppendWall(int row, int col)
        {
            bool atHardWall =
                (_direction == Direction.NORTH && row == 0) ||
                (_direction == Direction.SOUTH && row == SIZE - 1) ||
                (_direction == Direction.EAST && col == SIZE - 1) ||
                (_direction == Direction.WEST && col == 0);

            if (atHardWall)
            {
                Code code = _random.Next(2) == 0 ? Code.TURN_RIGHT : Code.TURN_LEFT;
                return Append(row, col, code);
            }

            int minStraight = _random.Next(MIN_STRAIGHT, BOUND_WALL + 1);
            Code turn = RandomTurn(minStraight);

            if (turn == Code.TURN_LEFT || turn == Code.TURN_RIGHT)
            {
                if (CanTurnLeft(row, col))
                    return Append(row, col, Code.TURN_LEFT);
                else if (CanTurnRight(row, col))
                    return Append(row, col, Code.TURN_RIGHT);
                else
                    throw new Exception("Cannot turn left or right here!");
            }
            else
            {
                return Append(row, col, Code.STRAIGHT);
            }
        }

        private Cell AppendCorner(int row, int col)
        {
            Corner corner = CornerType(row, col);
            if (corner == Corner.NONE)
                throw new Exception("This shouldn't have happened!");

            Code code = Code.STRAIGHT;

            switch (corner)
            {
                case Corner.TOP_LEFT:
                    code = _direction == Direction.NORTH ? Code.TURN_RIGHT : Code.TURN_LEFT;
                    break;
                case Corner.TOP_RIGHT:
                    code = _direction == Direction.NORTH ? Code.TURN_LEFT : Code.TURN_RIGHT;
                    break;
                case Corner.BOTTOM_LEFT:
                    code = _direction == Direction.SOUTH ? Code.TURN_LEFT : Code.TURN_RIGHT;
                    break;
                case Corner.BOTTOM_RIGHT:
                    code = _direction == Direction.SOUTH ? Code.TURN_RIGHT : Code.TURN_LEFT;
                    break;
            }

            return Append(row, col, code);
        }

        private void UpdateDirection()
        {
            switch (_direction)
            {
                case Direction.NORTH:
                    if (LastCellCode == Code.TURN_RIGHT) _direction = Direction.EAST;
                    else if (LastCellCode == Code.TURN_LEFT) _direction = Direction.WEST;
                    break;
                case Direction.SOUTH:
                    if (LastCellCode == Code.TURN_RIGHT) _direction = Direction.WEST;
                    else if (LastCellCode == Code.TURN_LEFT) _direction = Direction.EAST;
                    break;
                case Direction.EAST:
                    if (LastCellCode == Code.TURN_RIGHT) _direction = Direction.SOUTH;
                    else if (LastCellCode == Code.TURN_LEFT) _direction = Direction.NORTH;
                    break;
                case Direction.WEST:
                    if (LastCellCode == Code.TURN_RIGHT) _direction = Direction.NORTH;
                    else if (LastCellCode == Code.TURN_LEFT) _direction = Direction.SOUTH;
                    break;
            }
        }

        private bool IsEmpty(int row, int col)
        {
            if (row < 0 || col < 0) return false;
            if (row >= SIZE || col >= SIZE) return false;
            return _board[row, col] == Code.EMPTY;
        }

        private bool IsWall(int row, int col)
        {
            return row == 0 || row == SIZE - 1 || col == 0 || col == SIZE - 1;
        }

        private bool IsCorner(int row, int col)
        {
            return CornerType(row, col) != Corner.NONE;
        }

        private Corner CornerType(int row, int col)
        {
            if (row == 0 && col == 0) return Corner.TOP_LEFT;
            if (row == 0 && col == SIZE - 1) return Corner.TOP_RIGHT;
            if (row == SIZE - 1 && col == 0) return Corner.BOTTOM_LEFT;
            if (row == SIZE - 1 && col == SIZE - 1) return Corner.BOTTOM_RIGHT;
            return Corner.NONE;
        }

        private CellType CellType(int row, int col)
        {
            if (IsCorner(row, col)) return ARdomDash.CellType.CORNER;
            if (IsWall(row, col)) return ARdomDash.CellType.WALL;
            return ARdomDash.CellType.INNER;
        }

        private Code RandomTurn(int minStraight = 2)
        {
            try
            {
                int i = 1;
                bool prevsAreStraight = true;

                while (i <= minStraight && prevsAreStraight)
                {
                    prevsAreStraight = _visibleCells[^i].Code == Code.STRAIGHT;
                    i++;
                }

                if (prevsAreStraight)
                {
                    int r = _random.Next(3);
                    return r switch
                    {
                        0 => Code.TURN_RIGHT,
                        1 => Code.TURN_LEFT,
                        _ => Code.STRAIGHT
                    };
                }
                else
                {
                    return Code.STRAIGHT;
                }
            }
            catch
            {
                return Code.STRAIGHT;
            }
        }

        private bool CanTurnLeft(int row, int col)
        {
            if (col == 0 && _direction == Direction.SOUTH) return true;
            if (col == SIZE - 1 && _direction == Direction.NORTH) return true;
            if (row == 0 && _direction == Direction.WEST) return true;
            if (row == SIZE - 1 && _direction == Direction.EAST) return true;
            return false;
        }

        private bool CanTurnRight(int row, int col)
        {
            if (col == 0 && _direction == Direction.NORTH) return true;
            if (col == SIZE - 1 && _direction == Direction.SOUTH) return true;
            if (row == 0 && _direction == Direction.EAST) return true;
            if (row == SIZE - 1 && _direction == Direction.WEST) return true;
            return false;
        }

        private string CellToString(Cell cell)
        {
            return $"({cell.Row}, {cell.Col}, {cell.Code})";
        }
    }
}
