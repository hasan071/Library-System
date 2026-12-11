namespace Library
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.title = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblBorrowedCard = new System.Windows.Forms.Panel();
            this.lblBorrowedCount = new System.Windows.Forms.Label();
            this.lblBorrowedTitle = new System.Windows.Forms.Label();
            this.lblAvailableCopiesCard = new System.Windows.Forms.Panel();
            this.lblAvailableCopiesCount = new System.Windows.Forms.Label();
            this.lblAvailableCopiesTitle = new System.Windows.Forms.Label();
            this.lblTotalBooksCard = new System.Windows.Forms.Panel();
            this.lblTotalBooksCount = new System.Windows.Forms.Label();
            this.lblTotalBooksTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.lblBookList = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClearFields = new System.Windows.Forms.Button();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDownCopies = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxAuthor = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxBookTitle = new System.Windows.Forms.TextBox();
            this.lblBookDetails = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.comboBoxCategoryBorrower = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxNameBorrower = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnDel = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.textBoxAuthorBorrow = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxBookTitleBorrower = new System.Windows.Forms.TextBox();
            this.checkBoxDelete = new System.Windows.Forms.CheckBox();
            this.title.SuspendLayout();
            this.lblBorrowedCard.SuspendLayout();
            this.lblAvailableCopiesCard.SuspendLayout();
            this.lblTotalBooksCard.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCopies)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // title
            // 
            this.title.BackColor = System.Drawing.Color.Navy;
            this.title.Controls.Add(this.label2);
            this.title.Controls.Add(this.label1);
            this.title.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.title.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.title.Location = new System.Drawing.Point(0, 12);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(1087, 62);
            this.title.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(364, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "label2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(359, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Library Management System";
            // 
            // lblBorrowedCard
            // 
            this.lblBorrowedCard.BackColor = System.Drawing.Color.White;
            this.lblBorrowedCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.lblBorrowedCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBorrowedCard.Controls.Add(this.lblBorrowedCount);
            this.lblBorrowedCard.Controls.Add(this.lblBorrowedTitle);
            this.lblBorrowedCard.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblBorrowedCard.Location = new System.Drawing.Point(32, 90);
            this.lblBorrowedCard.Name = "lblBorrowedCard";
            this.lblBorrowedCard.Size = new System.Drawing.Size(281, 82);
            this.lblBorrowedCard.TabIndex = 2;
            // 
            // lblBorrowedCount
            // 
            this.lblBorrowedCount.AutoSize = true;
            this.lblBorrowedCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.lblBorrowedCount.ForeColor = System.Drawing.Color.Red;
            this.lblBorrowedCount.Location = new System.Drawing.Point(219, 36);
            this.lblBorrowedCount.Name = "lblBorrowedCount";
            this.lblBorrowedCount.Size = new System.Drawing.Size(40, 44);
            this.lblBorrowedCount.TabIndex = 1;
            this.lblBorrowedCount.Text = "0";
            // 
            // lblBorrowedTitle
            // 
            this.lblBorrowedTitle.AutoSize = true;
            this.lblBorrowedTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblBorrowedTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblBorrowedTitle.Location = new System.Drawing.Point(3, 9);
            this.lblBorrowedTitle.Name = "lblBorrowedTitle";
            this.lblBorrowedTitle.Size = new System.Drawing.Size(149, 24);
            this.lblBorrowedTitle.TabIndex = 0;
            this.lblBorrowedTitle.Text = "Books Borrowed";
            // 
            // lblAvailableCopiesCard
            // 
            this.lblAvailableCopiesCard.BackColor = System.Drawing.Color.White;
            this.lblAvailableCopiesCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.lblAvailableCopiesCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAvailableCopiesCard.Controls.Add(this.lblAvailableCopiesCount);
            this.lblAvailableCopiesCard.Controls.Add(this.lblAvailableCopiesTitle);
            this.lblAvailableCopiesCard.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblAvailableCopiesCard.Location = new System.Drawing.Point(405, 90);
            this.lblAvailableCopiesCard.Name = "lblAvailableCopiesCard";
            this.lblAvailableCopiesCard.Size = new System.Drawing.Size(281, 82);
            this.lblAvailableCopiesCard.TabIndex = 3;
            // 
            // lblAvailableCopiesCount
            // 
            this.lblAvailableCopiesCount.AutoSize = true;
            this.lblAvailableCopiesCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.lblAvailableCopiesCount.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblAvailableCopiesCount.Location = new System.Drawing.Point(227, 36);
            this.lblAvailableCopiesCount.Name = "lblAvailableCopiesCount";
            this.lblAvailableCopiesCount.Size = new System.Drawing.Size(40, 44);
            this.lblAvailableCopiesCount.TabIndex = 5;
            this.lblAvailableCopiesCount.Text = "0";
            this.lblAvailableCopiesCount.Click += new System.EventHandler(this.lblAvailableCopiesCount_Click);
            // 
            // lblAvailableCopiesTitle
            // 
            this.lblAvailableCopiesTitle.AutoSize = true;
            this.lblAvailableCopiesTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblAvailableCopiesTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblAvailableCopiesTitle.Location = new System.Drawing.Point(3, 9);
            this.lblAvailableCopiesTitle.Name = "lblAvailableCopiesTitle";
            this.lblAvailableCopiesTitle.Size = new System.Drawing.Size(150, 24);
            this.lblAvailableCopiesTitle.TabIndex = 4;
            this.lblAvailableCopiesTitle.Text = "Available Copies";
            // 
            // lblTotalBooksCard
            // 
            this.lblTotalBooksCard.BackColor = System.Drawing.Color.White;
            this.lblTotalBooksCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.lblTotalBooksCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalBooksCard.Controls.Add(this.lblTotalBooksCount);
            this.lblTotalBooksCard.Controls.Add(this.lblTotalBooksTitle);
            this.lblTotalBooksCard.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblTotalBooksCard.Location = new System.Drawing.Point(777, 90);
            this.lblTotalBooksCard.Name = "lblTotalBooksCard";
            this.lblTotalBooksCard.Size = new System.Drawing.Size(281, 82);
            this.lblTotalBooksCard.TabIndex = 3;
            // 
            // lblTotalBooksCount
            // 
            this.lblTotalBooksCount.AutoSize = true;
            this.lblTotalBooksCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.lblTotalBooksCount.ForeColor = System.Drawing.Color.Teal;
            this.lblTotalBooksCount.Location = new System.Drawing.Point(223, 37);
            this.lblTotalBooksCount.Name = "lblTotalBooksCount";
            this.lblTotalBooksCount.Size = new System.Drawing.Size(40, 44);
            this.lblTotalBooksCount.TabIndex = 4;
            this.lblTotalBooksCount.Text = "0";
            // 
            // lblTotalBooksTitle
            // 
            this.lblTotalBooksTitle.AutoSize = true;
            this.lblTotalBooksTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblTotalBooksTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTotalBooksTitle.Location = new System.Drawing.Point(3, 9);
            this.lblTotalBooksTitle.Name = "lblTotalBooksTitle";
            this.lblTotalBooksTitle.Size = new System.Drawing.Size(108, 24);
            this.lblTotalBooksTitle.TabIndex = 5;
            this.lblTotalBooksTitle.Text = "Total Books";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnDel);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.textBoxSearch);
            this.panel1.Controls.Add(this.lblBookList);
            this.panel1.Location = new System.Drawing.Point(32, 200);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(704, 312);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(636, 50);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(59, 23);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(571, 50);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(59, 23);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.LightSkyBlue;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.LightSteelBlue;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle13;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(8, 79);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dataGridView1.RowHeadersVisible = false;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Lucida Sans Typewriter", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.dataGridView1.RowTemplate.Height = 25;
            this.dataGridView1.Size = new System.Drawing.Size(687, 222);
            this.dataGridView1.TabIndex = 3;
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxSearch.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxSearch.Location = new System.Drawing.Point(8, 50);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(560, 23);
            this.textBoxSearch.TabIndex = 2;
            this.textBoxSearch.Text = "  Search By Book Title or Author";
            // 
            // lblBookList
            // 
            this.lblBookList.AutoSize = true;
            this.lblBookList.BackColor = System.Drawing.Color.AliceBlue;
            this.lblBookList.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblBookList.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBookList.Location = new System.Drawing.Point(4, 13);
            this.lblBookList.Name = "lblBookList";
            this.lblBookList.Size = new System.Drawing.Size(94, 24);
            this.lblBookList.TabIndex = 1;
            this.lblBookList.Text = "Book List";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.AliceBlue;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnClearFields);
            this.panel2.Controls.Add(this.btnAddBook);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.numericUpDownCopies);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.comboBoxCategory);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.textBoxAuthor);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.textBoxBookTitle);
            this.panel2.Controls.Add(this.lblBookDetails);
            this.panel2.Location = new System.Drawing.Point(777, 200);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(281, 312);
            this.panel2.TabIndex = 5;
            // 
            // btnClearFields
            // 
            this.btnClearFields.BackColor = System.Drawing.Color.LightGray;
            this.btnClearFields.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnClearFields.Location = new System.Drawing.Point(146, 269);
            this.btnClearFields.Name = "btnClearFields";
            this.btnClearFields.Size = new System.Drawing.Size(117, 32);
            this.btnClearFields.TabIndex = 12;
            this.btnClearFields.Text = "Clear Fields";
            this.btnClearFields.UseVisualStyleBackColor = false;
            this.btnClearFields.Click += new System.EventHandler(this.btnClearFields_Click);
            // 
            // btnAddBook
            // 
            this.btnAddBook.BackColor = System.Drawing.Color.DarkCyan;
            this.btnAddBook.FlatAppearance.BorderColor = System.Drawing.Color.DarkCyan;
            this.btnAddBook.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Chartreuse;
            this.btnAddBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAddBook.ForeColor = System.Drawing.Color.White;
            this.btnAddBook.Location = new System.Drawing.Point(12, 269);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(117, 32);
            this.btnAddBook.TabIndex = 11;
            this.btnAddBook.Text = "Add Book";
            this.btnAddBook.UseVisualStyleBackColor = false;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(9, 206);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Number Of Copies";
            // 
            // numericUpDownCopies
            // 
            this.numericUpDownCopies.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.numericUpDownCopies.ForeColor = System.Drawing.SystemColors.WindowText;
            this.numericUpDownCopies.Location = new System.Drawing.Point(12, 226);
            this.numericUpDownCopies.Name = "numericUpDownCopies";
            this.numericUpDownCopies.Size = new System.Drawing.Size(251, 23);
            this.numericUpDownCopies.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Navy;
            this.label5.Location = new System.Drawing.Point(9, 151);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "Category";
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboBoxCategory.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Location = new System.Drawing.Point(12, 171);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(251, 24);
            this.comboBoxCategory.TabIndex = 7;
            this.comboBoxCategory.Text = "Computer Science";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Navy;
            this.label4.Location = new System.Drawing.Point(9, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Author";
            // 
            // textBoxAuthor
            // 
            this.textBoxAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxAuthor.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxAuthor.Location = new System.Drawing.Point(12, 120);
            this.textBoxAuthor.Name = "textBoxAuthor";
            this.textBoxAuthor.Size = new System.Drawing.Size(251, 23);
            this.textBoxAuthor.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(9, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Book Title";
            // 
            // textBoxBookTitle
            // 
            this.textBoxBookTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxBookTitle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxBookTitle.Location = new System.Drawing.Point(12, 70);
            this.textBoxBookTitle.Name = "textBoxBookTitle";
            this.textBoxBookTitle.Size = new System.Drawing.Size(251, 23);
            this.textBoxBookTitle.TabIndex = 3;
            // 
            // lblBookDetails
            // 
            this.lblBookDetails.AutoSize = true;
            this.lblBookDetails.BackColor = System.Drawing.Color.AliceBlue;
            this.lblBookDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblBookDetails.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBookDetails.Location = new System.Drawing.Point(4, 13);
            this.lblBookDetails.Name = "lblBookDetails";
            this.lblBookDetails.Size = new System.Drawing.Size(125, 24);
            this.lblBookDetails.TabIndex = 2;
            this.lblBookDetails.Text = "Book Details";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.AliceBlue;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.checkBoxDelete);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.textBoxBookTitleBorrower);
            this.panel3.Controls.Add(this.textBoxAuthorBorrow);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.btnDelete);
            this.panel3.Controls.Add(this.btnReturn);
            this.panel3.Controls.Add(this.btnBorrow);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.comboBoxCategoryBorrower);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.textBoxNameBorrower);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Location = new System.Drawing.Point(32, 518);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1026, 100);
            this.panel3.TabIndex = 6;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.DarkCyan;
            this.btnDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Chartreuse;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(891, 43);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(123, 40);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnReturn.FlatAppearance.BorderColor = System.Drawing.Color.DarkCyan;
            this.btnReturn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Chartreuse;
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(757, 43);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(123, 40);
            this.btnReturn.TabIndex = 13;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnBorrow
            // 
            this.btnBorrow.BackColor = System.Drawing.Color.DarkCyan;
            this.btnBorrow.FlatAppearance.BorderColor = System.Drawing.Color.DarkCyan;
            this.btnBorrow.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Chartreuse;
            this.btnBorrow.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.Location = new System.Drawing.Point(624, 44);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(123, 40);
            this.btnBorrow.TabIndex = 12;
            this.btnBorrow.Text = "Borrow";
            this.btnBorrow.UseVisualStyleBackColor = false;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Navy;
            this.label9.Location = new System.Drawing.Point(422, 43);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 17);
            this.label9.TabIndex = 10;
            this.label9.Text = "Select Book";
            // 
            // comboBoxCategoryBorrower
            // 
            this.comboBoxCategoryBorrower.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboBoxCategoryBorrower.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.comboBoxCategoryBorrower.FormattingEnabled = true;
            this.comboBoxCategoryBorrower.Location = new System.Drawing.Point(425, 63);
            this.comboBoxCategoryBorrower.Name = "comboBoxCategoryBorrower";
            this.comboBoxCategoryBorrower.Size = new System.Drawing.Size(175, 24);
            this.comboBoxCategoryBorrower.TabIndex = 9;
            this.comboBoxCategoryBorrower.Text = "Computer Science";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Navy;
            this.label8.Location = new System.Drawing.Point(5, 44);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(119, 17);
            this.label8.TabIndex = 6;
            this.label8.Text = "Borrower Name";
            // 
            // textBoxNameBorrower
            // 
            this.textBoxNameBorrower.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxNameBorrower.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxNameBorrower.Location = new System.Drawing.Point(8, 64);
            this.textBoxNameBorrower.Name = "textBoxNameBorrower";
            this.textBoxNameBorrower.Size = new System.Drawing.Size(123, 23);
            this.textBoxNameBorrower.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.AliceBlue;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label7.Location = new System.Drawing.Point(4, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(183, 24);
            this.label7.TabIndex = 2;
            this.label7.Text = "Loan Management";
            // 
            // btnDel
            // 
            this.btnDel.BackColor = System.Drawing.Color.Red;
            this.btnDel.Enabled = false;
            this.btnDel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDel.ForeColor = System.Drawing.Color.White;
            this.btnDel.Location = new System.Drawing.Point(636, 16);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(59, 23);
            this.btnDel.TabIndex = 6;
            this.btnDel.Text = "Delete";
            this.btnDel.UseVisualStyleBackColor = false;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Navy;
            this.label10.Location = new System.Drawing.Point(289, 43);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 17);
            this.label10.TabIndex = 16;
            this.label10.Text = "Author";
            // 
            // textBoxAuthorBorrow
            // 
            this.textBoxAuthorBorrow.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxAuthorBorrow.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxAuthorBorrow.Location = new System.Drawing.Point(292, 64);
            this.textBoxAuthorBorrow.Name = "textBoxAuthorBorrow";
            this.textBoxAuthorBorrow.Size = new System.Drawing.Size(127, 23);
            this.textBoxAuthorBorrow.TabIndex = 15;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Navy;
            this.label11.Location = new System.Drawing.Point(134, 43);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(81, 17);
            this.label11.TabIndex = 18;
            this.label11.Text = "Book Title";
            // 
            // textBoxBookTitleBorrower
            // 
            this.textBoxBookTitleBorrower.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxBookTitleBorrower.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.textBoxBookTitleBorrower.Location = new System.Drawing.Point(137, 64);
            this.textBoxBookTitleBorrower.Name = "textBoxBookTitleBorrower";
            this.textBoxBookTitleBorrower.Size = new System.Drawing.Size(143, 23);
            this.textBoxBookTitleBorrower.TabIndex = 17;
            // 
            // checkBoxDelete
            // 
            this.checkBoxDelete.AutoSize = true;
            this.checkBoxDelete.Location = new System.Drawing.Point(927, 20);
            this.checkBoxDelete.Name = "checkBoxDelete";
            this.checkBoxDelete.Size = new System.Drawing.Size(86, 17);
            this.checkBoxDelete.TabIndex = 19;
            this.checkBoxDelete.Text = "Want Delete";
            this.checkBoxDelete.UseVisualStyleBackColor = true;
            this.checkBoxDelete.CheckedChanged += new System.EventHandler(this.checkBoxDelete_CheckedChanged);
            // 
            // Form1
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.Border;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1087, 622);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblAvailableCopiesCard);
            this.Controls.Add(this.lblTotalBooksCard);
            this.Controls.Add(this.lblBorrowedCard);
            this.Controls.Add(this.title);
            this.Name = "Form1";
            this.Text = "Library";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.title.ResumeLayout(false);
            this.title.PerformLayout();
            this.lblBorrowedCard.ResumeLayout(false);
            this.lblBorrowedCard.PerformLayout();
            this.lblAvailableCopiesCard.ResumeLayout(false);
            this.lblAvailableCopiesCard.PerformLayout();
            this.lblTotalBooksCard.ResumeLayout(false);
            this.lblTotalBooksCard.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCopies)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel lblBorrowedCard;
        private System.Windows.Forms.Panel lblAvailableCopiesCard;
        private System.Windows.Forms.Panel lblTotalBooksCard;
        private System.Windows.Forms.Label lblBorrowedTitle;
        private System.Windows.Forms.Label lblAvailableCopiesTitle;
        private System.Windows.Forms.Label lblTotalBooksTitle;
        private System.Windows.Forms.Label lblBorrowedCount;
        private System.Windows.Forms.Label lblAvailableCopiesCount;
        private System.Windows.Forms.Label lblTotalBooksCount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblBookList;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Label lblBookDetails;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxAuthor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxBookTitle;
        private System.Windows.Forms.NumericUpDown numericUpDownCopies;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        private System.Windows.Forms.Button btnClearFields;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox comboBoxCategoryBorrower;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxNameBorrower;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBoxAuthorBorrow;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxBookTitleBorrower;
        private System.Windows.Forms.CheckBox checkBoxDelete;
    }
}

