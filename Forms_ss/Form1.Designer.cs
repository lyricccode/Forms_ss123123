namespace Forms_ss
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControlTables = new System.Windows.Forms.TabControl();
            this.Function = new System.Windows.Forms.TabPage();
            this.dataGridViewFilms = new System.Windows.Forms.DataGridView();
            this.sqLiteCommand1 = new System.Data.SQLite.SQLiteCommand();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxAuthor = new System.Windows.Forms.TextBox();
            this.textBoxYear = new System.Windows.Forms.TextBox();
            this.l1 = new System.Windows.Forms.Label();
            this.l2 = new System.Windows.Forms.Label();
            this.l3 = new System.Windows.Forms.Label();
            this.tabControlTables.SuspendLayout();
            this.Function.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFilms)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlTables
            // 
            this.tabControlTables.Controls.Add(this.Function);
            this.tabControlTables.Dock = System.Windows.Forms.DockStyle.Left;
            this.tabControlTables.Location = new System.Drawing.Point(0, 0);
            this.tabControlTables.Name = "tabControlTables";
            this.tabControlTables.SelectedIndex = 0;
            this.tabControlTables.Size = new System.Drawing.Size(431, 450);
            this.tabControlTables.TabIndex = 0;
            // 
            // Function
            // 
            this.Function.Controls.Add(this.l3);
            this.Function.Controls.Add(this.l2);
            this.Function.Controls.Add(this.l1);
            this.Function.Controls.Add(this.textBoxYear);
            this.Function.Controls.Add(this.textBoxAuthor);
            this.Function.Controls.Add(this.textBoxName);
            this.Function.Controls.Add(this.btnRefresh);
            this.Function.Controls.Add(this.btnDelete);
            this.Function.Controls.Add(this.btnEdit);
            this.Function.Controls.Add(this.btnAdd);
            this.Function.Controls.Add(this.btnSearch);
            this.Function.Controls.Add(this.textBoxSearch);
            this.Function.Location = new System.Drawing.Point(4, 22);
            this.Function.Name = "Function";
            this.Function.Padding = new System.Windows.Forms.Padding(3);
            this.Function.Size = new System.Drawing.Size(423, 424);
            this.Function.TabIndex = 0;
            this.Function.Text = "Функции";
            this.Function.UseVisualStyleBackColor = true;
            // 
            // dataGridViewFilms
            // 
            this.dataGridViewFilms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFilms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewFilms.Location = new System.Drawing.Point(431, 0);
            this.dataGridViewFilms.Name = "dataGridViewFilms";
            this.dataGridViewFilms.Size = new System.Drawing.Size(622, 450);
            this.dataGridViewFilms.TabIndex = 1;
            this.dataGridViewFilms.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewFilms_CellClick);
            // 
            // sqLiteCommand1
            // 
            this.sqLiteCommand1.CommandText = null;
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(8, 24);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(100, 20);
            this.textBoxSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(7, 50);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(101, 23);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Поиск";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(9, 121);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(99, 23);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(9, 150);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(99, 23);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(9, 180);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(99, 23);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(9, 239);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(99, 23);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(266, 50);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(100, 20);
            this.textBoxName.TabIndex = 6;
            // 
            // textBoxAuthor
            // 
            this.textBoxAuthor.Location = new System.Drawing.Point(266, 76);
            this.textBoxAuthor.Name = "textBoxAuthor";
            this.textBoxAuthor.Size = new System.Drawing.Size(100, 20);
            this.textBoxAuthor.TabIndex = 7;
            // 
            // textBoxYear
            // 
            this.textBoxYear.Location = new System.Drawing.Point(266, 102);
            this.textBoxYear.Name = "textBoxYear";
            this.textBoxYear.Size = new System.Drawing.Size(100, 20);
            this.textBoxYear.TabIndex = 8;
            // 
            // l1
            // 
            this.l1.AutoSize = true;
            this.l1.Location = new System.Drawing.Point(203, 50);
            this.l1.Name = "l1";
            this.l1.Size = new System.Drawing.Size(57, 13);
            this.l1.TabIndex = 10;
            this.l1.Text = "Название";
            // 
            // l2
            // 
            this.l2.AutoSize = true;
            this.l2.Location = new System.Drawing.Point(203, 76);
            this.l2.Name = "l2";
            this.l2.Size = new System.Drawing.Size(37, 13);
            this.l2.TabIndex = 11;
            this.l2.Text = "Автор";
            // 
            // l3
            // 
            this.l3.AutoSize = true;
            this.l3.Location = new System.Drawing.Point(203, 102);
            this.l3.Name = "l3";
            this.l3.Size = new System.Drawing.Size(25, 13);
            this.l3.TabIndex = 12;
            this.l3.Text = "Год";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1053, 450);
            this.Controls.Add(this.dataGridViewFilms);
            this.Controls.Add(this.tabControlTables);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControlTables.ResumeLayout(false);
            this.Function.ResumeLayout(false);
            this.Function.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFilms)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlTables;
        private System.Windows.Forms.TabPage Function;
        private System.Windows.Forms.DataGridView dataGridViewFilms;
        private System.Data.SQLite.SQLiteCommand sqLiteCommand1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.TextBox textBoxYear;
        private System.Windows.Forms.TextBox textBoxAuthor;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label l2;
        private System.Windows.Forms.Label l3;
    }
}

