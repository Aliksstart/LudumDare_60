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
    public float percent;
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
        if (value < minValue + (minValue * percent))
        {
            left.color = LeftEnableColor;
            central.color = CentralDissabledColor;
            right.color = RightDissabledColor;
        }
        else if (value > maxValue - (maxValue * percent))
        {
            right.color = RightEnableColor;
            left.color = LeftDissabledColor;
            central.color = CentralDissabledColor;
        }
        else
        {
            central.color = CentralEnableColor;
            left.color = LeftDissabledColor;
            right.color = RightDissabledColor;
        }
    }
}
