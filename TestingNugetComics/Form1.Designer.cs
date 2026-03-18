namespace TestingNugetComics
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
            lstComics = new ListBox();
            txtBuscar = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 21);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Búsqueda:";
            // 
            // lstComics
            // 
            lstComics.FormattingEnabled = true;
            lstComics.Location = new Point(158, 50);
            lstComics.Name = "lstComics";
            lstComics.Size = new Size(491, 319);
            lstComics.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(29, 39);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(100, 23);
            txtBuscar.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(29, 68);
            button1.Name = "button1";
            button1.Size = new Size(100, 35);
            button1.TabIndex = 3;
            button1.Text = "btnBuscar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(683, 394);
            Controls.Add(button1);
            Controls.Add(txtBuscar);
            Controls.Add(lstComics);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstComics;
        private TextBox txtBuscar;
        private Button button1;
    }
}
