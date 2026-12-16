using System.Drawing;

namespace Maison;

public sealed class LoginForm : Form
{
    public Session? User { get; private set; }

    public LoginForm(Database db)
    {
        Text = "MAISON | Restaurant Management";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(800, 460);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 11);
        BackColor = Theme.Cream;

        var auth = new AuthService(db);
        bool setup = db.Scalar("SELECT COUNT(*) FROM Users") == 0;

        var branding = new Panel {
            Dock = DockStyle.Left,
            Width = 320,
            BackColor = Theme.Wine
        };

        var brandName = new Label {
            Text = "M A I S O N",
            Font = new Font("Georgia", 27),
            ForeColor = Color.White,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 120),
            Size = new Size(320, 65)
        };

        var brandSubtitle = new Label {
            Text = "RESTAURANT MANAGEMENT",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(220, 192, 150),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 190),
            Size = new Size(320, 30)
        };

        var tagline = new Label {
            Text = "Serve better.\nManage smarter.",
            Font = new Font("Georgia", 16),
            ForeColor = Theme.Cream,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 250),
            Size = new Size(320, 90)
        };

        branding.Controls.Add(brandName);
        branding.Controls.Add(brandSubtitle);
        branding.Controls.Add(tagline);

        var panel = new FlowLayoutPanel {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(42, 32, 25, 15),
            BackColor = Theme.Cream
        };

        panel.Controls.Add(new Label {
            Text = setup ? "Get started" : "Welcome back",
            Font = new Font("Georgia", 24),
            ForeColor = Theme.Wine,
            AutoSize = true
        });

        panel.Controls.Add(new Label {
            Text = setup
                ? "Create your administrator account."
                : "Sign in to your restaurant workspace.",
            ForeColor = Theme.Olive,
            AutoSize = true,
            Margin = new Padding(3, 8, 3, 22)
        });

        var username = new TextBox {
            Width = 375,
            Font = new Font("Segoe UI", 12),
            PlaceholderText = "Enter your username",
            MaxLength = 40
        };

        var password = new TextBox {
            Width = 375,
            Font = new Font("Segoe UI", 12),
            PlaceholderText = "Enter your password",
            UseSystemPasswordChar = true
        };

        panel.Controls.Add(new Label {
            Text = "USERNAME",
            ForeColor = Theme.Wine,
            AutoSize = true
        });

        panel.Controls.Add(username);

        panel.Controls.Add(new Label {
            Text = "PASSWORD",
            ForeColor = Theme.Wine,
            AutoSize = true,
            Margin = new Padding(3, 14, 3, 3)
        });

        panel.Controls.Add(password);

        var showPassword = new CheckBox {
            Text = "Show password",
            AutoSize = true,
            ForeColor = Theme.Olive,
            Margin = new Padding(3, 8, 3, 8)
        };

        showPassword.CheckedChanged += (_, _) =>
            password.UseSystemPasswordChar = !showPassword.Checked;

        panel.Controls.Add(showPassword);

        var submit = Theme.Button(
            setup ? "CREATE ACCOUNT" : "SIGN IN",
            () =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username.Text))
                    {
                        username.Focus();
                        throw new ArgumentException(
                            "Please enter your username.");
                    }

                    if (string.IsNullOrEmpty(password.Text))
                    {
                        password.Focus();
                        throw new ArgumentException(
                            "Please enter your password.");
                    }

                    if (setup)
                    {
                        auth.AddUser(
                            username.Text,
                            password.Text,
                            "Admin");

                        setup = false;
                    }

                    User = auth.Login(
                        username.Text,
                        password.Text);

                    if (User is null)
                        throw new ArgumentException(
                            "Incorrect username or password.");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Maison | Sign in",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            });

        submit.AutoSize = false;
        submit.Size = new Size(375, 46);
        submit.Margin = new Padding(3, 10, 3, 12);

        panel.Controls.Add(submit);

        panel.Controls.Add(new Label {
            Text = "MAISON  |  Secure staff workspace",
            ForeColor = Theme.Olive,
            Font = new Font("Segoe UI", 9),
            AutoSize = true
        });

        Controls.Add(panel);
        Controls.Add(branding);

        AcceptButton = submit;
        Shown += (_, _) => username.Focus();

        KeyPreview = true;

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        };
    }
}
