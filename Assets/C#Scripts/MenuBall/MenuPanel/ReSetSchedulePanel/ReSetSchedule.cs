using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReSetSchedule : MonoBehaviour
{
    public Button Close;
    public Button FinishButton;
    public InputField StartTime;
    public InputField EndTime;
    public InputField Desciption;
    private TimeData.Schedule ReSetschedule;
    private void Awake()
    {
        Close.onClick.AddListener(OnClose);
        FinishButton.onClick.AddListener(OnFinish);
    }
    public void OnReSet(TimeData.Schedule schedule)
    {
        ReSetschedule = schedule;
        StartTime.text = ReSetschedule.StartTime;
        EndTime.text = ReSetschedule.EndTime;
        Desciption.text = ReSetschedule.Description;
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
    private void OnFinish()
    {
        TimeData.Schedule schedule = new TimeData.Schedule();
        schedule.StartTime = StartTime.text;
        schedule.EndTime = EndTime.text;
        schedule.Description = Desciption.text;
        if (ScheduleManager.Instance.CheckSchedule(schedule))
        {
            var NowTime = new SchetuleTime();
            NowTime.InitTime(System.DateTime.Now);
            schedule.LastTickTime = NowTime;
            ScheduleManager.Instance.ReSetSchedule(ReSetschedule, schedule);
            UIManager.Instance.CheckSchedulePanel.GetComponent<CheckSchedule>().RefreshContent();
            DataManger.Instance.SaveData();
            gameObject.SetActive(false);
        }
        else
        {
            Instantiate(UIManager.Instance.Tip, UIManager.Instance.ScreenCanvs.transform);
        }
    }
}
