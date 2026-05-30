namespace LibraryApp.Forms;

partial class LoginAttemptsForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        btnRefresh = new Button();
        dgv = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        SuspendLayout();
        btnRefresh.Location = new Point(12, 12); btnRefresh.Size = new Size(100, 30); btnRefresh.Text = "Обновить"; btnRefresh.Click += btnRefresh_Click;
        dgv.AllowUserToAddRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Location = new Point(12, 50); dgv.Size = new Size(860, 400);
        dgv.ReadOnly = true;
        ClientSize = new Size(886, 469);
        Controls.Add(dgv);
        Controls.Add(btnRefresh);
        Text = "Журнал входов";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
    }
    private Button btnRefresh;
    private DataGridView dgv;
}