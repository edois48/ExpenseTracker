namespace ExpenseTracker;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        monthPicker = new DateTimePicker();
        datePicker = new DateTimePicker();
        typePicker = new ComboBox();
        categoryPicker = new ComboBox();
        amountPicker = new NumericUpDown();
        descriptionBox = new TextBox();
        saveButton = new Button();
        deleteButton = new Button();
        expenseGrid = new DataGridView();
        incomeLabel = new Label();
        expenseLabel = new Label();
        balanceLabel = new Label();
        var monthLabel = new Label();
        var dateLabel = new Label();
        var typeLabel = new Label();
        var categoryLabel = new Label();
        var amountLabel = new Label();
        var descriptionLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)expenseGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)amountPicker).BeginInit();
        SuspendLayout();

        monthLabel.Text = "Ay";
        monthLabel.Location = new Point(12, 12);
        monthLabel.AutoSize = true;
        monthPicker.Format = DateTimePickerFormat.Custom;
        monthPicker.CustomFormat = "MMMM yyyy";
        monthPicker.Location = new Point(12, 32);
        monthPicker.Size = new Size(180, 27);
        monthPicker.ValueChanged += (_, _) => RefreshData();

        dateLabel.Text = "Tarih";
        dateLabel.Location = new Point(210, 12);
        dateLabel.AutoSize = true;
        datePicker.Location = new Point(210, 32);
        datePicker.Size = new Size(180, 27);

        typeLabel.Text = "Tür";
        typeLabel.Location = new Point(410, 12);
        typeLabel.AutoSize = true;
        typePicker.Location = new Point(410, 32);
        typePicker.Size = new Size(150, 27);
        typePicker.DropDownStyle = ComboBoxStyle.DropDownList;
        typePicker.Items.AddRange(["Gider", "Gelir"]);

        categoryLabel.Text = "Kategori";
        categoryLabel.Location = new Point(580, 12);
        categoryLabel.AutoSize = true;
        categoryPicker.Location = new Point(580, 32);
        categoryPicker.Size = new Size(180, 27);
        categoryPicker.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryPicker.Items.AddRange([
            "Yemek", "Ulaşım", "Kira", "Faturalar", "Sağlık",
            "Eğitim", "Alışveriş", "Eğlence", "Maaş", "Diğer"
        ]);

        amountLabel.Text = "Tutar";
        amountLabel.Location = new Point(12, 72);
        amountLabel.AutoSize = true;
        amountPicker.Location = new Point(12, 92);
        amountPicker.Size = new Size(180, 27);
        amountPicker.DecimalPlaces = 2;
        amountPicker.Maximum = 100000000;

        descriptionLabel.Text = "Açıklama";
        descriptionLabel.Location = new Point(210, 72);
        descriptionLabel.AutoSize = true;
        descriptionBox.Location = new Point(210, 92);
        descriptionBox.Size = new Size(350, 27);

        saveButton.Text = "Kaydet";
        saveButton.Location = new Point(580, 88);
        saveButton.Size = new Size(85, 32);
        saveButton.Click += SaveExpense;

        deleteButton.Text = "Sil";
        deleteButton.Location = new Point(675, 88);
        deleteButton.Size = new Size(85, 32);
        deleteButton.Click += DeleteExpense;

        incomeLabel.Location = new Point(12, 130);
        incomeLabel.AutoSize = true;
        expenseLabel.Location = new Point(210, 130);
        expenseLabel.AutoSize = true;
        balanceLabel.Location = new Point(410, 130);
        balanceLabel.AutoSize = true;

        expenseGrid.Location = new Point(12, 160);
        expenseGrid.Size = new Size(748, 278);
        expenseGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        expenseGrid.AllowUserToAddRows = false;
        expenseGrid.AllowUserToDeleteRows = false;
        expenseGrid.ReadOnly = true;
        expenseGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        expenseGrid.MultiSelect = false;
        expenseGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        expenseGrid.CellMouseClick += SelectExpense;

        Controls.AddRange([
            monthLabel, monthPicker, dateLabel, datePicker, typeLabel, typePicker,
            categoryLabel, categoryPicker, amountLabel, amountPicker,
            descriptionLabel, descriptionBox, saveButton, deleteButton,
            incomeLabel, expenseLabel, balanceLabel, expenseGrid
        ]);

        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(772, 450);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kişisel Harcama Takibi";

        ((System.ComponentModel.ISupportInitialize)amountPicker).EndInit();
        ((System.ComponentModel.ISupportInitialize)expenseGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DateTimePicker monthPicker;
    private DateTimePicker datePicker;
    private ComboBox typePicker;
    private ComboBox categoryPicker;
    private NumericUpDown amountPicker;
    private TextBox descriptionBox;
    private Button saveButton;
    private Button deleteButton;
    private DataGridView expenseGrid;
    private Label incomeLabel;
    private Label expenseLabel;
    private Label balanceLabel;
}
