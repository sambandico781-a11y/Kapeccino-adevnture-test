using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kapeccino_test;

public sealed class MainForm : Form
{
    private const string DefaultMilestoneBaseUrl = "https://sambandico781-a11y.github.io/Kapeccino-Adventure-Htmlver/";

    private readonly LoyaltyStore _store = new();
    private readonly MilestoneQrHelper _milestoneQrHelper;
    private readonly SupabaseCustomerSync _supabaseSync = new();
    private LoyaltyAccount? _currentUser;
    private LoyaltyAccount? _activeLoyaltyCard;

    // Top navigation bar controls
    private readonly Panel _topBar = new();
    private readonly Panel _checkerTop = new();
    private readonly Label _brandLabel = new();
    private readonly Label _sessionLabel = new();
    private readonly Button _navLoginBtn = new();
    private readonly Button _navMilestoneBtn = new();
    private readonly Button _navAdminBtn = new();

    // Main content container
    private readonly Panel _contentHost = new();

    // View 1: Log In / Sign In
    private readonly Panel _loginView = new();
    private readonly TextBox _loginUsernameBox = new();
    private readonly TextBox _loginSecretBox = new();
    private readonly Label _loginStatusLabel = new();
    private readonly TextBox _signupNameBox = new();
    private readonly TextBox _signupUsernameBox = new();
    private readonly TextBox _signupPinBox = new();
    private readonly Label _signupStatusLabel = new();

    // View 2: Milestone & Rewards
    private readonly Panel _milestoneView = new();
    private readonly Label _cardOwnerLabel = new();
    private readonly Label _cardCounterLabel = new();
    private readonly Button _advanceStampBtn = new();
    private readonly TableLayoutPanel _slotsGrid = new();
    private readonly FlowLayoutPanel _rewardsFlow = new();
    private readonly PictureBox _qrPictureBox = new();
    private readonly TextBox _milestoneUrlBox = new();
    private readonly Label _qrStatusLabel = new();

    // View 3: Admin Control
    private readonly Panel _adminView = new();
    private readonly ComboBox _customerLookupCombo = new();
    private readonly Label _lookupStampsLabel = new();
    private readonly CheckBox _permStampOverrideChk = new();
    private readonly CheckBox _permRewardClaimChk = new();
    private readonly DataGridView _milestonesGrid = new();
    private readonly DataGridView _activityGrid = new();

    public MainForm()
    {
        Text = "Kapeccino's Adventure — Loyalty & Milestone System";
        MinimumSize = new Size(760, 560);
        Size = new Size(1060, 740);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = CafeTheme.CreamBackground;
        ForeColor = CafeTheme.Espresso;
        AutoScaleMode = AutoScaleMode.Dpi;

        _milestoneQrHelper = new MilestoneQrHelper(DefaultMilestoneBaseUrl)
        {
            QrSizePixels = 200
        };

        BuildShell();
        BuildLoginView();
        BuildMilestoneView();
        BuildAdminView();

        ShowView("login");
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _milestoneQrHelper.Dispose();
        _supabaseSync.Dispose();
        base.OnFormClosed(e);
    }

    private void BuildShell()
    {
        _checkerTop.Dock = DockStyle.Top;
        _checkerTop.Height = 14;
        _checkerTop.Paint += (_, e) => CafeTheme.DrawCheckerboardStrip(e.Graphics, _checkerTop.ClientRectangle, 7);

        _topBar.Dock = DockStyle.Top;
        _topBar.Height = 68;
        _topBar.BackColor = CafeTheme.CardSurface;
        _topBar.Padding = new Padding(16, 10, 16, 10);

        var navLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1
        };
        navLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        navLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        navLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        navLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        navLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _brandLabel.Text = "☕ KAPECCINO'S ADVENTURE";
        _brandLabel.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
        _brandLabel.ForeColor = CafeTheme.Espresso;
        _brandLabel.AutoSize = true;
        _brandLabel.Anchor = AnchorStyles.Left | AnchorStyles.None;

        _sessionLabel.Text = "Not signed in";
        _sessionLabel.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic);
        _sessionLabel.ForeColor = CafeTheme.EspressoLight;
        _sessionLabel.AutoSize = true;
        _sessionLabel.Anchor = AnchorStyles.Left | AnchorStyles.None;
        _sessionLabel.Margin = new Padding(14, 0, 0, 0);

        ConfigureNavButton(_navLoginBtn, "1. Log In / Sign In", () => ShowView("login"));
        ConfigureNavButton(_navMilestoneBtn, "2. Milestone & Rewards", () => ShowView("milestone"));
        ConfigureNavButton(_navAdminBtn, "3. Admin Control", () => ShowView("admin"));

        navLayout.Controls.Add(_brandLabel, 0, 0);
        navLayout.Controls.Add(_sessionLabel, 1, 0);
        navLayout.Controls.Add(_navLoginBtn, 2, 0);
        navLayout.Controls.Add(_navMilestoneBtn, 3, 0);
        navLayout.Controls.Add(_navAdminBtn, 4, 0);

        _topBar.Controls.Add(navLayout);

        _contentHost.Dock = DockStyle.Fill;
        _contentHost.Padding = new Padding(18);
        _contentHost.BackColor = CafeTheme.CreamBackground;

        Controls.Add(_contentHost);
        Controls.Add(_topBar);
        Controls.Add(_checkerTop);
    }

    private void ConfigureNavButton(Button btn, string text, Action onClick)
    {
        btn.Text = text;
        btn.AutoSize = true;
        btn.Padding = new Padding(12, 8, 12, 8);
        btn.Margin = new Padding(6, 0, 0, 0);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = CafeTheme.Espresso;
        btn.FlatAppearance.BorderSize = 1;
        btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.BackColor = CafeTheme.WarmSand;
        btn.ForeColor = CafeTheme.Espresso;
        btn.Cursor = Cursors.Hand;
        btn.Click += (_, _) => onClick();
    }

    private void BuildLoginView()
    {
        _loginView.Dock = DockStyle.Fill;
        _loginView.BackColor = CafeTheme.CreamBackground;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        layout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 72f));
        layout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 28f));

        // Left: Sign In card
        var signInCard = CreateCardPanel();
        signInCard.Margin = new Padding(0, 0, 10, 10);

        var signInLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7
        };

        var signInTitle = CreateSectionTitle("Log In / Sign In");
        var userLbl = CreateFieldLabel("Username (e.g., maya, leo, barista, admin)");
        StyleInput(_loginUsernameBox, false);

        var passLbl = CreateFieldLabel("PIN or Password (e.g., 1234, staff, admin)");
        StyleInput(_loginSecretBox, true);

        var signInBtn = CreatePrimaryButton("Log In to Adventure");
        signInBtn.Click += (_, _) => HandleLogin();

        _loginStatusLabel.AutoSize = true;
        _loginStatusLabel.ForeColor = CafeTheme.RibbonRed;
        _loginStatusLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

        signInLayout.Controls.Add(signInTitle, 0, 0);
        signInLayout.Controls.Add(userLbl, 0, 1);
        signInLayout.Controls.Add(_loginUsernameBox, 0, 2);
        signInLayout.Controls.Add(passLbl, 0, 3);
        signInLayout.Controls.Add(_loginSecretBox, 0, 4);
        signInLayout.Controls.Add(signInBtn, 0, 5);
        signInLayout.Controls.Add(_loginStatusLabel, 0, 6);
        signInCard.Controls.Add(signInLayout);

        // Right: New Customer Sign Up card
        var signUpCard = CreateCardPanel();
        signUpCard.Margin = new Padding(10, 0, 0, 10);

        var signUpLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9
        };

        var signUpTitle = CreateSectionTitle("New Customer Sign Up");
        var nameLbl = CreateFieldLabel("Full Name");
        StyleInput(_signupNameBox, false);

        var newUserLbl = CreateFieldLabel("Choose Username");
        StyleInput(_signupUsernameBox, false);

        var newPinLbl = CreateFieldLabel("Create PIN / Password");
        StyleInput(_signupPinBox, true);

        var signUpBtn = CreatePrimaryButton("Create Account & Open Milestones");
        signUpBtn.Click += (_, _) => _ = HandleSignupAsync();

        _signupStatusLabel.AutoSize = true;
        _signupStatusLabel.ForeColor = CafeTheme.ClaimedSage;
        _signupStatusLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

        signUpLayout.Controls.Add(signUpTitle, 0, 0);
        signUpLayout.Controls.Add(nameLbl, 0, 1);
        signUpLayout.Controls.Add(_signupNameBox, 0, 2);
        signUpLayout.Controls.Add(newUserLbl, 0, 3);
        signUpLayout.Controls.Add(_signupUsernameBox, 0, 4);
        signUpLayout.Controls.Add(newPinLbl, 0, 5);
        signUpLayout.Controls.Add(_signupPinBox, 0, 6);
        signUpLayout.Controls.Add(signUpBtn, 0, 7);
        signUpLayout.Controls.Add(_signupStatusLabel, 0, 8);
        signUpCard.Controls.Add(signUpLayout);

        // Bottom: Quick demo sign-in strip
        var quickCard = CreateCardPanel();
        quickCard.Margin = new Padding(0, 10, 0, 0);

        var quickFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true
        };

        var quickTitle = CreateSectionTitle("Quick Demo Accounts: ");
        quickTitle.Margin = new Padding(0, 6, 12, 6);
        quickFlow.Controls.Add(quickTitle);

        quickFlow.Controls.Add(CreateQuickLoginButton("Customer: Maya (7/20)", "maya", "1234"));
        quickFlow.Controls.Add(CreateQuickLoginButton("Customer: Leo (10/20)", "leo", "1234"));
        quickFlow.Controls.Add(CreateQuickLoginButton("Staff: Camille", "barista", "staff"));
        quickFlow.Controls.Add(CreateQuickLoginButton("Admin: Cafe Owner", "admin", "admin"));

        quickCard.Controls.Add(quickFlow);

        layout.Controls.Add(signInCard, 0, 0);
        layout.Controls.Add(signUpCard, 1, 0);
        layout.SetColumnSpan(quickCard, 2);
        layout.Controls.Add(quickCard, 0, 1);

        _loginView.Controls.Add(layout);
        _contentHost.Controls.Add(_loginView);
    }

    private Button CreateQuickLoginButton(string label, string username, string secret)
    {
        var btn = new Button
        {
            Text = label,
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 0, 8, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = CafeTheme.CaramelSoft,
            ForeColor = CafeTheme.Espresso,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = CafeTheme.Espresso;
        btn.Click += (_, _) =>
        {
            _loginUsernameBox.Text = username;
            _loginSecretBox.Text = secret;
            HandleLogin();
        };
        return btn;
    }

    private void BuildMilestoneView()
    {
        _milestoneView.Dock = DockStyle.Fill;
        _milestoneView.BackColor = CafeTheme.CreamBackground;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        layout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 46f));

        // Header & Advance Stamp button
        var headerCard = CreateCardPanel();
        headerCard.Margin = new Padding(0, 0, 0, 10);

        var headerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70f));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));

        var infoPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        _cardOwnerLabel.Text = "Loyalty Card: Guest";
        _cardOwnerLabel.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        _cardOwnerLabel.ForeColor = CafeTheme.Espresso;
        _cardOwnerLabel.AutoSize = true;

        _cardCounterLabel.Text = "Progress: 0 / 20 Stamps";
        _cardCounterLabel.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _cardCounterLabel.ForeColor = CafeTheme.Caramel;
        _cardCounterLabel.AutoSize = true;

        infoPanel.Controls.Add(_cardOwnerLabel);
        infoPanel.Controls.Add(_cardCounterLabel);

        _advanceStampBtn.Text = "+ Advance Progress (+1 Stamp)";
        _advanceStampBtn.Dock = DockStyle.Right;
        _advanceStampBtn.AutoSize = true;
        _advanceStampBtn.Padding = new Padding(16, 12, 16, 12);
        _advanceStampBtn.BackColor = CafeTheme.Caramel;
        _advanceStampBtn.ForeColor = Color.White;
        _advanceStampBtn.FlatStyle = FlatStyle.Flat;
        _advanceStampBtn.FlatAppearance.BorderColor = CafeTheme.Espresso;
        _advanceStampBtn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _advanceStampBtn.Cursor = Cursors.Hand;
        _advanceStampBtn.Click += (_, _) => _ = HandleAdvanceStampAsync();

        headerLayout.Controls.Add(infoPanel, 0, 0);
        headerLayout.Controls.Add(_advanceStampBtn, 1, 0);
        headerCard.Controls.Add(headerLayout);

        // 20-Slot Koko-style Milestone Card (2 rows x 10 columns)
        var cardPanel = CreateCardPanel();
        cardPanel.Margin = new Padding(0, 0, 0, 10);

        var cardInner = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        cardInner.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));
        cardInner.RowStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        cardInner.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var cardTitle = CreateSectionTitle("20-Slot Kapeccino Milestone Card (Slots 1–10 & Slots 11–20)");
        cardInner.Controls.Add(cardTitle, 0, 0);

        _slotsGrid.Dock = DockStyle.Fill;
        _slotsGrid.ColumnCount = 10;
        _slotsGrid.RowCount = 2;
        for (int c = 0; c < 10; c++)
        {
            _slotsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10f));
        }
        _slotsGrid.RowStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        _slotsGrid.RowStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        for (int i = 0; i < 20; i++)
        {
            int slotNum = i + 1;
            var slotCell = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(3),
                Tag = slotNum
            };
            slotCell.Paint += SlotCell_Paint;
            slotCell.Resize += (_, _) => slotCell.Invalidate();

            int row = i < 10 ? 0 : 1;
            int col = i % 10;
            _slotsGrid.Controls.Add(slotCell, col, row);
        }

        cardInner.Controls.Add(_slotsGrid, 0, 1);

        var ribbonStrip = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 28
        };
        ribbonStrip.Paint += (_, e) =>
            CafeTheme.DrawRibbonBanner(e.Graphics, ribbonStrip.ClientRectangle, "SLOT 10 MILESTONE: FREE DRINK!   •   SLOT 20 MILESTONE: GRAND KAPECCINO ADVENTURE");
        ribbonStrip.Resize += (_, _) => ribbonStrip.Invalidate();
        cardInner.Controls.Add(ribbonStrip, 0, 2);

        cardPanel.Controls.Add(cardInner);

        // Milestone Rewards section (rewards stay prominent; scannable QR strip sits at the bottom)
        var rewardsCard = CreateCardPanel();
        var rewardsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        rewardsLayout.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));
        rewardsLayout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        rewardsLayout.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));

        rewardsLayout.Controls.Add(CreateSectionTitle("Milestone Rewards (Staff / Admin Claim)"), 0, 0);

        _rewardsFlow.Dock = DockStyle.Fill;
        _rewardsFlow.FlowDirection = FlowDirection.LeftToRight;
        _rewardsFlow.WrapContents = true;
        _rewardsFlow.AutoScroll = true;
        _rewardsFlow.Padding = new Padding(0, 2, 0, 4);
        rewardsLayout.Controls.Add(_rewardsFlow, 0, 1);

        var qrStrip = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 144,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = CafeTheme.WarmSand,
            Padding = new Padding(8),
            Margin = new Padding(0, 4, 0, 0)
        };
        qrStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132f));
        qrStrip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        _qrPictureBox.Dock = DockStyle.Fill;
        _qrPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        _qrPictureBox.BackColor = Color.White;

        var qrMetaPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(10, 4, 0, 0)
        };

        _qrStatusLabel.Text = "Customer QR View: Waiting";
        _qrStatusLabel.AutoSize = true;
        _qrStatusLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        _qrStatusLabel.ForeColor = CafeTheme.Espresso;

        _milestoneUrlBox.ReadOnly = true;
        _milestoneUrlBox.Width = 460;
        _milestoneUrlBox.Font = new Font("Segoe UI", 8.5f);
        _milestoneUrlBox.BackColor = CafeTheme.CardSurface;
        _milestoneUrlBox.ForeColor = CafeTheme.Espresso;

        qrMetaPanel.Controls.Add(_qrStatusLabel);
        qrMetaPanel.Controls.Add(_milestoneUrlBox);

        qrStrip.Controls.Add(_qrPictureBox, 0, 0);
        qrStrip.Controls.Add(qrMetaPanel, 1, 0);
        rewardsLayout.Controls.Add(qrStrip, 0, 2);

        rewardsCard.Controls.Add(rewardsLayout);

        layout.Controls.Add(headerCard, 0, 0);
        layout.Controls.Add(cardPanel, 0, 1);
        layout.Controls.Add(rewardsCard, 0, 2);

        _milestoneView.Controls.Add(layout);
        _contentHost.Controls.Add(_milestoneView);
    }

    private void SlotCell_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel || panel.Tag is not int slotNum)
        {
            return;
        }

        int stamps = _activeLoyaltyCard?.Stamps ?? 0;
        bool isStamped = slotNum <= stamps;

        var reward = _store.Data.Milestones.FirstOrDefault(m => m.Slot == slotNum);
        bool isMilestone = reward is not null;
        bool isClaimed = _activeLoyaltyCard?.ClaimedMilestones.Contains(slotNum) == true;

        CafeTheme.DrawScallopedSlot(
            e.Graphics,
            panel.ClientRectangle,
            slotNum,
            isStamped,
            isMilestone,
            isClaimed,
            reward?.BadgeText);
    }

    private void BuildAdminView()
    {
        _adminView.Dock = DockStyle.Fill;
        _adminView.BackColor = CafeTheme.CreamBackground;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        layout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
        layout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 48f));

        // Top-Left: Customer Lookup & Staff Controls
        var lookupCard = CreateCardPanel();
        lookupCard.Margin = new Padding(0, 0, 10, 10);

        var lookupFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        lookupFlow.Controls.Add(CreateSectionTitle("Customer Lookup & Stamp Control"));

        _customerLookupCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        _customerLookupCombo.Width = 280;
        _customerLookupCombo.Font = new Font("Segoe UI", 9.5f);
        _customerLookupCombo.SelectedIndexChanged += (_, _) => RefreshLookupSummary();
        lookupFlow.Controls.Add(_customerLookupCombo);

        _lookupStampsLabel.AutoSize = true;
        _lookupStampsLabel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lookupStampsLabel.Margin = new Padding(0, 8, 0, 8);
        lookupFlow.Controls.Add(_lookupStampsLabel);

        var stampBtnsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true
        };

        var addStampBtn = CreateSmallActionButton("+1 Stamp", () => _ = AdjustSelectedCustomerStampsAsync(1));
        var subStampBtn = CreateSmallActionButton("-1 Stamp", () => _ = AdjustSelectedCustomerStampsAsync(-1));
        var resetStampsBtn = CreateSmallActionButton("Reset Card", () => _ = ResetSelectedCustomerStampsAsync());
        var openCardBtn = CreateSmallActionButton("Open Card in Milestones", () =>
        {
            if (GetSelectedCustomer() is { } cust)
            {
                _activeLoyaltyCard = cust;
                ShowView("milestone");
            }
        });

        stampBtnsPanel.Controls.Add(addStampBtn);
        stampBtnsPanel.Controls.Add(subStampBtn);
        stampBtnsPanel.Controls.Add(resetStampsBtn);
        stampBtnsPanel.Controls.Add(openCardBtn);
        lookupFlow.Controls.Add(stampBtnsPanel);

        lookupFlow.Controls.Add(CreateSectionTitle("Staff Permissions"));

        _permStampOverrideChk.Text = "Allow staff to adjust customer stamps";
        _permStampOverrideChk.AutoSize = true;
        _permStampOverrideChk.Font = new Font("Segoe UI", 9.5f);
        _permStampOverrideChk.Checked = _store.Data.AllowStaffStampOverride;
        _permStampOverrideChk.CheckedChanged += (_, _) =>
        {
            _store.Data.AllowStaffStampOverride = _permStampOverrideChk.Checked;
            _store.AddLog(ActorName(), "Permissions", $"Set AllowStaffStampOverride = {_permStampOverrideChk.Checked}");
            RefreshActivityGrid();
        };

        _permRewardClaimChk.Text = "Allow staff to mark rewards claimed";
        _permRewardClaimChk.AutoSize = true;
        _permRewardClaimChk.Font = new Font("Segoe UI", 9.5f);
        _permRewardClaimChk.Checked = _store.Data.AllowStaffRewardClaim;
        _permRewardClaimChk.CheckedChanged += (_, _) =>
        {
            _store.Data.AllowStaffRewardClaim = _permRewardClaimChk.Checked;
            _store.AddLog(ActorName(), "Permissions", $"Set AllowStaffRewardClaim = {_permRewardClaimChk.Checked}");
            RefreshActivityGrid();
        };

        lookupFlow.Controls.Add(_permStampOverrideChk);
        lookupFlow.Controls.Add(_permRewardClaimChk);
        lookupCard.Controls.Add(lookupFlow);

        // Top-Right: Milestone Rewards Editor
        var milestonesCard = CreateCardPanel();
        milestonesCard.Margin = new Padding(10, 0, 0, 10);

        var msLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        msLayout.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));
        msLayout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        msLayout.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));

        msLayout.Controls.Add(CreateSectionTitle("Milestone Rewards Configuration"), 0, 0);

        _milestonesGrid.Dock = DockStyle.Fill;
        _milestonesGrid.AutoGenerateColumns = false;
        _milestonesGrid.BackgroundColor = CafeTheme.CardSurface;
        _milestonesGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Slot (1-20)", DataPropertyName = "Slot", Width = 80 });
        _milestonesGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Badge", DataPropertyName = "BadgeText", Width = 110 });
        _milestonesGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Reward Title", DataPropertyName = "Title", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

        var saveMsBtn = CreateSmallActionButton("Save Milestone Changes", () =>
        {
            _milestonesGrid.EndEdit();
            foreach (var m in _store.Data.Milestones)
            {
                m.Slot = Math.Clamp(m.Slot, 1, 20);
            }
            _store.AddLog(ActorName(), "Milestones", "Updated milestone reward definitions.");
            RefreshMilestoneView();
            RefreshActivityGrid();
        });

        msLayout.Controls.Add(_milestonesGrid, 0, 1);
        msLayout.Controls.Add(saveMsBtn, 0, 2);
        milestonesCard.Controls.Add(msLayout);

        // Bottom (Span 2): Activity Log
        var logsCard = CreateCardPanel();
        logsCard.Margin = new Padding(0, 10, 0, 0);

        var logsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        logsLayout.RowStyles.Add(new ColumnStyle(SizeType.AutoSize));
        logsLayout.RowStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        logsLayout.Controls.Add(CreateSectionTitle("Stamp & Reward Activity Log"), 0, 0);

        _activityGrid.Dock = DockStyle.Fill;
        _activityGrid.AutoGenerateColumns = false;
        _activityGrid.ReadOnly = true;
        _activityGrid.AllowUserToAddRows = false;
        _activityGrid.BackgroundColor = CafeTheme.CardSurface;
        _activityGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Time", DataPropertyName = "Timestamp", Width = 155 });
        _activityGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Actor", DataPropertyName = "Actor", Width = 150 });
        _activityGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Customer", DataPropertyName = "TargetCustomer", Width = 150 });
        _activityGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Action", DataPropertyName = "Action", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

        logsLayout.Controls.Add(_activityGrid, 0, 1);
        logsCard.Controls.Add(logsLayout);

        layout.Controls.Add(lookupCard, 0, 0);
        layout.Controls.Add(milestonesCard, 1, 0);
        layout.SetColumnSpan(logsCard, 2);
        layout.Controls.Add(logsCard, 0, 1);

        _adminView.Controls.Add(layout);
        _contentHost.Controls.Add(_adminView);

        RefreshAdminView();
    }

    private void ShowView(string viewName)
    {
        if (viewName == "admin" && _currentUser is null)
        {
            _loginStatusLabel.Text = "Please log in as Staff or Admin to open Admin Control.";
            viewName = "login";
        }

        _loginView.Visible = viewName == "login";
        _milestoneView.Visible = viewName == "milestone";
        _adminView.Visible = viewName == "admin";

        HighlightNav(_navLoginBtn, viewName == "login");
        HighlightNav(_navMilestoneBtn, viewName == "milestone");
        HighlightNav(_navAdminBtn, viewName == "admin");

        if (viewName == "milestone")
        {
            _activeLoyaltyCard ??= _currentUser?.Role == UserRole.Customer
                ? _currentUser
                : _store.Data.Accounts.FirstOrDefault(a => a.Role == UserRole.Customer);
            RefreshMilestoneView();
        }
        else if (viewName == "admin")
        {
            RefreshAdminView();
        }
    }

    private static void HighlightNav(Button btn, bool active)
    {
        btn.BackColor = active ? CafeTheme.Espresso : CafeTheme.WarmSand;
        btn.ForeColor = active ? Color.White : CafeTheme.Espresso;
    }

    private void HandleLogin()
    {
        string user = _loginUsernameBox.Text.Trim().ToLowerInvariant();
        string secret = _loginSecretBox.Text.Trim();

        var match = _store.Data.Accounts.FirstOrDefault(a =>
            a.Username.Equals(user, StringComparison.OrdinalIgnoreCase) &&
            a.PinOrPassword == secret);

        if (match is null)
        {
            _loginStatusLabel.Text = "Invalid username or PIN/password.";
            return;
        }

        _currentUser = match;
        _activeLoyaltyCard = match.Role == UserRole.Customer
            ? match
            : _store.Data.Accounts.FirstOrDefault(a => a.Role == UserRole.Customer) ?? match;

        _loginStatusLabel.Text = string.Empty;
        _sessionLabel.Text = $"Signed in: {match.DisplayName} ({match.Role})";
        _store.AddLog(match.DisplayName, _activeLoyaltyCard.DisplayName, "Signed into Kapeccino's Adventure.");

        ShowView(match.Role == UserRole.Customer ? "milestone" : "admin");
    }

    private async Task HandleSignupAsync()
    {
        string name = _signupNameBox.Text.Trim();
        string username = _signupUsernameBox.Text.Trim().ToLowerInvariant();
        string pin = _signupPinBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(pin))
        {
            _signupStatusLabel.ForeColor = CafeTheme.RibbonRed;
            _signupStatusLabel.Text = "Please fill in name, username, and PIN/password.";
            return;
        }

        if (_store.Data.Accounts.Any(a => a.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            _signupStatusLabel.ForeColor = CafeTheme.RibbonRed;
            _signupStatusLabel.Text = "That username is already taken.";
            return;
        }

        var created = new LoyaltyAccount
        {
            Username = username,
            DisplayName = name,
            PinOrPassword = pin,
            Role = UserRole.Customer,
            Stamps = 0
        };

        _store.Data.Accounts.Add(created);
        _currentUser = created;
        _activeLoyaltyCard = created;
        _store.AddLog(created.DisplayName, created.DisplayName, "Created new customer loyalty account.");

        var (ok, error) = await _supabaseSync.UpsertCustomerAsync(created.Username, created.DisplayName, created.Stamps);
        if (!ok)
        {
            _store.AddLog("SupabaseSync", created.DisplayName, $"Sign-up sync failed: {error}");
        }

        _signupNameBox.Clear();
        _signupUsernameBox.Clear();
        _signupPinBox.Clear();
        _signupStatusLabel.ForeColor = CafeTheme.ClaimedSage;
        _signupStatusLabel.Text = ok
            ? $"Welcome, {created.DisplayName}! Account created & synced."
            : $"Welcome, {created.DisplayName}! Created locally (Supabase sync pending).";
        _sessionLabel.Text = $"Signed in: {created.DisplayName} (Customer)";

        ShowView("milestone");
    }

    private async Task HandleAdvanceStampAsync()
    {
        _activeLoyaltyCard ??= _store.Data.Accounts.FirstOrDefault(a => a.Role == UserRole.Customer);
        if (_activeLoyaltyCard is null)
        {
            return;
        }

        if (_currentUser is { Role: UserRole.Staff } && !_store.Data.AllowStaffStampOverride)
        {
            MessageBox.Show(
                "Staff stamp adjustment is currently disabled by Admin.",
                "Permission Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_activeLoyaltyCard.Stamps >= 20)
        {
            MessageBox.Show(
                "This loyalty card has already reached 20 / 20 stamps!",
                "Card Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        _activeLoyaltyCard.Stamps++;
        _store.AddLog(
            ActorName(),
            _activeLoyaltyCard.DisplayName,
            $"Advanced progress to {_activeLoyaltyCard.Stamps} / 20 stamps.");

        await SyncCustomerStampsAsync(_activeLoyaltyCard);
        RefreshMilestoneView();
        RefreshActivityGrid();
    }

    private async Task SyncCustomerStampsAsync(LoyaltyAccount account)
    {
        var (ok, error) = await _supabaseSync.UpdateStampsAsync(account.Username, account.Stamps);
        if (!ok)
        {
            var (upserted, upsertError) = await _supabaseSync.UpsertCustomerAsync(account.Username, account.DisplayName, account.Stamps);
            if (!upserted)
            {
                _store.AddLog("SupabaseSync", account.DisplayName, $"Stamp sync failed: {error} | {upsertError}");
            }
        }
    }

    private void RefreshMilestoneView()
    {
        string ownerName = _activeLoyaltyCard?.DisplayName ?? "Guest";
        int stamps = _activeLoyaltyCard?.Stamps ?? 0;

        _cardOwnerLabel.Text = $"Loyalty Card: {ownerName}";
        _cardCounterLabel.Text = $"Progress: {stamps} / 20 Stamps";
        _slotsGrid.Refresh();

        _rewardsFlow.Controls.Clear();
        foreach (var reward in _store.Data.Milestones.OrderBy(m => m.Slot))
        {
            bool unlocked = stamps >= reward.Slot;
            bool claimed = _activeLoyaltyCard?.ClaimedMilestones.Contains(reward.Slot) == true;

            var tile = new Panel
            {
                Width = 225,
                Height = 104,
                Margin = new Padding(0, 0, 10, 10),
                BackColor = claimed ? CafeTheme.WarmSand : (unlocked ? CafeTheme.CaramelSoft : CafeTheme.CardSurface),
                BorderStyle = BorderStyle.FixedSingle
            };

            var titleLbl = new Label
            {
                Text = $"Slot {reward.Slot}: {reward.Title}",
                Location = new Point(10, 8),
                Size = new Size(202, 34),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso
            };

            string statusText = claimed ? "Claimed" : (unlocked ? "Unlocked — Ready!" : $"Locked ({reward.Slot - stamps} more)");
            var statusLbl = new Label
            {
                Text = statusText,
                Location = new Point(10, 42),
                Size = new Size(202, 18),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = claimed ? CafeTheme.ClaimedSage : (unlocked ? CafeTheme.RibbonRed : CafeTheme.EspressoLight)
            };

            var claimBtn = new Button
            {
                Text = claimed ? "Claimed ✓" : "Claim Reward",
                Location = new Point(10, 64),
                Size = new Size(110, 28),
                Enabled = unlocked && !claimed && (_currentUser?.Role != UserRole.Staff || _store.Data.AllowStaffRewardClaim),
                FlatStyle = FlatStyle.Flat,
                BackColor = claimed ? CafeTheme.ClaimedSage : CafeTheme.Caramel,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            claimBtn.FlatAppearance.BorderColor = CafeTheme.Espresso;
            claimBtn.Click += (_, _) => HandleClaimReward(reward);

            tile.Controls.Add(titleLbl);
            tile.Controls.Add(statusLbl);
            tile.Controls.Add(claimBtn);
            _rewardsFlow.Controls.Add(tile);
        }

        _ = RefreshCustomerQrPassAsync();
    }

    private async Task RefreshCustomerQrPassAsync()
    {
        string customerKey = _activeLoyaltyCard?.Username ?? string.Empty;
        string fallbackName = _activeLoyaltyCard?.DisplayName ?? "Guest";
        int fallbackStamps = _activeLoyaltyCard?.Stamps ?? 0;

        CustomerMilestoneInfo info = await _milestoneQrHelper.GetReadOnlyMilestoneAsync(
            customerKey,
            fallbackName,
            fallbackStamps);

        if (IsDisposed)
        {
            return;
        }

        _milestoneUrlBox.Text = info.MilestoneUrl;
        _qrStatusLabel.Text = $"Customer QR View: {info.StatusText}";

        if (!string.IsNullOrWhiteSpace(info.QrImageUrl))
        {
            _qrPictureBox.LoadAsync(info.QrImageUrl);
        }
        else
        {
            _qrPictureBox.Image = null;
        }
    }

    private void HandleClaimReward(MilestoneReward reward)
    {
        if (_activeLoyaltyCard is null || _activeLoyaltyCard.Stamps < reward.Slot)
        {
            return;
        }

        if (!_activeLoyaltyCard.ClaimedMilestones.Contains(reward.Slot))
        {
            _activeLoyaltyCard.ClaimedMilestones.Add(reward.Slot);
            _store.AddLog(
                ActorName(),
                _activeLoyaltyCard.DisplayName,
                $"Claimed Slot {reward.Slot} reward: {reward.Title}.");
            RefreshMilestoneView();
            RefreshActivityGrid();
        }
    }

    private void RefreshAdminView()
    {
        var customers = _store.Data.Accounts.Where(a => a.Role == UserRole.Customer).ToList();
        _customerLookupCombo.DataSource = null;
        _customerLookupCombo.DisplayMember = nameof(LoyaltyAccount.DisplayName);
        _customerLookupCombo.DataSource = customers;
        RefreshLookupSummary();

        _milestonesGrid.DataSource = null;
        _milestonesGrid.DataSource = _store.Data.Milestones;

        RefreshActivityGrid();
    }

    private LoyaltyAccount? GetSelectedCustomer() => _customerLookupCombo.SelectedItem as LoyaltyAccount;

    private void RefreshLookupSummary()
    {
        if (GetSelectedCustomer() is { } cust)
        {
            _lookupStampsLabel.Text = $"Customer: {cust.DisplayName} (@{cust.Username}) — {cust.Stamps} / 20 Stamps";
        }
        else
        {
            _lookupStampsLabel.Text = "No customer selected.";
        }
    }

    private async Task AdjustSelectedCustomerStampsAsync(int delta)
    {
        if (GetSelectedCustomer() is not { } cust)
        {
            return;
        }

        cust.Stamps = Math.Clamp(cust.Stamps + delta, 0, 20);
        _store.AddLog(ActorName(), cust.DisplayName, $"Adjusted stamps by {delta:+#;-#;0} to {cust.Stamps} / 20.");
        await SyncCustomerStampsAsync(cust);

        if (_activeLoyaltyCard == cust)
        {
            RefreshMilestoneView();
        }
        RefreshLookupSummary();
        RefreshActivityGrid();
    }

    private async Task ResetSelectedCustomerStampsAsync()
    {
        if (GetSelectedCustomer() is not { } cust)
        {
            return;
        }

        cust.Stamps = 0;
        cust.ClaimedMilestones.Clear();
        _store.AddLog(ActorName(), cust.DisplayName, "Reset loyalty card to 0 / 20 stamps.");
        await SyncCustomerStampsAsync(cust);

        if (_activeLoyaltyCard == cust)
        {
            RefreshMilestoneView();
        }
        RefreshLookupSummary();
        RefreshActivityGrid();
    }

    private void RefreshActivityGrid()
    {
        _activityGrid.DataSource = null;
        _activityGrid.DataSource = _store.Data.Logs.ToList();
    }

    private string ActorName() => _currentUser?.DisplayName ?? "System";

    private static Panel CreateCardPanel() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = CafeTheme.CardSurface,
        Padding = new Padding(14),
        BorderStyle = BorderStyle.FixedSingle
    };

    private static Label CreateSectionTitle(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
        ForeColor = CafeTheme.Espresso,
        Margin = new Padding(0, 0, 0, 6)
    };

    private static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        ForeColor = CafeTheme.EspressoLight,
        Margin = new Padding(0, 6, 0, 2)
    };

    private static void StyleInput(TextBox box, bool isPassword)
    {
        box.Dock = DockStyle.Top;
        box.Font = new Font("Segoe UI", 9.5f);
        box.BackColor = Color.White;
        box.ForeColor = CafeTheme.Espresso;
        box.UseSystemPasswordChar = isPassword;
        box.Margin = new Padding(0, 0, 0, 6);
    }

    private static Button CreatePrimaryButton(string text)
    {
        var btn = new Button
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = CafeTheme.Caramel,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 6, 0, 6)
        };
        btn.FlatAppearance.BorderColor = CafeTheme.Espresso;
        return btn;
    }

    private static Button CreateSmallActionButton(string text, Action onClick)
    {
        var btn = new Button
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 4, 8, 4),
            FlatStyle = FlatStyle.Flat,
            BackColor = CafeTheme.WarmSand,
            ForeColor = CafeTheme.Espresso,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = CafeTheme.Espresso;
        btn.Click += (_, _) => onClick();
        return btn;
    }
}