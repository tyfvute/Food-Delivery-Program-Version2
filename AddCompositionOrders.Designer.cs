namespace FoodDeliveryVersion2
{
    partial class AddCompositionOrders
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddCompositionOrders));
            this.btnCancelComposition = new System.Windows.Forms.Button();
            this.btnSaveComposition = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbOrder = new System.Windows.Forms.ComboBox();
            this.cmbDish = new System.Windows.Forms.ComboBox();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancelComposition
            // 
            this.btnCancelComposition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancelComposition.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelComposition.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancelComposition.Location = new System.Drawing.Point(156, 159);
            this.btnCancelComposition.Name = "btnCancelComposition";
            this.btnCancelComposition.Size = new System.Drawing.Size(69, 25);
            this.btnCancelComposition.TabIndex = 55;
            this.btnCancelComposition.Text = "Закрыть";
            this.btnCancelComposition.UseVisualStyleBackColor = false;
            this.btnCancelComposition.Click += new System.EventHandler(this.btnCancelComposition_Click);
            // 
            // btnSaveComposition
            // 
            this.btnSaveComposition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSaveComposition.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveComposition.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveComposition.Location = new System.Drawing.Point(13, 159);
            this.btnSaveComposition.Name = "btnSaveComposition";
            this.btnSaveComposition.Size = new System.Drawing.Size(69, 25);
            this.btnSaveComposition.TabIndex = 54;
            this.btnSaveComposition.Text = "Добавить";
            this.btnSaveComposition.UseVisualStyleBackColor = false;
            this.btnSaveComposition.Click += new System.EventHandler(this.btnSaveComposition_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(12, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 53;
            this.label4.Text = "Количество";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(12, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 51;
            this.label3.Text = "Блюдо";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 49;
            this.label2.Text = "ID Заказа";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 20);
            this.label1.TabIndex = 47;
            this.label1.Text = "Состав Заказов";
            // 
            // cmbOrder
            // 
            this.cmbOrder.FormattingEnabled = true;
            this.cmbOrder.Location = new System.Drawing.Point(13, 55);
            this.cmbOrder.Name = "cmbOrder";
            this.cmbOrder.Size = new System.Drawing.Size(212, 21);
            this.cmbOrder.TabIndex = 56;
            // 
            // cmbDish
            // 
            this.cmbDish.FormattingEnabled = true;
            this.cmbDish.Location = new System.Drawing.Point(13, 94);
            this.cmbDish.Name = "cmbDish";
            this.cmbDish.Size = new System.Drawing.Size(212, 21);
            this.cmbDish.TabIndex = 57;
            // 
            // numCount
            // 
            this.numCount.Location = new System.Drawing.Point(13, 133);
            this.numCount.Name = "numCount";
            this.numCount.Size = new System.Drawing.Size(212, 20);
            this.numCount.TabIndex = 58;
            // 
            // AddCompositionOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(239, 191);
            this.Controls.Add(this.numCount);
            this.Controls.Add(this.cmbDish);
            this.Controls.Add(this.cmbOrder);
            this.Controls.Add(this.btnCancelComposition);
            this.Controls.Add(this.btnSaveComposition);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddCompositionOrders";
            this.Text = "Добавление состава заказов";
            this.Load += new System.EventHandler(this.AddCompositionOrders_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancelComposition;
        private System.Windows.Forms.Button btnSaveComposition;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbOrder;
        private System.Windows.Forms.ComboBox cmbDish;
        private System.Windows.Forms.NumericUpDown numCount;
    }
}