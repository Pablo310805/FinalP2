namespace Presentacion
{
    partial class Reportes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reportes));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button3 = new Button();
            button1 = new Button();
            dataPeriodo = new DataGridView();
            label2 = new Label();
            label1 = new Label();
            FechaFin = new DateTimePicker();
            FechaInicio = new DateTimePicker();
            tabPage2 = new TabPage();
            dataProductos = new DataGridView();
            button2 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataPeriodo).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataProductos).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(981, 616);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackgroundImage = (Image)resources.GetObject("tabPage1.BackgroundImage");
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(dataPeriodo);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(FechaFin);
            tabPage1.Controls.Add(FechaInicio);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(973, 578);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Ventas por peridodo";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(741, 511);
            button3.Name = "button3";
            button3.Size = new Size(177, 48);
            button3.TabIndex = 6;
            button3.Text = "Volver";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(529, 511);
            button1.Name = "button1";
            button1.Size = new Size(177, 48);
            button1.TabIndex = 5;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataPeriodo
            // 
            dataPeriodo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataPeriodo.Location = new Point(22, 119);
            dataPeriodo.Name = "dataPeriodo";
            dataPeriodo.RowHeadersWidth = 62;
            dataPeriodo.Size = new Size(896, 357);
            dataPeriodo.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 14F);
            label2.ForeColor = Color.Cyan;
            label2.Location = new Point(275, 37);
            label2.Name = "label2";
            label2.Size = new Size(85, 33);
            label2.TabIndex = 3;
            label2.Text = "Hasta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14F);
            label1.ForeColor = Color.Cyan;
            label1.Location = new Point(26, 37);
            label1.Name = "label1";
            label1.Size = new Size(92, 33);
            label1.TabIndex = 2;
            label1.Text = "Desde:";
            // 
            // FechaFin
            // 
            FechaFin.Format = DateTimePickerFormat.Short;
            FechaFin.Location = new Point(366, 39);
            FechaFin.Name = "FechaFin";
            FechaFin.Size = new Size(127, 31);
            FechaFin.TabIndex = 1;
            FechaFin.Value = new DateTime(2025, 4, 23, 13, 37, 48, 0);
            // 
            // FechaInicio
            // 
            FechaInicio.Format = DateTimePickerFormat.Short;
            FechaInicio.Location = new Point(124, 37);
            FechaInicio.Name = "FechaInicio";
            FechaInicio.Size = new Size(127, 31);
            FechaInicio.TabIndex = 0;
            FechaInicio.Value = new DateTime(2025, 4, 23, 13, 37, 48, 0);
            // 
            // tabPage2
            // 
            tabPage2.BackgroundImage = (Image)resources.GetObject("tabPage2.BackgroundImage");
            tabPage2.Controls.Add(dataProductos);
            tabPage2.Controls.Add(button2);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(973, 578);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Productos mas vendidos";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // dataProductos
            // 
            dataProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataProductos.Location = new Point(40, 77);
            dataProductos.Name = "dataProductos";
            dataProductos.RowHeadersWidth = 62;
            dataProductos.Size = new Size(892, 414);
            dataProductos.TabIndex = 1;
            // 
            // button2
            // 
            button2.Location = new Point(671, 509);
            button2.Name = "button2";
            button2.Size = new Size(261, 51);
            button2.TabIndex = 0;
            button2.Text = "Volver a principal";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // Reportes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 640);
            Controls.Add(tabControl1);
            Name = "Reportes";
            Text = "Form1";
            Load += Reportes_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataPeriodo).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataProductos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Label label1;
        private DateTimePicker FechaFin;
        private DateTimePicker FechaInicio;
        private TabPage tabPage2;
        private Label label2;
        private Button button1;
        private DataGridView dataPeriodo;
        private DataGridView dataProductos;
        private Button button2;
        private Button button3;
    }
}