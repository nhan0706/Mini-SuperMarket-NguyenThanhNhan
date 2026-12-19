#nullable enable
namespace MiniSupermarket.WinForms;

internal sealed class ManagementEditor : UserControl
{
    private readonly RoundedCard card = new()
    {
        Width = 460,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(28, 24, 28, 24),
        CornerRadius = 14
    };

    private readonly FlowLayoutPanel fields = new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Margin = Padding.Empty
    };

    private readonly Button save = new() { Text = "Lưu thay đổi", AutoSize = true };

    internal IButtonControl SaveButton => save;

    internal ManagementEditor(string title)
    {
        Text = title;
        Font = UiTheme.FontBody();
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = UiTheme.CanvasBg;
        AutoScroll = true;
        Padding = new Padding(24);

        var heading = new Label
        {
            Text = title,
            AutoSize = true,
            Font = UiTheme.FontDisplay(15F, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            Margin = new Padding(0, 0, 0, 16)
        };
        fields.Controls.Add(heading);
        card.Controls.Add(fields);
        Controls.Add(card);

        UiTheme.StyleButton(save, ButtonVariant.Primary);
        save.MinimumSize = new Size(124, 38);

        Resize += (_, _) => PositionCard();
        Load += (_, _) => PositionCard();
    }

    private void PositionCard()
    {
        int x = Math.Max(24, (ClientSize.Width - card.Width) / 2);
        card.Location = new Point(x, 24);
    }

    internal T AddField<T>(string label, T field) where T : Control
    {
        var lbl = new Label
        {
            Text = label,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 5)
        };
        UiTheme.StyleFieldLabel(lbl);
        fields.Controls.Add(lbl);

        field.Width = 400;
        field.Margin = new Padding(0, 0, 0, 14);
        field.AccessibleName = label;

        switch (field)
        {
            case TextBox tb:
                UiTheme.StyleTextBox(tb);
                break;
            case ComboBox cb:
                UiTheme.StyleComboBox(cb);
                break;
            case NumericUpDown nud:
                UiTheme.StyleNumeric(nud);
                break;
        }

        fields.Controls.Add(field);
        return field;
    }

    internal void ConfigureSave(Func<Task> operation)
    {
        var cancel = new Button { Text = "Bỏ qua", AutoSize = true };
        UiTheme.StyleButton(cancel, ButtonVariant.Ghost);
        cancel.MinimumSize = new Size(96, 38);
        cancel.Margin = new Padding(8, 0, 0, 0);
        cancel.Click += (_, _) => FormMainShell.CompleteInline(this, false);

        var bar = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 8, 0, 0)
        };
        bar.Controls.Add(save);
        bar.Controls.Add(cancel);
        fields.Controls.Add(bar);

        save.Click += async (_, _) =>
        {
            fields.Enabled = false;
            UseWaitCursor = true;
            FormMainShell.SetInlineBusy(this, true);
            try
            {
                await operation();
                FormMainShell.CompleteInline(this, true);
            }
            catch (Exception error)
            {
                FormMainShell.Report(this, error.Message, FeedbackKind.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    fields.Enabled = true;
                    UseWaitCursor = false;
                    FormMainShell.SetInlineBusy(this, false);
                }
            }
        };
    }
}
