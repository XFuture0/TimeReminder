using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : SingleTons<TimeManager>
{
    private void Update()
    {
        CanRefresh();
    }
    public bool CanRefresh()
    {
        if((int) Time.time % 5 == 0)
        {
            return true;
        }
        return false;
    }
}
