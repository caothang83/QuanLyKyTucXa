namespace QuanLyKyTucXa.UI.Theme;

/// <summary>
/// Hệ thống Design Token dùng chung (3 tầng: Primitive -> Semantic -> Component)
/// chuẩn hóa theo phong cách Data-Dense Dashboard cho toàn bộ phân hệ TV1 & TV2.
/// </summary>
public static class DesignTokens
{
    // ==================== 1. COLOR TOKENS ====================
    // Primary ramp (Blue-800 / 700 / 900 / 50)
    public static readonly Color Primary = Color.FromArgb(30, 64, 175);         // #1E40AF
    public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);    // #1D4ED8
    public static readonly Color PrimaryActive = Color.FromArgb(30, 58, 138);   // #1E3A8A
    public static readonly Color PrimarySoft = Color.FromArgb(239, 246, 255);   // #EFF6FF
    public static readonly Color PrimarySelection = Color.FromArgb(219, 234, 254); // #DBEAFE

    // Neutral surfaces & borders (Cool Slate ramp)
    public static readonly Color Canvas = Color.FromArgb(248, 250, 252);        // #F8FAFC
    public static readonly Color Surface = Color.White;                         // #FFFFFF
    public static readonly Color MutedSurface = Color.FromArgb(241, 245, 249);  // #F1F5F9
    public static readonly Color HoverSurface = Color.FromArgb(241, 245, 249);  // #F1F5F9
    public static readonly Color Border = Color.FromArgb(203, 213, 225);        // #CBD5E1
    public static readonly Color BorderSubtle = Color.FromArgb(226, 232, 240);  // #E2E8F0

    // Neutral text (Contrast >= 4.5:1 on Surface/Canvas)
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);      // #0F172A
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);   // #475569
    public static readonly Color TextHeading = Color.FromArgb(30, 58, 138);     // #1E3A8A
    public static readonly Color TextOnPrimary = Color.White;

    // Disabled state
    public static readonly Color DisabledBg = Color.FromArgb(226, 232, 240);    // #E2E8F0
    public static readonly Color DisabledFg = Color.FromArgb(100, 116, 139);    // #64748B

    // Semantic ramps (with flipped-contrast soft tints)
    public static readonly Color Success = Color.FromArgb(22, 163, 74);         // #16A34A
    public static readonly Color SuccessSoft = Color.FromArgb(220, 252, 231);   // #DCFCE7
    public static readonly Color SuccessText = Color.FromArgb(22, 101, 52);     // #166534

    public static readonly Color Warning = Color.FromArgb(217, 119, 6);         // #D97706
    public static readonly Color WarningSoft = Color.FromArgb(254, 243, 199);   // #FEF3C7
    public static readonly Color WarningText = Color.FromArgb(146, 64, 14);     // #92400E

    public static readonly Color Danger = Color.FromArgb(220, 38, 38);          // #DC2626
    public static readonly Color DangerBorder = Color.FromArgb(252, 165, 165);  // #FCA5A5
    public static readonly Color DangerSoft = Color.FromArgb(254, 242, 242);    // #FEF2F2
    public static readonly Color DangerText = Color.FromArgb(153, 27, 27);      // #991B1B

    // ==================== 2. SPACING SCALE (4/8px rhythm) ====================
    public const int Space1 = 4;
    public const int Space2 = 8;
    public const int Space3 = 12;
    public const int Space4 = 16;
    public const int Space6 = 24;
    public const int Space8 = 32;

    // Component dimensions
    public const int ButtonHeight = 34;
    public const int ButtonHeightSm = 30;
    public const int InputHeight = 28;
    public const int GridHeaderHeight = 36;
    public const int GridRowHeight = 32;

    // ==================== 3. TYPOGRAPHY SCALE (Segoe UI, <= 2 weights) ====================
    public static readonly Font FontCaption = new("Segoe UI", 8.5F, FontStyle.Regular);
    public static readonly Font FontCaptionBold = new("Segoe UI", 8.5F, FontStyle.Bold);
    public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font FontBodyBold = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font FontSection = new("Segoe UI", 10.5F, FontStyle.Bold);
    public static readonly Font FontPageTitle = new("Segoe UI", 13F, FontStyle.Bold);
    public static readonly Font FontKpiValue = new("Segoe UI", 16F, FontStyle.Bold);
}
