using UnityEngine;
using Random = System.Random; // fix ambiguity with UnityEngine.Random

namespace ARdomDash
{
    public enum GameObstacle
    {
        NONE,
        HOLE,
        BOMB,
        BARRIER
    }

    public class ObstacleJukebox
    {
        private Random _random;
        private int _counter;

        public ObstacleJukebox()
        {
            _random = new Random();
            _counter = _random.Next(5, 10);
        }

        public GameObstacle Next()
        {
            if (_counter > 0)
            {
                _counter -= 1;
                return GameObstacle.NONE;
            }

            GameObstacle obstacle = GameObstacle.NONE;

            switch (_random.Next(3))
            {
                case 0:
                    obstacle = GameObstacle.BOMB;
                    break;

                case 1:
                    obstacle = GameObstacle.BARRIER;
                    break;

                case 2:
                    obstacle = GameObstacle.HOLE;
                    break;

                default:
                    Debug.LogError("Unexpected random value for obstacle selection.");
                    break;
            }

            _counter = _random.Next(5, 10);
            return obstacle;
        }
    }
}

