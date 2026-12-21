namespace currencuconverter
{
    partial class Form4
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
            this.lblFavorites = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnUseFavorite = new System.Windows.Forms.Button();
            this.btnDeleteFavorite = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFavorites
            // 
            this.lblFavorites.AutoSize = true;
            this.lblFavorites.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFavorites.Location = new System.Drawing.Point(298, 29);
            this.lblFavorites.Name = "lblFavorites";
            this.lblFavorites.Size = new System.Drawing.Size(236, 39);
            this.lblFavorites.TabIndex = 0;
            this.lblFavorites.Text = "التحويلات المفضلة";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(241, 71);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(332, 231);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentDoubleClick);
            // 
            // btnUseFavorite
            // 
            this.btnUseFavorite.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUseFavorite.Location = new System.Drawing.Point(474, 318);
            this.btnUseFavorite.Name = "btnUseFavorite";
            this.btnUseFavorite.Size = new System.Drawing.Size(182, 64);
            this.btnUseFavorite.TabIndex = 2;
            this.btnUseFavorite.Text = "استخدام الزوج";
            this.btnUseFavorite.UseVisualStyleBackColor = true;
            this.btnUseFavorite.Click += new System.EventHandler(this.btnUseFavorite_Click);
            // 
            // btnDeleteFavorite
            // 
            this.btnDeleteFavorite.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteFavorite.Location = new System.Drawing.Point(241, 318);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new System.Drawing.Size(212, 64);
            this.btnDeleteFavorite.TabIndex = 3;
            this.btnDeleteFavorite.Text = "حذف المحدد";
            this.btnDeleteFavorite.UseVisualStyleBackColor = true;
            this.btnDeleteFavorite.Click += new System.EventHandler(this.btnDeleteFavorite_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 453);
            this.Controls.Add(this.btnDeleteFavorite);
            this.Controls.Add(this.btnUseFavorite);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblFavorites);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "التحويلا المفضلة";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFavorites;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnUseFavorite;
        private System.Windows.Forms.Button btnDeleteFavorite;
    }
}