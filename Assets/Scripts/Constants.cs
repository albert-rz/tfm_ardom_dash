using UnityEngine;

namespace ARdomDash
{
    public static class Constants
    {
        public const string BUILD_ID = "202512161100";
    }

    public static class Layers
    {
        public static int GROUND = LayerMask.NameToLayer("Ground");
        public static int CHARACTER_BACK_DETECTOR = LayerMask.NameToLayer("CharacterBackDetector");
        public static int WALL = LayerMask.NameToLayer("Wall");
        public static int WAYPOINT_STRAIGHT = LayerMask.NameToLayer("WaypointStraight");
        
    }
} 
