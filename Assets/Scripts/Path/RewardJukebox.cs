using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using Random = System.Random; // fix ambiguity with UnityEngine.Random

namespace ARdomDash
{    
    public enum GameReward
    {
        NONE,
        POINTS,
    }

    public enum RewardMode
    {
        NONE,
        SIMPLE,
    }


    public class RewardJukebox
    {
        private int _counter;
        private RewardMode _mode;

        private readonly Random _random;

        private readonly Queue<int> _pastRewards;
        private const int MAX_PAST_REWARDS = 10;
        
        public RewardJukebox()
        {
            _random = new Random();
            _pastRewards = new Queue<int>();

            _counter = _random.Next(5);
            _mode = RewardMode.NONE;
        }

        public GameReward Next()
        {       
            UpdateRewardMode();
            
            GameReward reward = _mode switch
            {
                RewardMode.NONE => GameReward.NONE,
                RewardMode.SIMPLE => GameReward.POINTS,
                _ => GameReward.NONE,
            };

            switch (_mode)
            {
                case RewardMode.NONE:
                    reward = GameReward.NONE;
                    _pastRewards.Enqueue(0);
                    break;
                
                case RewardMode.SIMPLE:
                    reward = GameReward.POINTS;
                    _pastRewards.Enqueue(1);
                    break;

                default:
                    Debug.LogError($"Unexpected mode: {_mode}");
                    break;
            }

            if (_pastRewards.Count > MAX_PAST_REWARDS)
            {
                _pastRewards.Dequeue();
            }

            var msg = "";
            foreach (var x in _pastRewards)
            {
                msg += $"{x} ";
            }
            Debug.Log(msg);

            return reward;
        }

        private void UpdateRewardMode()
        {
            if (_pastRewards.Count == 0)
            {
                _mode = RewardMode.NONE;
                return;
            }

            // float avg = (float)_pastRewards.Average();

            // if (avg >= 5)
            // {
            //     _mode = RewardMode.NONE;
            //     return;
            // }

            _counter -= 1;
            if (_counter <= 0)
            {
                _counter = _random.Next(5, 10);

                _mode = _random.Next(2) switch
                {
                    0 => RewardMode.NONE,
                    1 => RewardMode.SIMPLE,
                    _ => RewardMode.NONE
                };
            }
        }
    }
}