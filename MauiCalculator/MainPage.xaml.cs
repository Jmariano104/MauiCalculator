using System;
using Microsoft.Maui.Controls;

namespace MauiCalculator;

public partial class MainPage : ContentPage
{
    private string currentInput = "";

    public MainPage()
    {
        InitializeComponent();
    }
    private void OnNumber(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (Display.Text == "0" && button.Text != ".")
            Display.Text = "";
        Display.Text += button.Text;
        currentInput = Display.Text;
    }
    private void OnOperator(object sender, EventArgs e)
    {
        var button = (Button)sender;
        string lastChar = Display.Text.Length > 0 ? Display.Text[^1].ToString() : "";
        if ("+-*/%".Contains(lastChar))
            return;

        Display.Text += button.Text;
        currentInput = Display.Text;
    }
    private void OnDot(object sender, EventArgs e)
    {
        string[] parts = Display.Text.Split(new char[] { '+', '-', '*', '/', '%' });
        string lastPart = parts[^1];

        if (!lastPart.Contains("."))
        {
            Display.Text += ".";
            currentInput = Display.Text;
        }
    }
    private void OnEqual(object sender, EventArgs e)
    {
        try
        {
            if (currentInput.Contains("/0"))
            {
                Display.Text = "Error: División entre 0";
                return;
            }

            var result = new System.Data.DataTable().Compute(currentInput, null);
            Display.Text = result.ToString();
            currentInput = Display.Text;
        }
        catch
        {
            Display.Text = "Error";
        }
    }
    private void OnClearAll(object sender, EventArgs e)
    {
        Display.Text = "0";
        currentInput = "";
    }
    private void OnBackspace(object sender, EventArgs e)
    {
        if (Display.Text.Length > 1)
            Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
        else
            Display.Text = "0";

        currentInput = Display.Text;

    }
}



