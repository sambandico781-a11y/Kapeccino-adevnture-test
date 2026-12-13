using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapeccino_test;

internal static class CafeTheme
{
    public static readonly Color CreamBackground = Color.FromArgb(250, 246, 240);
    public static readonly Color CardSurface = Color.FromArgb(255, 253, 249);
    public static readonly Color WarmSand = Color.FromArgb(242, 233, 220);
    public static readonly Color Espresso = Color.FromArgb(74, 44, 24);
    public static readonly Color EspressoLight = Color.FromArgb(118, 82, 56);
    public static readonly Color Caramel = Color.FromArgb(200, 125, 75);
    public static readonly Color CaramelSoft = Color.FromArgb(236, 198, 168);
    public static readonly Color RibbonRed = Color.FromArgb(196, 62, 52);
    public static readonly Color UnlockedGold = Color.FromArgb(214, 152, 56);
    public static readonly Color ClaimedSage = Color.FromArgb(92, 132, 92);

    public static void DrawCheckerboardStrip(Graphics g, Rectangle bounds, int squareSize = 10)
    {
        using var darkBrush = new SolidBrush(Espresso);
        using var lightBrush = new SolidBrush(CaramelSoft);

        for (int row = 0; row * squareSize < bounds.Height; row++)
        {
            for (int col = 0; col * squareSize < bounds.Width; col++)
            {
                bool isDark = (row + col) % 2 == 0;
                var rect = new Rectangle(
                    bounds.X + col * squareSize,
                    bounds.Y + row * squareSize,
                    squareSize,
                    squareSize);
                g.FillRectangle(isDark ? darkBrush : lightBrush, rect);
            }
        }
    }

    public static void DrawScallopedSlot(
        Graphics g,
        Rectangle bounds,
        int slotNumber,
        bool isStamped,
        bool isMilestone,
        bool isClaimed,
        string? milestoneBadge)
    {
        if (bounds.Width <= 4 || bounds.Height <= 4)
        {
            return;
        }

        var prevSmoothing = g.SmoothingMode;
        var prevClip = g.Clip;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.SetClip(bounds);

        try
        {
            int cx = bounds.X + bounds.Width / 2;
            int cy = bounds.Y + bounds.Height / 2;
            float minDim = Math.Min(bounds.Width, bounds.Height);
            float outerRadius = Math.Max(6f, minDim * 0.45f);
            float innerRadius = outerRadius * 0.84f;
            const int scallops = 14;

            using var path = new GraphicsPath();
            int totalPoints = scallops * 2;
            var pts = new PointF[totalPoints];

            for (int i = 0; i < totalPoints; i++)
            {
                double angle = (Math.PI * 2.0 * i) / totalPoints - Math.PI / 2.0;
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                pts[i] = new PointF(cx + (float)(Math.Cos(angle) * r), cy + (float)(Math.Sin(angle) * r));
            }

            path.AddClosedCurve(pts, 0.55f);

            Color fillColor = isStamped
                ? (isMilestone ? UnlockedGold : Caramel)
                : (isMilestone ? CaramelSoft : CardSurface);

            Color borderColor = isClaimed
                ? ClaimedSage
                : (isMilestone ? RibbonRed : Espresso);

            float borderWidth = Math.Clamp(minDim * 0.032f, 1.2f, isMilestone ? 2.4f : 1.8f);

            using (var fillBrush = new SolidBrush(fillColor))
            using (var borderPen = new Pen(borderColor, borderWidth))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            bool hasBadge = !string.IsNullOrWhiteSpace(milestoneBadge) && minDim >= 26f;
            float numSize = Math.Clamp(outerRadius * 0.34f, 6.5f, 13f);
            using var numberFont = new Font("Segoe UI", numSize, FontStyle.Bold);
            using var textBrush = new SolidBrush(isStamped ? Color.White : Espresso);
            using var centerFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            string label = isStamped ? $"✓ {slotNumber}" : slotNumber.ToString();
            var numRect = hasBadge
                ? new RectangleF(bounds.X + 2, bounds.Y + 2, bounds.Width - 4, bounds.Height * 0.52f)
                : new RectangleF(bounds.X + 2, bounds.Y + 2, bounds.Width - 4, bounds.Height - 4);

            g.DrawString(label, numberFont, textBrush, numRect, centerFormat);

            if (hasBadge)
            {
                float badgeSize = Math.Clamp(outerRadius * 0.2f, 5.5f, 9.5f);
                using var badgeFont = new Font("Segoe UI", badgeSize, FontStyle.Bold);
                using var badgeBrush = new SolidBrush(isStamped ? Color.White : RibbonRed);
                var badgeRect = new RectangleF(
                    bounds.X + 2,
                    bounds.Y + bounds.Height * 0.50f,
                    bounds.Width - 4,
                    bounds.Height * 0.42f);

                g.DrawString(milestoneBadge, badgeFont, badgeBrush, badgeRect, centerFormat);
            }
        }
        finally
        {
            g.Clip = prevClip;
            g.SmoothingMode = prevSmoothing;
        }
    }

    public static void DrawRibbonBanner(Graphics g, Rectangle bounds, string text)
    {
        if (bounds.Width <= 8 || bounds.Height <= 8)
        {
            return;
        }

        var prevSmoothing = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        try
        {
            using var brush = new SolidBrush(RibbonRed);
            using var borderPen = new Pen(Espresso, 1.5f);
            using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.White);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            var rect = new Rectangle(bounds.X + 4, bounds.Y + 4, Math.Max(20, bounds.Width - 8), Math.Max(18, bounds.Height - 8));
            using var path = new GraphicsPath();
            path.AddRectangle(rect);

            g.FillPath(brush, path);
            g.DrawPath(borderPen, path);

            g.DrawString(text, font, textBrush, rect, format);
        }
        finally
        {
            g.SmoothingMode = prevSmoothing;
        }
    }
}