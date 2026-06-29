using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for ControlExtensions
/// </summary>
public static class ControlExtensions
{
    public static IEnumerable<T> GetAllControlsOfType<T>(this Control parent) where T : Control
    {
        var result = new List<T>();
        foreach (Control control in parent.Controls)
        {
            if (control is T)
            {
                result.Add((T)control);
            }
            if (control.HasControls())
            {
                result.AddRange(control.GetAllControlsOfType<T>());
            }
        }
        return result;
    }

    public static string GetInputText(Control ctr,string str)
    {
        if (ctr is TextBox)
            {
                str = ((TextBox)ctr).Text + ",";
            }
        if (ctr is Label)
            {
                str = ((Label)ctr).Text + ","; 
            }
        if (ctr is DropDownList)
            {
                str = Convert.ToString(((DropDownList)ctr).SelectedValue) + ",";
                if (((DropDownList)ctr).SelectedItem!=null)
                str+=Convert.ToString(((DropDownList)ctr).SelectedItem.Text);
            }
        if (ctr is HiddenField)
            {
                str = ((HiddenField)ctr).Value + ",";
            }
      

        return str;
    }

    public static IEnumerable<Control> GetControlDescendants(this Control parent)
    {
        // Don't force execution of EnsureChildControls
        if (!parent.HasControls()) yield break;

        foreach (Control child in parent.Controls)
        {
            yield return child;
        }
        foreach (Control child in parent.Controls)
        {
            foreach (var descendant in child.GetControlDescendants())
            {
                yield return descendant;
            }
        }
    }
}