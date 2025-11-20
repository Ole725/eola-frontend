using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIMenuWindow : UIWindow
{
    public int WindowID;
    public string WindowTitle;
    public Sprite WindowIcon;
    [SerializeField] private TextMeshProUGUI WindowTabText;

    protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
    {
        base.OnActivate(previousPanel, parameter);
        WindowTabText.text = "<u>" + WindowTitle + "</u>";
    }
    
    protected override void OnDeactivate()
    {
        base.OnDeactivate();
        WindowTabText.text = "" + WindowTitle;
    }
}
