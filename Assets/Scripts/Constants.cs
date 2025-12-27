using UnityEngine;

namespace ARdomDash
{
    public static class Constants
    {
        public const string BUILD_ID = "202512280630";
    }

    public static class Layers
    {
        public static int BARRIER = LayerMask.NameToLayer("Barrier");
        public static int PLAYER = LayerMask.NameToLayer("Player");
        public static int DIAMOND = LayerMask.NameToLayer("Diamond");
        public static int GROUND = LayerMask.NameToLayer("Ground");
        public static int CHARACTER_BACK_DETECTOR = LayerMask.NameToLayer("CharacterBackDetector");
        public static int POOL_BASE = LayerMask.NameToLayer("PoolBase");
        public static int WALL = LayerMask.NameToLayer("Wall");
        public static int WAYPOINT = LayerMask.NameToLayer("Waypoint");
    }

    public static class Tags
    {
        public const string DIAMOND_GREEN = "DiamondGreen";
        public const string DIAMOND_YELLOW = "DiamondYellow";
        public const string HOLE = "Hole";
        public const string OBSTACLE = "Obstacle";
        public const string PLAYER = "Player";
        public const string BOMB = "Bomb";
        public const string WAYPOINT_STRAIGHT = "WaypointStraight";
        public const string WAYPOINT_TURN_LEFT = "WaypointTurnLeft";
        public const string WAYPOINT_TURN_RIGHT = "WaypointTurnRight";
    }
} 
