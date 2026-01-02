using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckSchedule : MonoBehaviour
{
    public Button Close;
    public GameObject ScheduleItem;
    public GameObject ScheduleContent;
    private void Awake()
    {
        Close.onClick.AddListener(OnClose);
    }
    private void OnEnable()
    {
        var height = ScheduleManager.Instance.CheckScheduleCount() * 120;
        ScheduleContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0,height);
        RefreshContent();
    }
    private void OnClose()
    {
        gameObject.SetActive(false);
    }
    public void RefreshContent()
    {
        for(int i = 0;i < ScheduleContent.transform.childCount; i++)
        {
            Destroy(ScheduleContent.transform.GetChild(i).gameObject);
        }
        for(int i = 0;i < ScheduleManager.Instance.CheckScheduleCount(); i++)
        {
            var NewScheduleItem = Instantiate(ScheduleItem, ScheduleContent.transform);
            NewScheduleItem.GetComponent<ScheduleItem>().RefreshText(ScheduleManager.Instance.GetSchedule(i));
        }
    }
}
