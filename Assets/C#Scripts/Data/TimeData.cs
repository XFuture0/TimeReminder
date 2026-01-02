using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "New TimeData", menuName = "Data/TimeData")]
public class TimeData : ScriptableObject
{
    [Serializable]
    public class Schedule
    {
        public string StartTime;
        public string EndTime;
        public SchetuleTime LastTickTime = new SchetuleTime();
        [TextArea]
        public string Description;
    }
    public List<Schedule> ScheduleList = new List<Schedule>();
}
