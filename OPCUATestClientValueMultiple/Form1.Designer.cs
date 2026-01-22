using System.Drawing;
using System.Windows.Forms;

namespace OPCUATestClientValueMultiple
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
            btnConnection = new Button();
            dgvVariables2 = new DataGridView();
            dgvVariables = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVariables2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVariables).BeginInit();
            SuspendLayout();
            // 
            // btnConnection
            // 
            btnConnection.Location = new Point(12, 23);
            btnConnection.Name = "btnConnection";
            btnConnection.Size = new Size(91, 23);
            btnConnection.TabIndex = 0;
            btnConnection.Text = "Connection";
            btnConnection.UseVisualStyleBackColor = true;
            btnConnection.Click += btnConnection_Click;
            // 
            // dgvVariables2
            // 
            dgvVariables2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVariables2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVariables2.Location = new Point(603, 73);
            dgvVariables2.Name = "dgvVariables2";
            dgvVariables2.Size = new Size(644, 365);
            dgvVariables2.TabIndex = 1;
            // 
            // dgvVariables
            // 
            dgvVariables.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVariables.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVariables.Location = new Point(12, 73);
            dgvVariables.Name = "dgvVariables";
            dgvVariables.Size = new Size(585, 365);
            dgvVariables.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1259, 450);
            Controls.Add(dgvVariables);
            Controls.Add(dgvVariables2);
            Controls.Add(btnConnection);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvVariables2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVariables).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnConnection;
        private DataGridView dgvVariables2;
        private DataGridView dgvVariables;
    }
}