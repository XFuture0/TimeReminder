using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class SchetuleTime
{
    public int Year;
    public int Month;
    public int Day;
    public int Hour;
    public int Minute;
    public int Second;
    public void InitTime(string time)
    {
        var YearTimes = time.Split('.');
        Year = int.Parse(YearTimes[0]);
        Month = int.Parse(YearTimes[1]);
        Day = int.Parse(YearTimes[2]);
        var DayTimes = YearTimes[3].Split(':');
        Hour = int.Parse(DayTimes[0]);
        Minute = int.Parse(DayTimes[1]);
        Second = 0;
    }
    public void InitTime(System.DateTime time)
    { 
        Year = time.Year;
        Month = time.Month;
        Day = time.Day;
        Hour = time.Hour;
        Minute = time.Minute;
        Second = time.Second;
    }
    public void InitTime(SchetuleTime time)
    {
        Year = time.Year;
        Month = time.Month;
        Day = time.Day;
        Hour = time.Hour;
        Minute = time.Minute;
        Second = time.Second;
    }
    public string GetStringTimeDistance(SchetuleTime Time2)
    {
        string res = "";
        var SecondDis = Second - Time2.Second;
        var MinuteDis = Minute - Time2.Minute;
        var HourDis = Hour - Time2.Hour;
        var DayDis = Day - Time2.Day;
        var MonthDis = Month - Time2.Month;
        var YearDis = Year - Time2.Year;
        if(SecondDis < 0)
        {
            SecondDis += 60;
            MinuteDis -= 1;
        }
        if(MinuteDis < 0)
        {
            MinuteDis += 60;
            HourDis -= 1;
        }
        if(HourDis < 0)
        {
            HourDis += 24;
            DayDis -= 1;
        }
        if(DayDis < 0)
        {
            DayDis += GetDayFromMouth(Month - 1);
            MonthDis -= 1;
        }
        if(MonthDis < 0)
        {
            MonthDis += 12;
            YearDis -= 1;
        }
        if(YearDis < 0)
        {
            res = "ÒÑ¹ýÆÚ";
        }
        else
        {
            if(YearDis != 0)
            {
                res += YearDis + "y";
            }
            if(MonthDis != 0)
            {
                res += MonthDis + "m";
            }
            res += DayDis + "d";
            res += HourDis + "h";
            res += MinuteDis + "m";
            res += SecondDis + "s";
        }
        return res;
    }
    public SchetuleTime GetSchetuleTimeDistance(SchetuleTime Time2)
    {
        SchetuleTime lasttime = new SchetuleTime();
        var SecondDis = Second - Time2.Second;
        var MinuteDis = Minute - Time2.Minute;
        var HourDis = Hour - Time2.Hour;
        var DayDis = Day - Time2.Day;
        var MonthDis = Month - Time2.Month;
        var YearDis = Year - Time2.Year;
        if (SecondDis < 0)
        {
            SecondDis += 60;
            MinuteDis -= 1;
        }
        if (MinuteDis < 0)
        {
            MinuteDis += 60;
            HourDis -= 1;
        }
        if (HourDis < 0)
        {
            HourDis += 24;
            DayDis -= 1;
        }
        if (DayDis < 0)
        {
            DayDis += GetDayFromMouth(Month - 1);
            MonthDis -= 1;
        }
        if (MonthDis < 0)
        {
            MonthDis += 12;
            YearDis -= 1;
        }
        lasttime.Year = YearDis;
        lasttime.Month = MonthDis;
        lasttime.Day = DayDis;
        lasttime.Hour = HourDis;
        lasttime.Minute = MinuteDis;
        lasttime.Second = SecondDis;
        return lasttime;
    }
    private int GetDayFromMouth(int mouth)
    {
        switch (mouth)
        {
            case 0:
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                return 31;
            case 4:
            case 6:
            case 9:
            case 11:
                return 30;
            case 2:
                if(GetLeapYear(Year) == 1)
                {
                    return 29;
                }
                else
                {
                    return 28;
                }
            default:
                return 0;
        }
    }
    private int GetLeapYear(int year)
    {
        if(year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
        {
            return 1;
        }
        return 0;
    }
}
