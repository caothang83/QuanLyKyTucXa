using System.Drawing.Drawing2D;

namespace QuanLyKyTucXa.UI.Theme;

/// <summary>
/// Bộ vẽ biểu đồ GDI+ chuẩn hóa theo DesignTokens: trục Y chia mốc, đường lưới ngang mảnh,
/// nhãn số liệu trên đỉnh cột, hộp Legend và Empty State khi không có dữ liệu.
/// </summary>
public static class ChartRenderer
{
    public static void DrawBarChart(
        Graphics g,
        Rectangle bounds,
        string title,
        IReadOnlyList<(string Label, decimal Value)> data,
        Color barColor,
        string unitLabel = "",
        string valueFormat = "#,##0")
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(DesignTokens.Surface);

        using var titleBrush = new SolidBrush(DesignTokens.TextHeading);
        using var textBrush = new SolidBrush(DesignTokens.TextSecondary);
        using var valueBrush = new SolidBrush(DesignTokens.TextPrimary);
        using var gridPen = new Pen(DesignTokens.BorderSubtle, 1f);
        using var axisPen = new Pen(DesignTokens.Border, 1f);
        using var barBrush = new SolidBrush(barColor);

        var headerText = string.IsNullOrWhiteSpace(unitLabel) ? title : $"{title} ({unitLabel})";
        g.DrawString(headerText, DesignTokens.FontSection, titleBrush, 14, 10);

        if (data is null || data.Count == 0 || data.All(d => d.Value <= 0))
        {
            DrawEmptyState(g, bounds, "Chưa có dữ liệu để hiển thị biểu đồ.");
            return;
        }

        const int left = 72;
        var right = bounds.Width - 20;
        const int top = 44;
        var bottom = bounds.Height - 34;
        if (right <= left + 40 || bottom <= top + 30)
            return;

        var maxVal = CalculateNiceMax(data.Max(d => d.Value));
        DrawGridAndYAxis(g, left, right, top, bottom, maxVal, valueFormat, gridPen, axisPen, textBrush);

        var slotWidth = (float)(right - left) / data.Count;
        var barWidth = Math.Clamp(slotWidth * 0.52f, 14f, 44f);
        var chartHeight = bottom - top;

        for (var i = 0; i < data.Count; i++)
        {
            var item = data[i];
            var ratio = maxVal > 0 ? (float)(item.Value / maxVal) : 0f;
            var barHeight = Math.Max(0f, ratio * chartHeight);
            var x = left + i * slotWidth + (slotWidth - barWidth) / 2f;
            var y = bottom - barHeight;

            if (barHeight > 0.5f)
            {
                g.FillRectangle(barBrush, x, y, barWidth, barHeight);
            }

            // Nhãn số liệu trên đỉnh cột
            if (item.Value > 0)
            {
                var valStr = item.Value.ToString(valueFormat);
                var valSize = g.MeasureString(valStr, DesignTokens.FontCaption);
                g.DrawString(valStr, DesignTokens.FontCaption, valueBrush, x + (barWidth - valSize.Width) / 2f, Math.Max(top - 16, y - 16));
            }

            // Nhãn trục X
            var lblSize = g.MeasureString(item.Label, DesignTokens.FontCaption);
            g.DrawString(item.Label, DesignTokens.FontCaption, textBrush, x + (barWidth - lblSize.Width) / 2f, bottom + 6);
        }
    }

    public static void DrawGroupedBarChart(
        Graphics g,
        Rectangle bounds,
        string title,
        IReadOnlyList<(string Label, decimal Value1, decimal Value2)> data,
        string series1Name,
        Color color1,
        string series2Name,
        Color color2,
        string unitLabel = "",
        string valueFormat = "#,##0")
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(DesignTokens.Surface);

        using var titleBrush = new SolidBrush(DesignTokens.TextHeading);
        using var textBrush = new SolidBrush(DesignTokens.TextSecondary);
        using var gridPen = new Pen(DesignTokens.BorderSubtle, 1f);
        using var axisPen = new Pen(DesignTokens.Border, 1f);
        using var brush1 = new SolidBrush(color1);
        using var brush2 = new SolidBrush(color2);

        var headerText = string.IsNullOrWhiteSpace(unitLabel) ? title : $"{title} ({unitLabel})";
        g.DrawString(headerText, DesignTokens.FontSection, titleBrush, 14, 10);

        // Hộp Legend góc trên phải
        DrawLegend(g, bounds.Width - 16, 12, series1Name, color1, series2Name, color2);

        if (data is null || data.Count == 0 || data.All(d => d.Value1 <= 0 && d.Value2 <= 0))
        {
            DrawEmptyState(g, bounds, "Chưa có dữ liệu đối chiếu trong 6 tháng gần nhất.");
            return;
        }

        const int left = 72;
        var right = bounds.Width - 20;
        const int top = 46;
        var bottom = bounds.Height - 34;
        if (right <= left + 40 || bottom <= top + 30)
            return;

        var rawMax = data.Max(d => Math.Max(d.Value1, d.Value2));
        var maxVal = CalculateNiceMax(rawMax);
        DrawGridAndYAxis(g, left, right, top, bottom, maxVal, valueFormat, gridPen, axisPen, textBrush);

        var slotWidth = (float)(right - left) / data.Count;
        var barWidth = Math.Clamp(slotWidth * 0.28f, 12f, 32f);
        const float gap = 4f;
        var chartHeight = bottom - top;

        for (var i = 0; i < data.Count; i++)
        {
            var item = data[i];
            var h1 = maxVal > 0 ? (float)(item.Value1 / maxVal) * chartHeight : 0f;
            var h2 = maxVal > 0 ? (float)(item.Value2 / maxVal) * chartHeight : 0f;

            var groupWidth = barWidth * 2 + gap;
            var groupX = left + i * slotWidth + (slotWidth - groupWidth) / 2f;

            if (h1 > 0.5f)
                g.FillRectangle(brush1, groupX, bottom - h1, barWidth, h1);
            if (h2 > 0.5f)
                g.FillRectangle(brush2, groupX + barWidth + gap, bottom - h2, barWidth, h2);

            var lblSize = g.MeasureString(item.Label, DesignTokens.FontCaption);
            g.DrawString(item.Label, DesignTokens.FontCaption, textBrush, groupX + (groupWidth - lblSize.Width) / 2f, bottom + 6);
        }
    }

    private static void DrawGridAndYAxis(
        Graphics g,
        int left,
        int right,
        int top,
        int bottom,
        decimal maxVal,
        string valueFormat,
        Pen gridPen,
        Pen axisPen,
        Brush textBrush)
    {
        const int steps = 4;
        var chartHeight = bottom - top;

        for (var s = 0; s <= steps; s++)
        {
            var y = bottom - (chartHeight * s / (float)steps);
            var tickValue = maxVal * s / steps;

            g.DrawLine(s == 0 ? axisPen : gridPen, left, y, right, y);

            var label = tickValue.ToString(valueFormat);
            var size = g.MeasureString(label, DesignTokens.FontCaption);
            g.DrawString(label, DesignTokens.FontCaption, textBrush, left - size.Width - 8, y - size.Height / 2f);
        }

        g.DrawLine(axisPen, left, top, left, bottom);
    }

    private static void DrawLegend(
        Graphics g,
        int rightEdge,
        int topY,
        string name1,
        Color color1,
        string name2,
        Color color2)
    {
        using var textBrush = new SolidBrush(DesignTokens.TextSecondary);
        using var b1 = new SolidBrush(color1);
        using var b2 = new SolidBrush(color2);

        var s2 = g.MeasureString(name2, DesignTokens.FontCaption);
        var s1 = g.MeasureString(name1, DesignTokens.FontCaption);

        var x2Text = rightEdge - s2.Width;
        var x2Box = x2Text - 14;
        var x1Text = x2Box - 14 - s1.Width;
        var x1Box = x1Text - 14;

        g.FillRectangle(b1, x1Box, topY + 2, 10, 10);
        g.DrawString(name1, DesignTokens.FontCaption, textBrush, x1Text, topY);

        g.FillRectangle(b2, x2Box, topY + 2, 10, 10);
        g.DrawString(name2, DesignTokens.FontCaption, textBrush, x2Text, topY);
    }

    private static void DrawEmptyState(Graphics g, Rectangle bounds, string message)
    {
        using var brush = new SolidBrush(DesignTokens.TextSecondary);
        var size = g.MeasureString(message, DesignTokens.FontBody);
        g.DrawString(
            message,
            DesignTokens.FontBody,
            brush,
            (bounds.Width - size.Width) / 2f,
            (bounds.Height - size.Height) / 2f);
    }

    private static decimal CalculateNiceMax(decimal rawMax)
    {
        if (rawMax <= 0)
            return 10m;

        var magnitude = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)rawMax)));
        var normalized = rawMax / magnitude;
        var nice = normalized <= 1.2m ? 1.2m
                 : normalized <= 2m ? 2m
                 : normalized <= 5m ? 5m
                 : 10m;
        return nice * magnitude;
    }
}
