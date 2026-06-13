namespace Presentacion
{
    partial class Principal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            menuStrip1 = new MenuStrip();
            irAVentasToolStripMenuItem = new ToolStripMenuItem();
            irAProductosToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            txtTotal = new TextBox();
            label3 = new Label();
            dataProductosVendidos = new DataGridView();
            button1 = new Button();
            irAReportesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataProductosVendidos).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { irAVentasToolStripMenuItem, irAProductosToolStripMenuItem, irAReportesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1106, 41);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // irAVentasToolStripMenuItem
            // 
            irAVentasToolStripMenuItem.BackColor = Color.Transparent;
            irAVentasToolStripMenuItem.ForeColor = SystemColors.ActiveCaptionText;
            irAVentasToolStripMenuItem.Name = "irAVentasToolStripMenuItem";
            irAVentasToolStripMenuItem.Size = new Size(143, 37);
            irAVentasToolStripMenuItem.Text = "Ir a ventas";
            irAVentasToolStripMenuItem.Click += irAVentasToolStripMenuItem_Click;
            // 
            // irAProductosToolStripMenuItem
            // 
            irAProductosToolStripMenuItem.BackColor = Color.Transparent;
            irAProductosToolStripMenuItem.ForeColor = SystemColors.ActiveCaptionText;
            irAProductosToolStripMenuItem.Name = "irAProductosToolStripMenuItem";
            irAProductosToolStripMenuItem.Size = new Size(184, 37);
            irAProductosToolStripMenuItem.Text = "Ir a productos";
            irAProductosToolStripMenuItem.Click += irAProductosToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Cyan;
            label1.Location = new Point(23, 80);
            label1.Name = "label1";
            label1.Size = new Size(326, 48);
            label1.TabIndex = 1;
            label1.Text = "Resumen de ventas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Times New Roman", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Cyan;
            label2.Location = new Point(23, 182);
            label2.Name = "label2";
            label2.Size = new Size(356, 36);
            label2.TabIndex = 2;
            label2.Text = "Cantidad de ventas del dia:";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(376, 187);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(234, 31);
            txtTotal.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Times New Roman", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Cyan;
            label3.Location = new Point(39, 274);
            label3.Name = "label3";
            label3.Size = new Size(191, 36);
            label3.TabIndex = 4;
            label3.Text = "Ventas del dia";
            // 
            // dataProductosVendidos
            // 
            dataProductosVendidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataProductosVendidos.Location = new Point(39, 326);
            dataProductosVendidos.Name = "dataProductosVendidos";
            dataProductosVendidos.RowHeadersWidth = 62;
            dataProductosVendidos.Size = new Size(708, 326);
            dataProductosVendidos.TabIndex = 5;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(847, 572);
            button1.Name = "button1";
            button1.Size = new Size(247, 80);
            button1.TabIndex = 6;
            button1.Text = "Cerrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // irAReportesToolStripMenuItem
            // 
            irAReportesToolStripMenuItem.Name = "irAReportesToolStripMenuItem";
            irAReportesToolStripMenuItem.Size = new Size(163, 37);
            irAReportesToolStripMenuItem.Text = "Ir a reportes";
            irAReportesToolStripMenuItem.Click += irAReportesToolStripMenuItem_Click;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1106, 664);
            Controls.Add(button1);
            Controls.Add(dataProductosVendidos);
            Controls.Add(label3);
            Controls.Add(txtTotal);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Principal";
            Text = "Principal";
            Load += Principal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataProductosVendidos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem irAVentasToolStripMenuItem;
        private ToolStripMenuItem irAProductosToolStripMenuItem;
        private Label label1;
        private Label label2;
        private TextBox txtTotal;
        private Label label3;
        private DataGridView dataProductosVendidos;
        private Button button1;
        private ToolStripMenuItem irAReportesToolStripMenuItem;
    }
}