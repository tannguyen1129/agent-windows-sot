namespace SOTExam.Agent.UI;

internal static class UiScaffold
{
    public static TableLayoutPanel CreateRoot(Padding padding, params int[] rowHeights)
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = padding,
            ColumnCount = 1,
            RowCount = rowHeights.Length,
            BackColor = Theme.Colors.AppBackground
        };

        for (var index = 0; index < rowHeights.Length; index++)
        {
            var height = rowHeights[index];
            root.RowStyles.Add(height > 0
                ? new RowStyle(SizeType.Absolute, height)
                : new RowStyle(SizeType.Percent, 100));
        }

        return root;
    }

    public static Control BuildTopBar(
        string title,
        string subtitle,
        string? pillText = null,
        int titleWidth = ScaffoldLayout.TopBarTitleWidth,
        int pillWidth = ScaffoldLayout.TopBarPillWidth)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill
        };

        var titleStack = new Panel
        {
            Dock = DockStyle.Left,
            Width = titleWidth
        };
        var appTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = ScaffoldLayout.TopBarTitleHeight,
            Font = Theme.Typography.Title(18F),
            ForeColor = Theme.Colors.TextPrimary
        };
        var subtitleLabel = new Label
        {
            Text = subtitle,
            Dock = DockStyle.Top,
            Height = ScaffoldLayout.TopBarSubtitleHeight,
            Font = Theme.Typography.Body(),
            ForeColor = Theme.Colors.TextSecondary
        };
        titleStack.Controls.Add(subtitleLabel);
        titleStack.Controls.Add(appTitle);
        panel.Controls.Add(titleStack);

        if (!string.IsNullOrWhiteSpace(pillText))
        {
            var pill = new SurfacePanel
            {
                Dock = DockStyle.Right,
                Width = pillWidth,
                Padding = new Padding(Theme.Spacing.Lg, 10, Theme.Spacing.Lg, 10),
                FillColor = Theme.Colors.SurfaceSubtle,
                BorderColor = Theme.Colors.Border,
                Radius = Theme.Radius.Lg
            };
            var pillLabel = new Label
            {
                Text = pillText,
                Dock = DockStyle.Fill,
                Font = Theme.Typography.Body(ScaffoldLayout.TopBarPillFontSize),
                ForeColor = Theme.Colors.TextSecondary,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pill.Controls.Add(pillLabel);
            panel.Controls.Add(pill);
        }

        return panel;
    }

    public static Control BuildHero(
        string badgeText,
        Size badgeSize,
        string title,
        string description,
        Control? sideContent = null,
        int sideWidth = ScaffoldLayout.HeroSideWidth,
        Padding? padding = null,
        Size? titleSize = null,
        Size? descriptionSize = null)
    {
        var hero = new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Padding = padding ?? ScaffoldLayout.HeroPadding,
            FillColor = Theme.Colors.HeroStart,
            FillColor2 = Theme.Colors.HeroEnd,
            UseGradient = true,
            BorderColor = Theme.Colors.BorderHero,
            Radius = Theme.Radius.Hero
        };

        var left = new Panel
        {
            Dock = DockStyle.Fill
        };
        var badge = new Label
        {
            Text = badgeText,
            AutoSize = false,
            Size = badgeSize,
            Location = new Point(0, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.Typography.BodyStrong(ScaffoldLayout.HeroBadgeFontSize),
            BackColor = Theme.Colors.InfoFill,
            ForeColor = Theme.Colors.InfoText
        };
        UiChrome.ApplyRoundedRegion(badge, Theme.Radius.Md);

        var titleLabel = new Label
        {
            Text = title,
            AutoSize = false,
            Size = titleSize ?? ScaffoldLayout.HeroTitleSize,
            Location = ScaffoldLayout.HeroTitleLocation,
            Font = Theme.Typography.Title(22F),
            ForeColor = Theme.Colors.TextOnDark
        };
        var descriptionLabel = new Label
        {
            Text = description,
            AutoSize = false,
            Size = descriptionSize ?? ScaffoldLayout.HeroDescriptionSize,
            Location = ScaffoldLayout.HeroDescriptionLocation,
            Font = Theme.Typography.Body(ScaffoldLayout.HeroDescriptionFontSize),
            ForeColor = Theme.Colors.TextOnDarkSecondary
        };
        left.Controls.Add(descriptionLabel);
        left.Controls.Add(titleLabel);
        left.Controls.Add(badge);

        if (sideContent is not null)
        {
            var right = new SurfacePanel
            {
                Dock = DockStyle.Right,
                Width = sideWidth,
                Padding = ScaffoldLayout.HeroSidePadding,
                FillColor = Theme.Colors.SurfaceMuted,
                BorderColor = Theme.Colors.BorderBrand,
                Radius = Theme.Radius.Xl
            };
            sideContent.Dock = DockStyle.Fill;
            right.Controls.Add(sideContent);
            hero.Controls.Add(right);
        }

        hero.Controls.Add(left);
        return hero;
    }

    public static Control BuildFieldBlock(FormFieldPresentation field, TextBox textBox)
    {
        var block = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = ScaffoldLayout.FieldBlockMargin
        };
        var title = new Label
        {
            Text = field.Label,
            Dock = DockStyle.Top,
            Height = ScaffoldLayout.FieldTitleHeight,
            Font = Theme.Typography.BodyStrong(),
            ForeColor = Theme.Colors.TextPrimary
        };
        var helperLabel = new Label
        {
            Text = field.HelperText,
            Dock = DockStyle.Bottom,
            Height = ScaffoldLayout.FieldHelperHeight,
            Font = Theme.Typography.Body(ScaffoldLayout.FieldHelperFontSize),
            ForeColor = Theme.Colors.TextMuted
        };
        var shell = BuildFieldShell();
        textBox.Dock = DockStyle.Fill;
        shell.Controls.Add(textBox);

        block.Controls.Add(helperLabel);
        block.Controls.Add(shell);
        block.Controls.Add(title);
        return block;
    }

    public static SurfacePanel BuildFieldShell()
    {
        return new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Margin = ScaffoldLayout.FieldShellMargin,
            Padding = ScaffoldLayout.FieldShellPadding,
            FillColor = Theme.Colors.SurfaceSubtle,
            BorderColor = Theme.Colors.BorderStrong,
            Radius = Theme.Radius.Md
        };
    }

    public static TableLayoutPanel BuildActionRow(params Button[] buttons)
    {
        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = buttons.Length + 1,
            RowCount = 1
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var index = 0; index < buttons.Length; index++)
        {
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, buttons[index].Width));
        }

        actions.Controls.Add(new Panel { Dock = DockStyle.Fill }, 0, 0);
        for (var index = 0; index < buttons.Length; index++)
        {
            actions.Controls.Add(buttons[index], index + 1, 0);
        }

        return actions;
    }

    public static SurfacePanel BuildSectionCard(Padding padding, Padding? margin = null)
    {
        return new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Margin = margin ?? Padding.Empty,
            Padding = padding,
            FillColor = Theme.Colors.Surface,
            BorderColor = Theme.Colors.Border,
            Radius = Theme.Radius.Xl
        };
    }

    public static SurfacePanel BuildDetailTile()
    {
        return new SurfacePanel
        {
            Dock = DockStyle.Fill,
            Padding = ScaffoldLayout.DetailTilePadding,
            FillColor = Theme.Colors.SurfaceSubtle,
            BorderColor = Theme.Colors.Border,
            Radius = Theme.Radius.Lg
        };
    }

    public static Control BuildNumberedStepRow(int number, Label textLabel)
    {
        var row = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, Theme.Spacing.Md)
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var bulletHost = new Panel
        {
            Width = 32,
            Height = 32,
            Margin = new Padding(0, 3, Theme.Spacing.Md, 0),
            BackColor = Color.Transparent
        };
        var bullet = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Fill,
            Text = number.ToString(),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = Theme.Typography.BodyStrong(ScaffoldLayout.StepBulletFontSize),
            BackColor = Theme.Colors.StepFill,
            ForeColor = Theme.Colors.TextPrimary
        };
        UiChrome.ApplyRoundedRegion(bullet, Theme.Radius.Sm);
        bulletHost.Controls.Add(bullet);

        textLabel.AutoSize = true;
        textLabel.Dock = DockStyle.Top;
        textLabel.Margin = new Padding(0);
        textLabel.TextAlign = ContentAlignment.TopLeft;

        row.Controls.Add(bulletHost, 0, 0);
        row.Controls.Add(textLabel, 1, 0);
        return row;
    }

    public static ModernButton CreateActionButton(string text, ButtonStyle style, int width)
    {
        return new ModernButton(style)
        {
            Text = text,
            Dock = DockStyle.Fill,
            Width = width,
            Height = Theme.Sizes.ButtonHeight,
            Margin = ScaffoldLayout.ActionButtonMargin,
            Font = Theme.Typography.BodyStrong()
        };
    }

    public static TextBox CreateInput(FormFieldPresentation field)
    {
        return new TextBox
        {
            Text = field.InitialValue,
            PlaceholderText = field.Placeholder,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Colors.SurfaceSubtle,
            Font = Theme.Typography.Body(ScaffoldLayout.FieldInputFontSize),
            ForeColor = Theme.Colors.TextPrimary
        };
    }

    public static Label CreateSectionTitle(string text, int height)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = height,
            Font = Theme.Typography.Title(16F),
            ForeColor = Theme.Colors.TextPrimary
        };
    }

    public static Label CreateSectionHelper(string text, int height)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = height,
            Font = Theme.Typography.Body(ScaffoldLayout.SectionHelperFontSize),
            ForeColor = Theme.Colors.TextMuted
        };
    }
}
