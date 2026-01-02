using UnityEngine;

namespace ARdomDash
{
    public static class Constants
    {
        public const string BUILD_ID = "20260104082215";
    }

    public static class Layers
    {
        public static int BARRIER = LayerMask.NameToLayer("Barrier");
        public static int DIAMOND = LayerMask.NameToLayer("Diamond");
        public static int GROUND = LayerMask.NameToLayer("Ground");
        public static int OBSTACLE = LayerMask.NameToLayer("Obstacle");
        public static int PLAYER = LayerMask.NameToLayer("Player");
        public static int POOL_BASE = LayerMask.NameToLayer("PoolBase");
        public static int WALL = LayerMask.NameToLayer("Wall");
        public static int WAYPOINT = LayerMask.NameToLayer("Waypoint");
    }

    public static class Tags
    {
        public const string BARRIER = "Barrier";
        public const string BOMB = "Bomb";
        public const string DIAMOND_GREEN = "DiamondGreen";
        public const string DIAMOND_YELLOW = "DiamondYellow";
        public const string HOLE = "Hole";
        public const string OBSTACLE = "Obstacle";
        public const string PLAYER = "Player";
        public const string PLYAER_DETECTOR = "PlayerDetector";
        public const string PLAYER_OBSTACLE_COLLIDER = "PlayerObstacleCollider";
        public const string STRAIGHT_CELL = "StraightCell";
        public const string SWIPER_ROLL = "SwiperRoll";
        public const string TURN_LEFT_CELL = "TurnLeftCell";
        public const string TURN_RIGHT_CELL = "TurnRightCell";
        public const string WAYPOINT_STRAIGHT = "WaypointStraight";
        public const string WAYPOINT_TURN_LEFT = "WaypointTurnLeft";
        public const string WAYPOINT_TURN_RIGHT = "WaypointTurnRight";
    }
} 
