using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class DataManger : SingleTons<DataManger>
{
    private BinaryFormatter formatter;
    public TimeData TimeData_Temp;
    protected override void Awake()
    {
        base.Awake();
        formatter = new BinaryFormatter();
    }
    private void Start()
    {
        LoadData();
    }
    public void SaveData()
    {
        if (!Directory.Exists(Application.persistentDataPath + "/SaveData"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/SaveData");
        }
        var Json = JsonUtility.ToJson(ScheduleManager.Instance.TimeData);
        JsonUtility.FromJsonOverwrite(Json.ToString(), TimeData_Temp);
        if (!File.Exists(Application.persistentDataPath + "/SaveData" + "/TimeData.txt"))
        {
            File.Create(Application.persistentDataPath + "/SaveData" + "/TimeData.txt").Dispose();
        }
        using (FileStream PlayerDataFile = File.Open(Application.persistentDataPath + "/SaveData" + "/TimeData.txt", FileMode.Open))
        {
            Json = JsonUtility.ToJson(TimeData_Temp);
            formatter.Serialize(PlayerDataFile, Json);
            PlayerDataFile.Close();
        }
    }
    public void LoadData()
    {
        if (!Directory.Exists(Application.persistentDataPath + "/SaveData"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/SaveData");
        }
        if (Directory.Exists(Application.persistentDataPath + "/SaveData"))
        {
            if (File.Exists(Application.persistentDataPath + "/SaveData" + "/TimeData.txt"))
            {
                using (FileStream PlayerDataFile = new FileStream(Application.persistentDataPath + "/SaveData" + "/TimeData.txt", FileMode.Open))
                {
                    JsonUtility.FromJsonOverwrite(formatter.Deserialize(PlayerDataFile).ToString(), TimeData_Temp);
                    var Json = JsonUtility.ToJson(TimeData_Temp);
                    JsonUtility.FromJsonOverwrite(Json.ToString(), ScheduleManager.Instance.TimeData);
                    PlayerDataFile.Close();
                }
            }
        }
    }
}
