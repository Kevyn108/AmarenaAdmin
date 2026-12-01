using MudBlazor;
using MudBlazor.Utilities;

namespace HeladeriaAdmin.Web.Theme;

public static class HeladeriaTheme
{
    public static readonly MudColor MoradoProfundo = "#3B0A6E";
    public static readonly MudColor Morado = "#6A1B9A";
    public static readonly MudColor MoradoSuave = "#8E24AA";
    public static readonly MudColor Aguamarina = "#0F9F85";
    public static readonly MudColor AguamarinaClara = "#2DD4BF";
    public static readonly MudColor Superficie = "#F5F3F8";
    public static readonly MudColor Texto = "#1A1523";
    public static readonly MudColor TextoMuted = "#6B6475";

    public static MudTheme Crear() => new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = Morado,
            PrimaryContrastText = Colors.Shades.White,
            Secondary = Aguamarina,
            SecondaryContrastText = Colors.Shades.White,
            AppbarBackground = MoradoProfundo,
            AppbarText = Colors.Shades.White,
            DrawerBackground = "#FFFFFF",
            DrawerText = Texto,
            DrawerIcon = Morado,
            Background = Superficie,
            Surface = Colors.Shades.White,
            TextPrimary = Texto,
            TextSecondary = TextoMuted,
            ActionDefault = Morado,
            ActionDisabled = "#C4BCCE",
            Info = Aguamarina,
            Success = Aguamarina,
            Warning = "#D97706",
            Error = "#DC2626",
            Tertiary = AguamarinaClara,
            LinesDefault = "#E8E2EF",
            Divider = "#E8E2EF",
            TableLines = "#EDE7F3",
            OverlayDark = "rgba(26,21,35,0.45)"
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["Manrope", "Segoe UI", "Helvetica", "sans-serif"],
                FontSize = "0.9375rem",
                FontWeight = "500",
                LineHeight = "1.55"
            },
            H3 = new H3Typography
            {
                FontFamily = ["Fraunces", "Georgia", "serif"],
                FontWeight = "600",
                FontSize = "2rem",
                LineHeight = "1.2"
            },
            H4 = new H4Typography
            {
                FontFamily = ["Fraunces", "Georgia", "serif"],
                FontWeight = "600",
                FontSize = "1.65rem",
                LineHeight = "1.25"
            },
            H5 = new H5Typography
            {
                FontFamily = ["Fraunces", "Georgia", "serif"],
                FontWeight = "600",
                FontSize = "1.35rem"
            },
            H6 = new H6Typography
            {
                FontFamily = ["Manrope", "Segoe UI", "sans-serif"],
                FontWeight = "700",
                FontSize = "1.05rem"
            },
            Subtitle1 = new Subtitle1Typography { FontWeight = "600" },
            Subtitle2 = new Subtitle2Typography { FontWeight = "600", LetterSpacing = "0.02em" },
            Button = new ButtonTypography
            {
                FontFamily = ["Manrope", "Segoe UI", "sans-serif"],
                FontWeight = "700",
                TextTransform = "none",
                LetterSpacing = "0.01em"
            }
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "14px",
            AppbarHeight = "64px",
            DrawerWidthLeft = "280px"
        }
    };
}
