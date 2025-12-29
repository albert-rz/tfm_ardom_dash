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

    public enum CellCode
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
        public static char ToChar(this CellCode code)
        {
            return code switch
            {
                CellCode.EMPTY => '-',
                CellCode.STRAIGHT => '#',
                CellCode.TURN_RIGHT => 'R',
                CellCode.TURN_LEFT => 'L',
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

        private CellCode _code;
        public CellCode Code => _code;

        private Direction _direction;
        public Direction Direction => _direction;

        public Cell(int row, int col, CellCode code, Direction direction)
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
        private CellCode[,] _board;
        private Direction _direction;
        private readonly List<Cell> _visibleCells;
        private readonly Random _random;

        public int SIZE { get; }
        public int NUM_VISIBLE { get; }
        public int MIN_STRAIGHT { get; }
        public int BOUND_INNER { get; }
        public int BOUND_WALL { get; }

        public PathGenerator(int size = 13, int numVisible = 7)
        {
            SIZE = size;
            NUM_VISIBLE = numVisible;
            MIN_STRAIGHT = 4;
            BOUND_INNER = 8;
            BOUND_WALL = 4;

            _visibleCells = new List<Cell>();
            _random = new Random();
        }

        public int FirstCellRow => _visibleCells[0].Row;
        public int FirstCellCol => _visibleCells[0].Col;

        public int LastCellRow => _visibleCells[^1].Row;
        public int LastCellCol => _visibleCells[^1].Col;
        public CellCode LastCellCode => _visibleCells[^1].Code;

        public int SecondLastCellRow => _visibleCells[^2].Row;
        public int SecondLastCellCol => _visibleCells[^2].Col;

        public Direction Direction => _direction;

        public List<Cell> VisibleCells => _visibleCells;

        public CellCode[,] Board => _board;

        public void Start()
        {
            _board = new CellCode[SIZE, SIZE];

            for (int r = 0; r < SIZE; r++)
                for (int c = 0; c < SIZE; c++)
                    _board[r, c] = CellCode.EMPTY;

            _direction = Direction.NORTH;
            _visibleCells.Clear();

            int center = SIZE / 2;
            Append(center, center, CellCode.STRAIGHT);
            NewCell();
            NewCell();
            NewCell();
            NewCell();
            NewCell();
            NewCell();

            // Append(5, 6, Code.STRAIGHT);
            // Append(4, 6, Code.TURN_LEFT);
            // Append(4, 5, Code.TURN_LEFT);
            // Append(5, 5, Code.TURN_RIGHT);
            // Append(5, 4, Code.TURN_RIGHT);
            // Append(4, 4, Code.TURN_LEFT);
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

        public Cell Append(int row, int col, CellCode code, bool autopop = true)
        {
            Cell cell = new Cell(row, col, code, _direction);
            _visibleCells.Add(cell);

            _board[row, col] = code;

            UpdateDirection();

            if (autopop && _visibleCells.Count > NUM_VISIBLE)
            {
                var first = _visibleCells[0];
                _board[first.Row, first.Col] = CellCode.EMPTY;
                _visibleCells.RemoveAt(0);
            }

            return cell;
        }

        private Cell AppendInner(int row, int col)
        {
            int minStraight = _random.Next(MIN_STRAIGHT, BOUND_INNER + 1);
            CellCode code = RandomTurn(minStraight);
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
                CellCode code = _random.Next(2) == 0 ? CellCode.TURN_RIGHT : CellCode.TURN_LEFT;
                return Append(row, col, code);
            }

            int minStraight = _random.Next(MIN_STRAIGHT, BOUND_WALL + 1);
            CellCode turn = RandomTurn(minStraight);

            if (turn == CellCode.TURN_LEFT || turn == CellCode.TURN_RIGHT)
            {
                if (CanTurnLeft(row, col))
                    return Append(row, col, CellCode.TURN_LEFT);
                else if (CanTurnRight(row, col))
                    return Append(row, col, CellCode.TURN_RIGHT);
                else
                    throw new Exception("Cannot turn left or right here!");
            }
            else
            {
                return Append(row, col, CellCode.STRAIGHT);
            }
        }

        private Cell AppendCorner(int row, int col)
        {
            Corner corner = CornerType(row, col);
            if (corner == Corner.NONE)
                throw new Exception("This shouldn't have happened!");

            CellCode code = CellCode.STRAIGHT;

            switch (corner)
            {
                case Corner.TOP_LEFT:
                    code = _direction == Direction.NORTH ? CellCode.TURN_RIGHT : CellCode.TURN_LEFT;
                    break;
                case Corner.TOP_RIGHT:
                    code = _direction == Direction.NORTH ? CellCode.TURN_LEFT : CellCode.TURN_RIGHT;
                    break;
                case Corner.BOTTOM_LEFT:
                    code = _direction == Direction.SOUTH ? CellCode.TURN_LEFT : CellCode.TURN_RIGHT;
                    break;
                case Corner.BOTTOM_RIGHT:
                    code = _direction == Direction.SOUTH ? CellCode.TURN_RIGHT : CellCode.TURN_LEFT;
                    break;
            }

            return Append(row, col, code);
        }

        private void UpdateDirection()
        {
            switch (_direction)
            {
                case Direction.NORTH:
                    if (LastCellCode == CellCode.TURN_RIGHT) _direction = Direction.EAST;
                    else if (LastCellCode == CellCode.TURN_LEFT) _direction = Direction.WEST;
                    break;
                case Direction.SOUTH:
                    if (LastCellCode == CellCode.TURN_RIGHT) _direction = Direction.WEST;
                    else if (LastCellCode == CellCode.TURN_LEFT) _direction = Direction.EAST;
                    break;
                case Direction.EAST:
                    if (LastCellCode == CellCode.TURN_RIGHT) _direction = Direction.SOUTH;
                    else if (LastCellCode == CellCode.TURN_LEFT) _direction = Direction.NORTH;
                    break;
                case Direction.WEST:
                    if (LastCellCode == CellCode.TURN_RIGHT) _direction = Direction.NORTH;
                    else if (LastCellCode == CellCode.TURN_LEFT) _direction = Direction.SOUTH;
                    break;
            }
        }

        private bool IsEmpty(int row, int col)
        {
            if (row < 0 || col < 0) return false;
            if (row >= SIZE || col >= SIZE) return false;
            return _board[row, col] == CellCode.EMPTY;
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

        private CellCode RandomTurn(int minStraight = 2)
        {
            try
            {
                int i = 1;
                bool prevsAreStraight = true;

                while (i <= minStraight && prevsAreStraight)
                {
                    prevsAreStraight = _visibleCells[^i].Code == CellCode.STRAIGHT;
                    i++;
                }

                if (prevsAreStraight)
                {
                    int r = _random.Next(3);
                    return r switch
                    {
                        0 => CellCode.TURN_RIGHT,
                        1 => CellCode.TURN_LEFT,
                        _ => CellCode.STRAIGHT
                    };
                }
                else
                {
                    return CellCode.STRAIGHT;
                }
            }
            catch
            {
                return CellCode.STRAIGHT;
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
