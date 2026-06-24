namespace FoodDeliveryVersion2
{
    partial class AddDeliverers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddDeliverers));
            this.btnCancelDeliverer = new System.Windows.Forms.Button();
            this.btnSaveDeliverer = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDelivererPhone = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDelivererName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCancelDeliverer
            // 
            this.btnCancelDeliverer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancelDeliverer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelDeliverer.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancelDeliverer.Location = new System.Drawing.Point(156, 120);
            this.btnCancelDeliverer.Name = "btnCancelDeliverer";
            this.btnCancelDeliverer.Size = new System.Drawing.Size(69, 25);
            this.btnCancelDeliverer.TabIndex = 40;
            this.btnCancelDeliverer.Text = "Закрыть";
            this.btnCancelDeliverer.UseVisualStyleBackColor = false;
            this.btnCancelDeliverer.Click += new System.EventHandler(this.btnCancelDeliverer_Click);
            // 
            // btnSaveDeliverer
            // 
            this.btnSaveDeliverer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSaveDeliverer.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveDeliverer.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveDeliverer.Location = new System.Drawing.Point(13, 120);
            this.btnSaveDeliverer.Name = "btnSaveDeliverer";
            this.btnSaveDeliverer.Size = new System.Drawing.Size(69, 25);
            this.btnSaveDeliverer.TabIndex = 39;
            this.btnSaveDeliverer.Text = "Добавить";
            this.btnSaveDeliverer.UseVisualStyleBackColor = false;
            this.btnSaveDeliverer.Click += new System.EventHandler(this.btnSaveDeliverer_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(12, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 36;
            this.label3.Text = "Телефон";
            // 
            // txtDelivererPhone
            // 
            this.txtDelivererPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDelivererPhone.Location = new System.Drawing.Point(13, 94);
            this.txtDelivererPhone.Name = "txtDelivererPhone";
            this.txtDelivererPhone.Size = new System.Drawing.Size(212, 20);
            this.txtDelivererPhone.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 34;
            this.label2.Text = "Имя";
            // 
            // txtDelivererName
            // 
            this.txtDelivererName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDelivererName.Location = new System.Drawing.Point(13, 55);
            this.txtDelivererName.Name = "txtDelivererName";
            this.txtDelivererName.Size = new System.Drawing.Size(212, 20);
            this.txtDelivererName.TabIndex = 33;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 20);
            this.label1.TabIndex = 32;
            this.label1.Text = "Курьеры";
            // 
            // AddDeliverers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(239, 156);
            this.Controls.Add(this.btnCancelDeliverer);
            this.Controls.Add(this.btnSaveDeliverer);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDelivererPhone);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDelivererName);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddDeliverers";
            this.Text = "Добавление курьеров";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancelDeliverer;
        private System.Windows.Forms.Button btnSaveDeliverer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDelivererPhone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDelivererName;
        private System.Windows.Forms.Label label1;
    }
}