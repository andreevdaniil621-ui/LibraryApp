namespace LibraryApp.Forms;

partial class LoansForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnExport = new Button();
        btnReturn = new Button();
        dgv = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        SuspendLayout();

        txtSearch.Location = new Point(12, 12); txtSearch.Size = new Size(200, 23);
        btnSearch.Location = new Point(220, 10); btnSearch.Size = new Size(75, 23); btnSearch.Text = "Поиск"; btnSearch.Click += btnSearch_Click;
        btnAdd.Location = new Point(320, 10); btnAdd.Size = new Size(75, 23); btnAdd.Text = "Выдать"; btnAdd.Click += btnAdd_Click;
        btnEdit.Location = new Point(430, 10); btnEdit.Size = new Size(75, 23); btnEdit.Text = "Изменить"; btnEdit.Click += btnEdit_Click;
        btnDelete.Location = new Point(540, 10); btnDelete.Size = new Size(75, 23); btnDelete.Text = "Удалить"; btnDelete.Click += btnDelete_Click;
        btnReturn.Location = new Point(650, 10); btnReturn.Size = new Size(75, 23); btnReturn.Text = "Вернуть"; btnReturn.Click += btnReturn_Click;
        btnExport.Location = new Point(740, 10); btnExport.Size = new Size(75, 23); btnExport.Text = "Экспорт CSV"; btnExport.Click += btnExport_Click;

        dgv.AllowUserToAddRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Location = new Point(12, 50); dgv.Size = new Size(830, 400);
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        ClientSize = new Size(860, 471);
        Controls.Add(dgv);
        Controls.Add(btnExport);
        Controls.Add(btnReturn);
        Controls.Add(btnDelete);
        Controls.Add(btnEdit);
        Controls.Add(btnAdd);
        Controls.Add(btnSearch);
        Controls.Add(txtSearch);
        Text = "Выдача книг";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private TextBox txtSearch;
    private Button btnSearch, btnAdd, btnEdit, btnDelete, btnExport, btnReturn;
    private DataGridView dgv;
}