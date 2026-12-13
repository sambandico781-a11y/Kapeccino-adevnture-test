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
            _store = store ?? throw new ArgumentNullException(nameof(store));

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

            Panel mainPanel = new Panel
            {
                Size = new Size(420, 465),
                BackColor = CafeTheme.CardSurface,
                Padding = new Padding(30),
                Anchor = AnchorStyles.None
            };

            Controls.Add(mainPanel);

            mainPanel.Location = new Point(
                (ClientSize.Width - mainPanel.Width) / 2,
                (ClientSize.Height - mainPanel.Height) / 2
            );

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

            Label usernameLabel = new Label
            {
                Text = "Username or Full Name",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso,
                Location = new Point(30, 125),
                AutoSize = true
            };

            mainPanel.Controls.Add(usernameLabel);

            usernameBox = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(30, 152),
                Size = new Size(340, 35),
                BackColor = CafeTheme.CreamBackground,
                ForeColor = CafeTheme.Espresso
            };

            mainPanel.Controls.Add(usernameBox);

            Label passwordLabel = new Label
            {
                Text = "PIN / Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = CafeTheme.Espresso,
                Location = new Point(30, 202),
                AutoSize = true
            };

            mainPanel.Controls.Add(passwordLabel);

            passwordBox = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(30, 229),
                Size = new Size(340, 35),
                BackColor = CafeTheme.CreamBackground,
                ForeColor = CafeTheme.Espresso,
                UseSystemPasswordChar = true
            };

            mainPanel.Controls.Add(passwordBox);

            statusLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = CafeTheme.RibbonRed,
                Location = new Point(30, 270),
                Size = new Size(340, 26),
                TextAlign = ContentAlignment.MiddleCenter
            };

            mainPanel.Controls.Add(statusLabel);

            Button loginButton = new Button
            {
                Text = "LOG IN TO ADVENTURE",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 304),
                Size = new Size(340, 42),
                BackColor = CafeTheme.Espresso,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += (_, _) => HandleLogin();
            mainPanel.Controls.Add(loginButton);

            Button signupButton = new Button
            {
                Text = "CREATE AN ACCOUNT",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(30, 356),
                Size = new Size(340, 38),
                BackColor = CafeTheme.Caramel,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            signupButton.FlatAppearance.BorderSize = 0;
            signupButton.Click += (_, _) => BuildSignupScreen();
            mainPanel.Controls.Add(signupButton);

            AcceptButton = loginButton;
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
            createButton.Click += (_, _) => HandleSignup();
            signupPanel.Controls.Add(createButton);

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
            backButton.Click += (_, _) => BuildLoginScreen();
            signupPanel.Controls.Add(backButton);

            AcceptButton = createButton;
        }

        private void HandleLogin()
        {
            string identifier = usernameBox.Text.Trim();
            string password = passwordBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            {
                statusLabel.Text = "Please enter your username or full name and PIN/password.";
                passwordBox.Clear();
                return;
            }

            var accounts = _store.Data?.Accounts;
            if (accounts == null || accounts.Count == 0)
            {
                statusLabel.Text = "No accounts found. Please create an account first.";
                passwordBox.Clear();
                return;
            }

            var account =
                accounts.FirstOrDefault(a =>
                    !string.IsNullOrWhiteSpace(a.Username) &&
                    a.Username.Equals(identifier, StringComparison.OrdinalIgnoreCase) &&
                    (a.PinOrPassword ?? string.Empty) == password)
                ?? accounts.FirstOrDefault(a =>
                    !string.IsNullOrWhiteSpace(a.DisplayName) &&
                    a.DisplayName.Equals(identifier, StringComparison.OrdinalIgnoreCase) &&
                    (a.PinOrPassword ?? string.Empty) == password);

            if (account == null)
            {
                statusLabel.Text = "Invalid username/full name or PIN/password.";
                passwordBox.Clear();
                passwordBox.Focus();
                return;
            }

            statusLabel.Text = "";
            passwordBox.Clear();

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

            bool usernameExists = (_store.Data?.Accounts).Any(a =>
                !string.IsNullOrWhiteSpace(a.Username) &&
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

            _store.Data!.Accounts.Add(newAccount);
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