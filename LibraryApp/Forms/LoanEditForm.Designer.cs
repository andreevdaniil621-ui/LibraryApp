namespace LibraryApp.Forms;

partial class LoanEditForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblBook = new Label();
        this.cbBook = new ComboBox();
        this.lblReader = new Label();
        this.cbReader = new ComboBox();
        this.lblLoanDate = new Label();
        this.dtpLoanDate = new DateTimePicker();
        this.lblDueDate = new Label();
        this.dtpDueDate = new DateTimePicker();
        this.lblStatus = new Label();
        this.txtStatus = new TextBox();
        this.btnSave = new Button();
        this.SuspendLayout();

        // lblBook
        this.lblBook.AutoSize = true;
        this.lblBook.Location = new Point(20, 20);
        this.lblBook.Size = new Size(45, 15);
        this.lblBook.Text = "Книга:";

        // cbBook
        this.cbBook.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cbBook.DisplayMember = "Title";
        this.cbBook.ValueMember = "Id";
        this.cbBook.Location = new Point(120, 17);
        this.cbBook.Size = new Size(250, 23);

        // lblReader
        this.lblReader.AutoSize = true;
        this.lblReader.Location = new Point(20, 55);
        this.lblReader.Size = new Size(65, 15);
        this.lblReader.Text = "Читатель:";

        // cbReader
        this.cbReader.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cbReader.DisplayMember = "FullName";
        this.cbReader.ValueMember = "Id";
        this.cbReader.Location = new Point(120, 52);
        this.cbReader.Size = new Size(250, 23);

        // lblLoanDate
        this.lblLoanDate.AutoSize = true;
        this.lblLoanDate.Location = new Point(20, 90);
        this.lblLoanDate.Size = new Size(83, 15);
        this.lblLoanDate.Text = "Дата выдачи:";

        // dtpLoanDate
        this.dtpLoanDate.Format = DateTimePickerFormat.Short;
        this.dtpLoanDate.Location = new Point(120, 87);
        this.dtpLoanDate.Size = new Size(120, 23);
        this.dtpLoanDate.Value = DateTime.Now;

        // lblDueDate
        this.lblDueDate.AutoSize = true;
        this.lblDueDate.Location = new Point(20, 125);
        this.lblDueDate.Size = new Size(93, 15);
        this.lblDueDate.Text = "Срок возврата:";

        // dtpDueDate
        this.dtpDueDate.Format = DateTimePickerFormat.Short;
        this.dtpDueDate.Location = new Point(120, 122);
        this.dtpDueDate.Size = new Size(120, 23);
        this.dtpDueDate.Value = DateTime.Now.AddDays(14);

        // lblStatus
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new Point(20, 160);
        this.lblStatus.Size = new Size(50, 15);
        this.lblStatus.Text = "Статус:";

        // txtStatus
        this.txtStatus.Location = new Point(120, 157);
        this.txtStatus.Size = new Size(120, 23);
        this.txtStatus.ReadOnly = true;

        // btnSave
        this.btnSave.Location = new Point(120, 200);
        this.btnSave.Size = new Size(100, 35);
        this.btnSave.Text = "Сохранить";
        this.btnSave.Click += this.BtnSave_Click;

        // LoanEditForm
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(420, 270);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.txtStatus);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.dtpDueDate);
        this.Controls.Add(this.lblDueDate);
        this.Controls.Add(this.dtpLoanDate);
        this.Controls.Add(this.lblLoanDate);
        this.Controls.Add(this.cbReader);
        this.Controls.Add(this.lblReader);
        this.Controls.Add(this.cbBook);
        this.Controls.Add(this.lblBook);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Выдача книги";
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblBook, lblReader, lblLoanDate, lblDueDate, lblStatus;
    private ComboBox cbBook, cbReader;
    private DateTimePicker dtpLoanDate, dtpDueDate;
    private TextBox txtStatus;
    private Button btnSave;
}