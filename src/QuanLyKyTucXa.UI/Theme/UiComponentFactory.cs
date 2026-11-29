namespace QuanLyKyTucXa.UI.Theme;

/// <summary>
/// Factory chuẩn hóa các WinForms Control theo DesignTokens & Refactoring UI.
/// Đảm bảo phân cấp hành động (Primary / Secondary / DangerOutline), bảng dữ liệu sạch và Validation 2 lớp.
/// </summary>
public static class UiComponentFactory
{
    public static void ApplyFormDefaults(Form form, string title)
    {
        form.Text = title;
        form.BackColor = DesignTokens.Canvas;
        form.ForeColor = DesignTokens.TextPrimary;
        form.Font = DesignTokens.FontBody;
        form.Padding = new Padding(DesignTokens.Space3);
    }

    // ==================== ACTION HIERARCHY BUTTONS ====================

    public static Button CreatePrimaryButton(string text, int width = 110, int height = DesignTokens.ButtonHeight)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(width, height),
            BackColor = DesignTokens.Primary,
            ForeColor = DesignTokens.TextOnPrimary,
            FlatStyle = FlatStyle.Flat,
            Font = DesignTokens.FontBodyBold,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = DesignTokens.PrimaryHover;
        btn.FlatAppearance.MouseDownBackColor = DesignTokens.PrimaryActive;

        BindDisabledStyle(btn, DesignTokens.Primary, DesignTokens.TextOnPrimary, 0, Color.Transparent);
        return btn;
    }

    public static Button CreateSecondaryButton(string text, int width = 100, int height = DesignTokens.ButtonHeight)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(width, height),
            BackColor = DesignTokens.Surface,
            ForeColor = DesignTokens.TextPrimary,
            FlatStyle = FlatStyle.Flat,
            Font = DesignTokens.FontBody,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = DesignTokens.Border;
        btn.FlatAppearance.MouseOverBackColor = DesignTokens.HoverSurface;
        btn.FlatAppearance.MouseDownBackColor = DesignTokens.BorderSubtle;

        BindDisabledStyle(btn, DesignTokens.Surface, DesignTokens.TextPrimary, 1, DesignTokens.Border);
        return btn;
    }

    public static Button CreateDangerOutlineButton(string text, int width = 100, int height = DesignTokens.ButtonHeight)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(width, height),
            BackColor = DesignTokens.Surface,
            ForeColor = DesignTokens.DangerText,
            FlatStyle = FlatStyle.Flat,
            Font = DesignTokens.FontBodyBold,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = DesignTokens.DangerBorder;
        btn.FlatAppearance.MouseOverBackColor = DesignTokens.DangerSoft;
        btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);

        BindDisabledStyle(btn, DesignTokens.Surface, DesignTokens.DangerText, 1, DesignTokens.DangerBorder);
        return btn;
    }

    private static void BindDisabledStyle(
        Button btn,
        Color enabledBg,
        Color enabledFg,
        int borderSize,
        Color enabledBorder)
    {
        btn.EnabledChanged += (_, _) =>
        {
            if (btn.Enabled)
            {
                btn.BackColor = enabledBg;
                btn.ForeColor = enabledFg;
                btn.FlatAppearance.BorderSize = borderSize;
                btn.FlatAppearance.BorderColor = enabledBorder;
                btn.Cursor = Cursors.Hand;
            }
            else
            {
                btn.BackColor = DesignTokens.DisabledBg;
                btn.ForeColor = DesignTokens.DisabledFg;
                btn.FlatAppearance.BorderSize = borderSize > 0 ? 1 : 0;
                btn.FlatAppearance.BorderColor = DesignTokens.BorderSubtle;
                btn.Cursor = Cursors.Default;
            }
        };
    }

    // ==================== SURFACES, HEADERS & FILTER BARS ====================

    public static Panel CreateCardPanel(Padding? padding = null)
    {
        var panel = new Panel
        {
            BackColor = DesignTokens.Surface,
            Padding = padding ?? new Padding(DesignTokens.Space3),
            BorderStyle = BorderStyle.None
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(DesignTokens.BorderSubtle, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        panel.Resize += (_, _) => panel.Invalidate();
        return panel;
    }

    public static FlowLayoutPanel CreateFilterFlowBar()
    {
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = DesignTokens.Surface,
            Padding = new Padding(DesignTokens.Space3, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2),
            Margin = new Padding(0, 0, 0, DesignTokens.Space2)
        };
        flow.Paint += (_, e) =>
        {
            using var pen = new Pen(DesignTokens.BorderSubtle, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, flow.Width - 1, flow.Height - 1);
        };
        flow.Resize += (_, _) => flow.Invalidate();
        return flow;
    }

    public static Label CreateFilterLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = DesignTokens.TextSecondary,
            Font = DesignTokens.FontBody,
            Margin = new Padding(DesignTokens.Space2, DesignTokens.Space2 + 3, DesignTokens.Space1, DesignTokens.Space2)
        };
    }

    public static Label CreateSectionHeader(string text)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = 32,
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 0, 0, DesignTokens.Space1)
        };
    }

    public static Panel CreateSummaryBanner(
        out Label summaryLabel,
        Color? accentColor = null,
        Color? backgroundColor = null,
        Color? textColor = null)
    {
        var accent = accentColor ?? DesignTokens.Primary;
        var bg = backgroundColor ?? DesignTokens.PrimarySoft;
        var fg = textColor ?? DesignTokens.TextHeading;

        var banner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = bg,
            Padding = new Padding(DesignTokens.Space3, 0, DesignTokens.Space3, 0),
            Margin = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space2)
        };

        var leftAccent = new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = accent
        };

        summaryLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = DesignTokens.FontBodyBold,
            ForeColor = fg,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(DesignTokens.Space2, 0, 0, 0),
            AutoEllipsis = true
        };

        banner.Controls.Add(summaryLabel);
        banner.Controls.Add(leftAccent);
        return banner;
    }

    public static Label CreateEmptyStateOverlay(Control parent, string message)
    {
        var overlay = new Label
        {
            Text = message,
            Dock = DockStyle.Fill,
            BackColor = DesignTokens.Surface,
            ForeColor = DesignTokens.TextSecondary,
            Font = DesignTokens.FontBody,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };
        parent.Controls.Add(overlay);
        overlay.BringToFront();
        return overlay;
    }

    public static void ToggleEmptyState(DataGridView grid, Label emptyOverlay, string? customMessage = null)
    {
        var isEmpty = grid.Rows.Count == 0;
        if (customMessage is not null)
            emptyOverlay.Text = customMessage;
        emptyOverlay.Visible = isEmpty;
        if (isEmpty)
            emptyOverlay.BringToFront();
    }

    // ==================== DATAGRIDVIEW ====================

    public static DataGridView CreateDataGridView(
        DataGridViewAutoSizeColumnsMode autoSizeMode = DataGridViewAutoSizeColumnsMode.DisplayedCells)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = DesignTokens.Surface,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = DesignTokens.BorderSubtle,
            EnableHeadersVisualStyles = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            ScrollBars = ScrollBars.Both,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = DesignTokens.GridHeaderHeight,
            AutoSizeColumnsMode = autoSizeMode
        };

        grid.RowTemplate.Height = DesignTokens.GridRowHeight;

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = DesignTokens.MutedSurface,
            ForeColor = DesignTokens.TextPrimary,
            Font = DesignTokens.FontBodyBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            WrapMode = DataGridViewTriState.False,
            Padding = new Padding(DesignTokens.Space2, 0, DesignTokens.Space2, 0)
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = DesignTokens.Surface,
            ForeColor = DesignTokens.TextPrimary,
            Font = DesignTokens.FontBody,
            SelectionBackColor = DesignTokens.PrimarySelection,
            SelectionForeColor = DesignTokens.TextHeading,
            Padding = new Padding(DesignTokens.Space2, 0, DesignTokens.Space2, 0)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = DesignTokens.Canvas,
            ForeColor = DesignTokens.TextPrimary,
            SelectionBackColor = DesignTokens.PrimarySelection,
            SelectionForeColor = DesignTokens.TextHeading
        };

        return grid;
    }

    public static void ConfigureMoneyColumn(DataGridView grid, string columnName, string headerText)
    {
        if (grid.Columns[columnName] is not DataGridViewColumn col)
            return;

        col.HeaderText = headerText;
        col.DefaultCellStyle.Format = "#,##0";
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    public static void ConfigureNumberColumn(DataGridView grid, string columnName, string headerText, string format = "#,##0")
    {
        if (grid.Columns[columnName] is not DataGridViewColumn col)
            return;

        col.HeaderText = headerText;
        col.DefaultCellStyle.Format = format;
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    public static void ConfigureDateColumn(DataGridView grid, string columnName, string headerText)
    {
        if (grid.Columns[columnName] is not DataGridViewColumn col)
            return;

        col.HeaderText = headerText;
        col.DefaultCellStyle.Format = "dd/MM/yyyy";
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    public static void SetHeaderTexts(DataGridView grid, Dictionary<string, string> headers)
    {
        foreach (var (colName, text) in headers)
        {
            if (grid.Columns[colName] is DataGridViewColumn col)
                col.HeaderText = text;
        }
    }

    // ==================== VALIDATION (ERROR PROVIDER) ====================

    public static ErrorProvider CreateErrorProvider(ContainerControl container)
    {
        return new ErrorProvider(container)
        {
            BlinkStyle = ErrorBlinkStyle.NeverBlink
        };
    }
}
