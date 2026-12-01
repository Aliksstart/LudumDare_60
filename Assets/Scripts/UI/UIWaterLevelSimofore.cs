using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UI;

public class UIWaterLevelSimofore : MonoBehaviour
{
    [SerializeField]
    Image left;
    [SerializeField]
    Image central;
    [SerializeField]
    Image right;
    [SerializeField]
    Color32 LeftEnableColor;
    [SerializeField]
    Color32 CentralEnableColor;
    [SerializeField]
    Color32 RightEnableColor;
    [SerializeField]
    UIValueFloatConnected view;
    [SerializeField]
    private AudioPlayer audio;

    [SerializeField]
    public float enabledMaxAlarm;
    [SerializeField]
    public float enabledMinAlarm;
    public float minValue { get; set; }
    public float maxValue
    {
        get
        {
            return view.maxValue;
        }
        set
        {
            view.maxValue = value;
        }
    }
    public float value {
        get 
        {
            return view.value;
        }
        set
        {
            view.value = value;
        }
    }

    private Color32 LeftDissabledColor;
    private Color32 CentralDissabledColor;
    private Color32 RightDissabledColor;
    private void Start()
    {
        LeftDissabledColor = left.color;
        CentralDissabledColor = central.color;
        RightDissabledColor = right.color;
    }
    private void Update()
    {
        if (value < enabledMinAlarm)
        {
            left.color = LeftEnableColor;
            central.color = CentralDissabledColor;
            right.color = RightDissabledColor;
            audio.OneShot("headweather_low");
        }
        else if (value > enabledMaxAlarm)
        {
            right.color = RightEnableColor;
            left.color = LeftDissabledColor;
            central.color = CentralDissabledColor;
            audio.OneShot("headweather_hight");
        }
        else
        {
            central.color = CentralEnableColor;
            left.color = LeftDissabledColor;
            right.color = RightDissabledColor;
        }
    }
}
