using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuPanel : MonoBehaviour
{
    public Button SetSchedule;
    public Button CheckSchedule;
    public Button ExitButton;
    private void Awake()
    {
        SetSchedule.onClick.AddListener(OnSetSchedule);
        CheckSchedule.onClick.AddListener(OnCheckSchedule);
        ExitButton.onClick.AddListener(OnExit);
    }
    private void OnSetSchedule()
    {
        UIManager.Instance.SetSchedulePanel.SetActive(true);
    }
    private void OnCheckSchedule()
    {
        UIManager.Instance.CheckSchedulePanel.SetActive(true);
    }
    private void OnExit()
    {
        Debug.Log("Exit");
        Application.Quit();
    }
}
