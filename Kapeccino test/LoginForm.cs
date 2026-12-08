
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kapeccino_test
{
    public partial class LoginForm : Form
    {
        private TextBox usernameBox = null!;
        private TextBox passwordBox = null!;
        private Label statusLabel = null!;
        private TextBox signupNameBox = null!;
        private TextBox signupUsernameBox = null!;
        private TextBox signupPasswordBox = null!;

        private readonly LoyaltyStore _store;

        public LoginForm(LoyaltyStore store)
        {
            InitializeComponent();

            _store = store;

            Text = "Kapeccino's Adventure - Login";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 600);
            MinimumSize = new Size(760, 500);

            BackColor = CafeTheme.CreamBackground;
            ForeColor = CafeTheme.Espresso;

            BuildLoginScreen();
        }

        private void BuildLoginScreen()
        {
            Controls.Clear();
            // Main container
            Panel mainPanel = new Panel
            {
                Size = new Size(420, 430),
                BackColor = CafeTheme.CardSurface,
                Padding = new Padding(30),
                Anchor = AnchorStyles.None  
            };

            Controls.Add(mainPanel);

            // Center the panel
            mainPanel.Location = new Point(
                (ClientSize.Width - mainPanel.Width) / 2,
                (ClientSize.Height - mainPanel.Height) / 2
            );

            // Title
            Label titleLabel = new Label
            {
                Text = "☕ KAPECCINO'S ADVENTURE",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 55
            };

            mainPanel.Controls.Add(titleLabel);

            // Subtitle
            Label subtitleLabel = new Label
            {
                Text = "Welcome back! Please sign in.",
                Font = new Font("Segoe UI", 10),
                ForeColor = CafeTheme.EspressoLight,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            mainPanel.Controls.Add(subtitleLabel);

            // Username label
            Label usernameLabel = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso,
                Location = new Point(30, 130),
                AutoSize = true
            };

            mainPanel.Controls.Add(usernameLabel);

            // Username input
            usernameBox = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(30, 160),
                Size = new Size(340, 35),
                BackColor = CafeTheme.CreamBackground,
                ForeColor = CafeTheme.Espresso
            };

            mainPanel.Controls.Add(usernameBox);

            // Password label
            Label passwordLabel = new Label
            {
                Text = "PIN / Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso,
                Location = new Point(30, 215),
                AutoSize = true
            };

            mainPanel.Controls.Add(passwordLabel);

            // Password input
            passwordBox = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(30, 245),
                Size = new Size(340, 35),
                BackColor = CafeTheme.CreamBackground,
                ForeColor = CafeTheme.Espresso,
                UseSystemPasswordChar = true
            };

            mainPanel.Controls.Add(passwordBox);

            // Login button
            Button loginButton = new Button
            {
                Text = "LOG IN TO ADVENTURE",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 305),
                Size = new Size(340, 42),
                BackColor = CafeTheme.Espresso,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            loginButton.FlatAppearance.BorderSize = 0;

            mainPanel.Controls.Add(loginButton);

            loginButton.Click += (_, _) => HandleLogin();

            Button signupButton = new Button
            {
                Text = "CREATE AN ACCOUNT",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(30, 350),
                Size = new Size(340, 38),
                BackColor = CafeTheme.Caramel,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            signupButton.FlatAppearance.BorderSize = 0;

            mainPanel.Controls.Add(signupButton);
            signupButton.Click += (_, _) => BuildSignupScreen();

            // Status message
            statusLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = CafeTheme.RibbonRed,
                Location = new Point(30, 360),
                Size = new Size(340, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            mainPanel.Controls.Add(statusLabel);
       
        }


        private void BuildSignupScreen()
        {
            Controls.Clear();

            Panel signupPanel = new Panel
            {
                Size = new Size(420, 480),
                BackColor = CafeTheme.CardSurface,
                Padding = new Padding(30)
            };

            Controls.Add(signupPanel);

            signupPanel.Location = new Point(
                (ClientSize.Width - signupPanel.Width) / 2,
                (ClientSize.Height - signupPanel.Height) / 2
            );

            Label titleLabel = new Label
            {
                Text = "CREATE YOUR ACCOUNT",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso,
                Location = new Point(30, 25),
                Size = new Size(340, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            signupPanel.Controls.Add(titleLabel);

            Label nameLabel = new Label
            {
                Text = "Full Name",
                Location = new Point(30, 85),
                AutoSize = true
            };

            signupPanel.Controls.Add(nameLabel);

            signupNameBox = new TextBox
            {
                Location = new Point(30, 110),
                Size = new Size(340, 32)
            };

            signupPanel.Controls.Add(signupNameBox);

            Label usernameLabel = new Label
            {
                Text = "Username",
                Location = new Point(30, 165),
                AutoSize = true
            };

            signupPanel.Controls.Add(usernameLabel);

            signupUsernameBox = new TextBox
            {
                Location = new Point(30, 190),
                Size = new Size(340, 32)
            };

            signupPanel.Controls.Add(signupUsernameBox);

            Label passwordLabel = new Label
            {
                Text = "Password / PIN",
                Location = new Point(30, 245),
                AutoSize = true
            };

            signupPanel.Controls.Add(passwordLabel);

            signupPasswordBox = new TextBox
            {
                Location = new Point(30, 270),
                Size = new Size(340, 32),
                UseSystemPasswordChar = true
            };

            signupPanel.Controls.Add(signupPasswordBox);

            Button createButton = new Button
            {
                Text = "CREATE ACCOUNT",
                Location = new Point(30, 330),
                Size = new Size(340, 40),
                BackColor = CafeTheme.Espresso,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            createButton.FlatAppearance.BorderSize = 0;

            signupPanel.Controls.Add(createButton);
            createButton.Click += (_, _) => HandleSignup();

            Button backButton = new Button
            {
                Text = "BACK TO LOGIN",
                Location = new Point(30, 385),
                Size = new Size(340, 35),
                BackColor = CafeTheme.WarmSand,
                ForeColor = CafeTheme.Espresso,
                FlatStyle = FlatStyle.Flat
            };

            backButton.FlatAppearance.BorderSize = 0;

            signupPanel.Controls.Add(backButton);
            backButton.Click += (_, _) => BuildLoginScreen();
        }


        private void HandleLogin()
        {
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text.Trim();

            var account = _store.Data.Accounts.FirstOrDefault(a =>
                a.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                a.PinOrPassword == password);

            if (account == null)
            {
                statusLabel.Text = "Invalid username or PIN/password.";
                return;
            }

            _store.AddLog(
                account.DisplayName,
                account.DisplayName,
                "Signed into Kapeccino's Adventure."
            );

            Hide();

            using (MainForm main = new MainForm(_store, account))
            {
                main.ShowDialog();
            }

            Close();
        }

        private void HandleSignup()
        {
            string name = signupNameBox.Text.Trim();
            string username = signupUsernameBox.Text.Trim();
            string password = signupPasswordBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            bool usernameExists = _store.Data.Accounts.Any(a =>
                a.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (usernameExists)
            {
                MessageBox.Show("That username is already taken. Please choose another.");
                return;
            }

            LoyaltyAccount newAccount = new LoyaltyAccount
            {
                DisplayName = name,
                Username = username,
                PinOrPassword = password,
                Role = UserRole.Customer,
                Stamps = 0
            };

            _store.Data.Accounts.Add(newAccount);
            _store.Save();

            MessageBox.Show(
                "Your account has been created successfully! You can now log in.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            BuildLoginScreen();
        }
    }   
}
