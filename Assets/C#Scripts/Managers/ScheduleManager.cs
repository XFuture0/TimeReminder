using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class ScheduleManager : SingleTons<ScheduleManager>
{
    private bool isRefresh = false;
    public Transform ScreenCanvs;
    public TimeData TimeData;
    public GameObject ReMinder;
    private SchetuleTime StartSchetuleTime;
    private SchetuleTime NowSchetuleTime;
    private SchetuleTime LastSchetuleTime;
    protected override void Awake()
    {
        base.Awake();
        NowSchetuleTime = new SchetuleTime();
        StartSchetuleTime = new SchetuleTime();
    }
    public void AddSchedule(TimeData.Schedule schedule)
    {
        TimeData.ScheduleList.Add(schedule);
    }
    public void RemoveSchedule(TimeData.Schedule schedule)
    {
        TimeData.ScheduleList.Remove(schedule);
    }
    public void ReSetSchedule(TimeData.Schedule oldschedule, TimeData.Schedule newschedule)
    {
        foreach (var schedule in TimeData.ScheduleList)
        {
            if (schedule == oldschedule)
            {
                schedule.StartTime = newschedule.StartTime;
                schedule.EndTime = newschedule.EndTime;
                schedule.Description = newschedule.Description;
                schedule.LastTickTime = newschedule.LastTickTime;
            }
        }
    }
    public void ClearSchedule()
    {
        TimeData.ScheduleList.Clear();
    }
    public int CheckScheduleCount()
    {
        return TimeData.ScheduleList.Count;
    }
    public TimeData.Schedule GetSchedule(int index)
    {
        return TimeData.ScheduleList[index];
    }
    public bool CheckSchedule(TimeData.Schedule schedule)
    {
        string TimePattern = @"\d{4}.\d{1,2}.\d{1,2}.\d{1,2}:\d{1,2}";
        var StartTrue = Regex.Match(schedule.StartTime, TimePattern);
        var EndTrue = Regex.Match(schedule.EndTime, TimePattern);
        return StartTrue.Success && EndTrue.Success;
    }
    private void Update()
    {
        AutoRefreshReMinder();
    }
    private void AutoRefreshReMinder()
    {
        if (TimeManager.Instance.CanRefresh() && !isRefresh)
        {
            var count = 0;
            isRefresh = true;
            StartCoroutine(RefreshScheduleItem());
            NowSchetuleTime.InitTime(System.DateTime.Now);
            foreach (var schedule in TimeData.ScheduleList)
            { 
                StartSchetuleTime.InitTime(schedule.StartTime);
                LastSchetuleTime = StartSchetuleTime.GetSchetuleTimeDistance(NowSchetuleTime);
                var TickTimeDistance = NowSchetuleTime.GetSchetuleTimeDistance(schedule.LastTickTime);
                if(LastSchetuleTime.Year == 0 && LastSchetuleTime.Month == 0 && LastSchetuleTime.Day <= 3 && CanRefreshTickTime(TickTimeDistance))
                {
                    var NewReMinder = Instantiate(ReMinder, ScreenCanvs);
                    NewReMinder.GetComponent<RectTransform>().anchoredPosition = new Vector2(-50, 100 + count * 150);
                    NewReMinder.GetComponent<ReminderPanel>().RefreshText(schedule);
                    schedule.LastTickTime.InitTime(NowSchetuleTime);
                    count++;
                    DataManger.Instance.SaveData();
                }
            }
        }
    }
    private IEnumerator RefreshScheduleItem()
    {
        yield return new WaitForSeconds(2);
        isRefresh = false;
    }
    private bool CanRefreshTickTime(SchetuleTime time)
    {
        if(time.Year > 0 || time.Month > 0 || time.Day > 0 || time.Hour > 0 || time.Minute >= 30)
        {
            return true;
        }
        return false;
    }
}
