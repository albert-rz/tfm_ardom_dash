using UnityEngine;

namespace ARdomDash
{
    public static class Constants
    {
        public const string BUILD_ID = "202512201624";
    }

    public static class Layers
    {
        public static int BARRIER = LayerMask.NameToLayer("Barrier");
        public static int CHARACTER = LayerMask.NameToLayer("Character");
        public static int DIAMOND = LayerMask.NameToLayer("Diamond");
        public static int GROUND = LayerMask.NameToLayer("Ground");
        public static int CHARACTER_BACK_DETECTOR = LayerMask.NameToLayer("CharacterBackDetector");
        public static int POOL_BASE = LayerMask.NameToLayer("PoolBase");
        public static int WALL = LayerMask.NameToLayer("Wall");
        public static int WAYPOINT_STRAIGHT = LayerMask.NameToLayer("WaypointStraight");
        public static int WAYPOINT_TURN_LEFT = LayerMask.NameToLayer("WaypointTurnLeft");
        public static int WAYPOINT_TURN_RIGHT = LayerMask.NameToLayer("WaypointTurnRight");
        
    }
} 
