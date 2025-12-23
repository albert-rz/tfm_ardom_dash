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
        SINGLE_POINT_DOWN,
        SINGLE_POINT_UP
    }

    public enum RewardMode
    {
        NONE,
        SIMPLE,
        SHORT,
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

            _counter = _random.Next(5, 10);
            _mode = RewardMode.NONE;
        }

        public GameReward Next()
        {
            // return GameReward.SINGLE_POINT_UP;
            
            if (_counter <= 0)
            {
                UpdateRewardMode();
            }
            
            GameReward reward = GameReward.NONE;
            switch (_mode)
            {
                case RewardMode.NONE:
                    reward = GameReward.NONE;
                    _pastRewards.Enqueue(0);
                    break;
                
                case RewardMode.SIMPLE:
                    reward = GameReward.SINGLE_POINT_DOWN;
                    _pastRewards.Enqueue(1);
                    break;

                case RewardMode.SHORT:
                    reward = GameReward.SINGLE_POINT_UP;
                    _pastRewards.Enqueue(3);
                    break;

                default:
                    Debug.LogError($"Unexpected mode: {_mode}");
                    break;
            }

            if (_pastRewards.Count > MAX_PAST_REWARDS)
            {
                _pastRewards.Dequeue();
            }

            var msg = "RewardJukebox - (";
            foreach (var x in _pastRewards)
            {
                msg += $"{x} ";
            }
            msg += $") {_mode} {reward} {_counter}";

            Debug.Log(msg);

            _counter -= 1;
            return reward;
        }

        private void UpdateRewardMode()
        {
            if (_counter > 0)
            {
                Debug.LogError("This function should only be called when _counter is zero");
                return;
            }

            // If we have alreade give many rewards then don't give rewards
            float avg = (float)_pastRewards.Sum();
            Debug.Log($"RewardJukebox: {avg}");
            if (avg >= 5)
            {
                _mode = RewardMode.NONE;
                _counter = _random.Next(5, 10);
                return;
            }

            switch (_random.Next(3))
            {
                case 1:
                    _mode = RewardMode.SIMPLE;
                    _counter = _random.Next(8, 16);
                    break;

                case 2:
                    _mode = RewardMode.SHORT;
                    _counter = _random.Next(1, 3);
                    break;

                case 0:
                default:
                    _mode = RewardMode.NONE;
                    _counter = 2;
                    break;

            }
        }
    }
}