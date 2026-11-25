using System.Windows;
using System.Windows.Controls;
using TextBox = System.Windows.Controls.TextBox;
using Button = System.Windows.Controls.Button;
using Control = System.Windows.Controls.Control;
using Orientation = System.Windows.Controls.Orientation;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using Application = System.Windows.Application;

namespace TIMonitor;

/// <summary>
/// Abfrage beim Hinzufuegen eines Zertifikats: Anzeigename und – nur bei .p12/.pfx – das
/// Passwort. Das Passwort wird nur zum einmaligen Lesen benutzt und nicht gespeichert.
/// </summary>
public static class CertificatePrompt
{
    public static (string Label, string? Password)? Ask(Window owner, string suggestedLabel, bool needsPassword)
    {
        string L(string de, string en) => LocalizationService.Pick(de, en);

        var window = new Window
        {
            Title = L("Zertifikat hinzufügen", "Add certificate"),
            Owner = owner,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            SizeToContent = SizeToContent.Height,
            Width = 420,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false
        };
        window.SetResourceReference(Window.BackgroundProperty, "WindowBackground");

        var panel = new StackPanel { Margin = new Thickness(22) };
        TextBlock Label(string text)
        {
            var t = new TextBlock { Text = text, FontSize = 12, Margin = new Thickness(0, 0, 0, 6) };
            t.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            return t;
        }

        panel.Children.Add(Label(L("Name in der Übersicht (z. B. Empfang, PVS-Server)", "Name in the overview (e.g. reception, PMS server)")));
        var name = new TextBox { Text = suggestedLabel, Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 0, 0, 14) };
        panel.Children.Add(name);

        PasswordBox? password = null;
        if (needsPassword)
        {
            panel.Children.Add(Label(L("Passwort der P12-Datei (wird nicht gespeichert)", "Password of the P12 file (not stored)")));
            password = new PasswordBox { Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 0, 0, 14) };
            panel.Children.Add(password);
        }

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 0) };
        var cancel = new Button { Content = L("Abbrechen", "Cancel"), MinWidth = 96, Padding = new Thickness(14, 8, 14, 8), IsCancel = true };
        var ok = new Button { Content = L("Hinzufügen", "Add"), MinWidth = 96, Padding = new Thickness(14, 8, 14, 8), Margin = new Thickness(10, 0, 0, 0), IsDefault = true };
        if (Application.Current.TryFindResource("AccentButtonStyle") is Style accent)
            ok.Style = accent;
        ok.Click += (_, _) => window.DialogResult = true;
        buttons.Children.Add(cancel);
        buttons.Children.Add(ok);
        panel.Children.Add(buttons);

        window.Content = panel;
        window.Loaded += (_, _) => (password as Control ?? name).Focus();
        if (window.ShowDialog() != true)
            return null;
        return (name.Text, password?.Password);
    }
}
