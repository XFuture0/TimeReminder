using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReminderPanel : MonoBehaviour
{
    public Button Close;
    public Text Time;
    public Text Title;
    public Text LastTime;
    private bool IsGetTime;
    private SchetuleTime StartScheduleTime;
    private SchetuleTime NowScheduleTime;
    private void Awake()
    {
        Close.onClick.AddListener(OnClose);
    }
    private void Update()
    {
        if (IsGetTime)
        {
            RefreshLastTime();
        }
    }
    public void RefreshText(TimeData.Schedule schedule)
    {
        StartScheduleTime = new SchetuleTime();
        NowScheduleTime = new SchetuleTime();
        Title.text = schedule.Description;
        Time.text = schedule.StartTime + " ¡ª " + schedule.EndTime;
        StartScheduleTime.InitTime(schedule.StartTime);
        NowScheduleTime.InitTime(System.DateTime.Now);
        string NewLastTime = StartScheduleTime.GetStringTimeDistance(NowScheduleTime);
        LastTime.text = NewLastTime;
        IsGetTime = true;
    }
    private void RefreshLastTime()
    {
        NowScheduleTime.InitTime(System.DateTime.Now);
        string NewLastTime = StartScheduleTime.GetStringTimeDistance(NowScheduleTime);
        LastTime.text = NewLastTime;
    }
    private void OnClose()
    {
        Destroy(gameObject);
    }
}
