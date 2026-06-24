namespace FoodDeliveryVersion2
{
    partial class AddRestaurants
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddRestaurants));
            this.btnCancelRest = new System.Windows.Forms.Button();
            this.btnSaveRest = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRestAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRestPhone = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRestName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCancelRest
            // 
            this.btnCancelRest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCancelRest.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelRest.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancelRest.Location = new System.Drawing.Point(156, 159);
            this.btnCancelRest.Name = "btnCancelRest";
            this.btnCancelRest.Size = new System.Drawing.Size(69, 25);
            this.btnCancelRest.TabIndex = 40;
            this.btnCancelRest.Text = "Закрыть";
            this.btnCancelRest.UseVisualStyleBackColor = false;
            this.btnCancelRest.Click += new System.EventHandler(this.btnCancelRest_Click);
            // 
            // btnSaveRest
            // 
            this.btnSaveRest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSaveRest.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveRest.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveRest.Location = new System.Drawing.Point(13, 159);
            this.btnSaveRest.Name = "btnSaveRest";
            this.btnSaveRest.Size = new System.Drawing.Size(69, 25);
            this.btnSaveRest.TabIndex = 39;
            this.btnSaveRest.Text = "Добавить";
            this.btnSaveRest.UseVisualStyleBackColor = false;
            this.btnSaveRest.Click += new System.EventHandler(this.btnSaveRest_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(12, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 38;
            this.label4.Text = "Адрес";
            // 
            // txtRestAddress
            // 
            this.txtRestAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRestAddress.Location = new System.Drawing.Point(13, 133);
            this.txtRestAddress.Name = "txtRestAddress";
            this.txtRestAddress.Size = new System.Drawing.Size(212, 20);
            this.txtRestAddress.TabIndex = 37;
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
            // txtRestPhone
            // 
            this.txtRestPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRestPhone.Location = new System.Drawing.Point(13, 94);
            this.txtRestPhone.Name = "txtRestPhone";
            this.txtRestPhone.Size = new System.Drawing.Size(212, 20);
            this.txtRestPhone.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 34;
            this.label2.Text = "Название";
            // 
            // txtRestName
            // 
            this.txtRestName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRestName.Location = new System.Drawing.Point(13, 55);
            this.txtRestName.Name = "txtRestName";
            this.txtRestName.Size = new System.Drawing.Size(212, 20);
            this.txtRestName.TabIndex = 33;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 20);
            this.label1.TabIndex = 32;
            this.label1.Text = "Рестораны";
            // 
            // AddRestaurants
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(239, 196);
            this.Controls.Add(this.btnCancelRest);
            this.Controls.Add(this.btnSaveRest);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtRestAddress);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtRestPhone);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtRestName);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AddRestaurants";
            this.Text = "Добавление ресторанов";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancelRest;
        private System.Windows.Forms.Button btnSaveRest;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtRestAddress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRestPhone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRestName;
        private System.Windows.Forms.Label label1;
    }
}