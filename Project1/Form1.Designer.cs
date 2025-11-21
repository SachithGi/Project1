
namespace Project1
{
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtItem = new TextBox();
            txtName = new TextBox();
            txtQty = new TextBox();
            txtPrice = new TextBox();
            button1 = new Button();
            Table = new DataGridView();
            txtUpdate = new Button();
            txtDelete = new Button();
            txtRead = new Button();
            ((System.ComponentModel.ISupportInitialize)Table).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 90);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 0;
            label1.Text = "itemCode";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(73, 158);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 1;
            label2.Text = "ItemName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(73, 226);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 2;
            label3.Text = "Qty";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(73, 288);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 3;
            label4.Text = "Price";
            // 
            // txtItem
            // 
            txtItem.Location = new Point(225, 87);
            txtItem.Name = "txtItem";
            txtItem.Size = new Size(125, 27);
            txtItem.TabIndex = 4;
            txtItem.TextChanged += textBox1_TextChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(225, 155);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 5;
            txtName.TextChanged += textBox2_TextChanged;
            // 
            // txtQty
            // 
            txtQty.Location = new Point(225, 226);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(125, 27);
            txtQty.TabIndex = 6;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(225, 288);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(73, 535);
            button1.Name = "button1";
            button1.Size = new Size(115, 51);
            button1.TabIndex = 8;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Table
            // 
            Table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Table.Location = new Point(450, 87);
            Table.Name = "Table";
            Table.RowHeadersWidth = 51;
            Table.Size = new Size(647, 331);
            Table.TabIndex = 9;
            Table.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtUpdate
            // 
            txtUpdate.Location = new Point(249, 535);
            txtUpdate.Name = "txtUpdate";
            txtUpdate.Size = new Size(115, 51);
            txtUpdate.TabIndex = 10;
            txtUpdate.Text = "Update";
            txtUpdate.UseVisualStyleBackColor = true;
            txtUpdate.Click += button2_Click;
            // 
            // txtDelete
            // 
            txtDelete.Location = new Point(423, 535);
            txtDelete.Name = "txtDelete";
            txtDelete.Size = new Size(115, 51);
            txtDelete.TabIndex = 11;
            txtDelete.Text = "Delete";
            txtDelete.UseVisualStyleBackColor = true;
            txtDelete.Click += button3_Click;
            // 
            // txtRead
            // 
            txtRead.Location = new Point(596, 535);
            txtRead.Name = "txtRead";
            txtRead.Size = new Size(115, 51);
            txtRead.TabIndex = 12;
            txtRead.Text = "Update";
            txtRead.UseVisualStyleBackColor = true;
            txtRead.Click += txtRead_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1139, 657);
            Controls.Add(txtRead);
            Controls.Add(txtDelete);
            Controls.Add(txtUpdate);
            Controls.Add(Table);
            Controls.Add(button1);
            Controls.Add(txtPrice);
            Controls.Add(txtQty);
            Controls.Add(txtName);
            Controls.Add(txtItem);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Table).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTableData();
            //throw new NotImplementedException();
            txtItem.Text = "";
            txtName.Text = "";
            txtQty.Text = "";
            txtPrice.Text = "";


        }

        private void button2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtItem;
        private TextBox txtName;
        private TextBox txtQty;
        private TextBox txtPrice;
        private Button button1;
        private DataGridView Table;
        private Button txtUpdate;
        private Button txtDelete;
        private Button txtRead;
    }
}
