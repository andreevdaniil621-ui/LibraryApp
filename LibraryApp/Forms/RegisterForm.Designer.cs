namespace LibraryApp.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblFullName = new Label();
        lblLogin = new Label();
        lblPassword = new Label();
        lblConfirm = new Label();
        txtFullName = new TextBox();
        txtLogin = new TextBox();
        txtPassword = new TextBox();
        txtConfirmPassword = new TextBox();
        btnRegister = new Button();
        SuspendLayout();

        lblFullName.AutoSize = true; lblFullName.Location = new Point(68, 45); lblFullName.Text = "ФИО";
        lblLogin.AutoSize = true; lblLogin.Location = new Point(53, 84); lblLogin.Text = "Логин";
        lblPassword.AutoSize = true; lblPassword.Location = new Point(53, 127); lblPassword.Text = "Пароль";
        lblConfirm.AutoSize = true; lblConfirm.Location = new Point(34, 173); lblConfirm.Text = "Подтверждение";

        txtFullName.Location = new Point(149, 42); txtFullName.Size = new Size(100, 23);
        txtLogin.Location = new Point(149, 81); txtLogin.Size = new Size(100, 23);
        txtPassword.Location = new Point(149, 124); txtPassword.Size = new Size(100, 23); txtPassword.UseSystemPasswordChar = true;
        txtConfirmPassword.Location = new Point(149, 170); txtConfirmPassword.Size = new Size(100, 23); txtConfirmPassword.UseSystemPasswordChar = true;

        btnRegister.Location = new Point(118, 242); btnRegister.Size = new Size(131, 23); btnRegister.Text = "Зарегистрироваться";
        btnRegister.Click += btnRegister_Click;

        ClientSize = new Size(800, 450);
        Controls.Add(btnRegister);
        Controls.Add(txtConfirmPassword);
        Controls.Add(txtPassword);
        Controls.Add(txtLogin);
        Controls.Add(txtFullName);
        Controls.Add(lblConfirm);
        Controls.Add(lblPassword);
        Controls.Add(lblLogin);
        Controls.Add(lblFullName);
        Name = "RegisterForm";
        Text = "Регистрация";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblFullName, lblLogin, lblPassword, lblConfirm;
    private TextBox txtFullName, txtLogin, txtPassword, txtConfirmPassword;
    private Button btnRegister;
}