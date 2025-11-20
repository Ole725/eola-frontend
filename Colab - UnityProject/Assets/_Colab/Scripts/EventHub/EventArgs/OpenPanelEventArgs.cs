using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenPanelEventArgs
{
    public PanelID PanelID;
   public  bool CloseOtherPanels;
   public object Parameter;

    public OpenPanelEventArgs(PanelID panelID, object parameter, bool closeOtherPanels )
    {
        PanelID = panelID;
        CloseOtherPanels = closeOtherPanels;
        Parameter = parameter;
    }
}
public class ClosePanelEventArgs
{
    public PanelID PanelID;
    public bool CloseOtherPanels;   
    public ClosePanelEventArgs(PanelID panelID, bool closeOtherPanels)
    {
        PanelID = panelID;
        CloseOtherPanels = closeOtherPanels;
    }
}
