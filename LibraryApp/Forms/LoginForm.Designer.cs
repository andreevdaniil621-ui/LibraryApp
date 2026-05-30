namespace LibraryApp.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblLogin = new Label();
        lblPassword = new Label();
        lblCaptcha = new Label();
        txtLogin = new TextBox();
        txtPassword = new TextBox();
        txtCaptcha = new TextBox();
        btnLogin = new Button();
        btnRegister = new Button();
        SuspendLayout();

        lblLogin.AutoSize = true; lblLogin.Location = new Point(30, 30); lblLogin.Text = "Логин";
        lblPassword.AutoSize = true; lblPassword.Location = new Point(30, 70); lblPassword.Text = "Пароль";
        lblCaptcha.AutoSize = true; lblCaptcha.Location = new Point(30, 110); lblCaptcha.Text = "CAPTCHA";
        txtLogin.Location = new Point(120, 27); txtLogin.Size = new Size(180, 23);
        txtPassword.Location = new Point(120, 67); txtPassword.Size = new Size(180, 23); txtPassword.UseSystemPasswordChar = true;
        txtCaptcha.Location = new Point(230, 107); txtCaptcha.Size = new Size(70, 23);
        btnLogin.Location = new Point(120, 160); btnLogin.Size = new Size(100, 30); btnLogin.Text = "Войти"; btnLogin.Click += btnLogin_Click;
        btnRegister.Location = new Point(230, 160); btnRegister.Size = new Size(100, 30); btnRegister.Text = "Регистрация"; btnRegister.Click += btnRegister_Click;

        ClientSize = new Size(800, 450);
        Controls.Add(btnRegister);
        Controls.Add(btnLogin);
        Controls.Add(txtCaptcha);
        Controls.Add(txtPassword);
        Controls.Add(txtLogin);
        Controls.Add(lblCaptcha);
        Controls.Add(lblPassword);
        Controls.Add(lblLogin);
        Text = "Вход в библиотеку";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblLogin, lblPassword, lblCaptcha;
    private TextBox txtLogin, txtPassword, txtCaptcha;
    private Button btnLogin, btnRegister;
}