using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScheduleItem : MonoBehaviour
{
    public Text Time;
    public Text Description;
    public Button Delete;
    public Button Reset;
    private TimeData.Schedule Preschedule = new TimeData.Schedule();
    private void Awake()
    {
        Delete.onClick.AddListener(OnDelete);
        Reset.onClick.AddListener(OnReSet);
    }
    public void RefreshText(TimeData.Schedule schedule)
    {
        Preschedule = schedule;
        Time.text = Preschedule.StartTime + " ¡ª " + Preschedule.EndTime;
        Description.text = Preschedule.Description;
    }
    private void OnDelete()
    {
        ScheduleManager.Instance.RemoveSchedule(Preschedule);
        DataManger.Instance.SaveData();
        Destroy(gameObject);
    }
    private void OnReSet()
    {
        UIManager.Instance.ReSetSchedulePanel.SetActive(true);
        UIManager.Instance.ReSetSchedulePanel.GetComponent<ReSetSchedule>().OnReSet(Preschedule);
    }
}
