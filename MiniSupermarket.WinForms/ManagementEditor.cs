namespace MiniSupermarket.WinForms;

internal sealed class ManagementEditor : UserControl
{
    private readonly FlowLayoutPanel fields = new()
    {
        Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
        AutoScroll = true, Padding = new Padding(16)
    };
    private readonly Button save = new() { Text = "Lưu", AutoSize = true, MinimumSize = new Size(86, 34) };

    internal IButtonControl SaveButton => save;

    internal ManagementEditor(string title)
    {
        Text = title;
        Font = SystemFonts.MessageBoxFont;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Window;
        Controls.Add(fields);
    }

    internal T AddField<T>(string label, T field) where T : Control
    {
        fields.Controls.Add(new Label
        {
            Text = label, AutoSize = true, Margin = new Padding(0, 0, 0, 4)
        });
        field.Width = 360;
        field.Margin = new Padding(0, 0, 0, 12);
        field.AccessibleName = label;
        fields.Controls.Add(field);
        return field;
    }

    internal void ConfigureSave(Func<Task> operation)
    {
        var cancel = new Button { Text = "Bỏ qua", AutoSize = true, MinimumSize = new Size(86, 34) };
        cancel.Click += (_, _) => Form1.CompleteInline(this, false);
        var bar = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        bar.Controls.Add(save);
        bar.Controls.Add(cancel);
        fields.Controls.Add(bar);
        save.Click += async (_, _) =>
        {
            fields.Enabled = false;
            UseWaitCursor = true;
            Form1.SetInlineBusy(this, true);
            try
            {
                await operation();
                Form1.CompleteInline(this, true);
            }
            catch (Exception error)
            {
                Form1.Report(this, error.Message);
            }
            finally
            {
                if (!IsDisposed)
                {
                    fields.Enabled = true;
                    UseWaitCursor = false;
                    Form1.SetInlineBusy(this, false);
                }
            }
        };
    }
}
