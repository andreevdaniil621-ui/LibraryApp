namespace LibraryApp.Forms;

partial class BookEditForm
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
        this.lblTitle = new Label();
        this.txtTitle = new TextBox();
        this.lblIsbn = new Label();
        this.txtIsbn = new TextBox();
        this.lblYear = new Label();
        this.nudYear = new NumericUpDown();
        this.lblQuantity = new Label();
        this.nudQuantity = new NumericUpDown();
        this.lblGenre = new Label();
        this.cbGenre = new ComboBox();
        this.lblPublisher = new Label();
        this.cbPublisher = new ComboBox();
        this.lblAuthors = new Label();
        this.clbAuthors = new CheckedListBox();
        this.btnSave = new Button();
        ((System.ComponentModel.ISupportInitialize)this.nudYear).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.nudQuantity).BeginInit();
        this.SuspendLayout();

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new Point(20, 20);
        this.lblTitle.Size = new Size(70, 15);
        this.lblTitle.Text = "Название:";

        // txtTitle
        this.txtTitle.Location = new Point(120, 17);
        this.txtTitle.Size = new Size(300, 23);
        this.txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // lblIsbn
        this.lblIsbn.AutoSize = true;
        this.lblIsbn.Location = new Point(20, 55);
        this.lblIsbn.Size = new Size(40, 15);
        this.lblIsbn.Text = "ISBN:";

        // txtIsbn
        this.txtIsbn.Location = new Point(120, 52);
        this.txtIsbn.Size = new Size(200, 23);

        // lblYear
        this.lblYear.AutoSize = true;
        this.lblYear.Location = new Point(20, 90);
        this.lblYear.Size = new Size(83, 15);
        this.lblYear.Text = "Год издания:";

        // nudYear
        this.nudYear.Location = new Point(120, 87);
        this.nudYear.Minimum = 1000;
        this.nudYear.Maximum = DateTime.Now.Year;
        this.nudYear.Value = 2000;
        this.nudYear.Size = new Size(100, 23);

        // lblQuantity
        this.lblQuantity.AutoSize = true;
        this.lblQuantity.Location = new Point(20, 125);
        this.lblQuantity.Size = new Size(75, 15);
        this.lblQuantity.Text = "Количество:";

        // nudQuantity
        this.nudQuantity.Location = new Point(120, 122);
        this.nudQuantity.Minimum = 1;
        this.nudQuantity.Maximum = 1000;
        this.nudQuantity.Value = 1;
        this.nudQuantity.Size = new Size(100, 23);

        // lblGenre
        this.lblGenre.AutoSize = true;
        this.lblGenre.Location = new Point(20, 160);
        this.lblGenre.Size = new Size(45, 15);
        this.lblGenre.Text = "Жанр:";

        // cbGenre
        this.cbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cbGenre.Location = new Point(120, 157);
        this.cbGenre.Size = new Size(200, 23);

        // lblPublisher
        this.lblPublisher.AutoSize = true;
        this.lblPublisher.Location = new Point(20, 195);
        this.lblPublisher.Size = new Size(86, 15);
        this.lblPublisher.Text = "Издательство:";

        // cbPublisher
        this.cbPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cbPublisher.Location = new Point(120, 192);
        this.cbPublisher.Size = new Size(200, 23);

        // lblAuthors
        this.lblAuthors.AutoSize = true;
        this.lblAuthors.Location = new Point(20, 230);
        this.lblAuthors.Size = new Size(55, 15);
        this.lblAuthors.Text = "Авторы:";

        // clbAuthors
        this.clbAuthors.CheckOnClick = true;
        this.clbAuthors.Location = new Point(120, 227);
        this.clbAuthors.Size = new Size(300, 120);
        this.clbAuthors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // btnSave
        this.btnSave.Location = new Point(120, 370);
        this.btnSave.Size = new Size(100, 35);
        this.btnSave.Text = "Сохранить";
        this.btnSave.Click += this.BtnSave_Click;

        // BookEditForm
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(450, 430);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.clbAuthors);
        this.Controls.Add(this.lblAuthors);
        this.Controls.Add(this.cbPublisher);
        this.Controls.Add(this.lblPublisher);
        this.Controls.Add(this.cbGenre);
        this.Controls.Add(this.lblGenre);
        this.Controls.Add(this.nudQuantity);
        this.Controls.Add(this.lblQuantity);
        this.Controls.Add(this.nudYear);
        this.Controls.Add(this.lblYear);
        this.Controls.Add(this.txtIsbn);
        this.Controls.Add(this.lblIsbn);
        this.Controls.Add(this.txtTitle);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Книга";
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        ((System.ComponentModel.ISupportInitialize)this.nudYear).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.nudQuantity).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label lblTitle, lblIsbn, lblYear, lblQuantity, lblGenre, lblPublisher, lblAuthors;
    private TextBox txtTitle, txtIsbn;
    private NumericUpDown nudYear, nudQuantity;
    private ComboBox cbGenre, cbPublisher;
    private CheckedListBox clbAuthors;
    private Button btnSave;
}