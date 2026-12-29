namespace kolok2
{
    partial class FormTable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTable));
            toolStrip1 = new ToolStrip();
            toolStripButtonClassList = new ToolStripButton();
            toolStripButtonListEnemies = new ToolStripButton();
            toolStripButtonCombination = new ToolStripButton();
            dataGridViewGames = new DataGridView();
            dataGridViewCharacters = new DataGridView();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGames).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCharacters).BeginInit();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButtonClassList, toolStripButtonListEnemies, toolStripButtonCombination });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButtonClassList
            // 
            toolStripButtonClassList.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonClassList.Image = (Image)resources.GetObject("toolStripButtonClassList.Image");
            toolStripButtonClassList.ImageTransparentColor = Color.Magenta;
            toolStripButtonClassList.Name = "toolStripButtonClassList";
            toolStripButtonClassList.Size = new Size(23, 22);
            toolStripButtonClassList.Text = "toolStripButton1";
            // 
            // toolStripButtonListEnemies
            // 
            toolStripButtonListEnemies.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonListEnemies.Image = (Image)resources.GetObject("toolStripButtonListEnemies.Image");
            toolStripButtonListEnemies.ImageTransparentColor = Color.Magenta;
            toolStripButtonListEnemies.Name = "toolStripButtonListEnemies";
            toolStripButtonListEnemies.Size = new Size(23, 22);
            toolStripButtonListEnemies.Text = "toolStripButton2";
            // 
            // toolStripButtonCombination
            // 
            toolStripButtonCombination.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButtonCombination.Image = (Image)resources.GetObject("toolStripButtonCombination.Image");
            toolStripButtonCombination.ImageTransparentColor = Color.Magenta;
            toolStripButtonCombination.Name = "toolStripButtonCombination";
            toolStripButtonCombination.Size = new Size(23, 22);
            toolStripButtonCombination.Text = "toolStripButton3";
            // 
            // dataGridViewGames
            // 
            dataGridViewGames.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGames.Location = new Point(0, 28);
            dataGridViewGames.Name = "dataGridViewGames";
            dataGridViewGames.Size = new Size(391, 422);
            dataGridViewGames.TabIndex = 1;
            // 
            // dataGridViewCharacters
            // 
            dataGridViewCharacters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCharacters.Location = new Point(415, 28);
            dataGridViewCharacters.Name = "dataGridViewCharacters";
            dataGridViewCharacters.Size = new Size(385, 422);
            dataGridViewCharacters.TabIndex = 2;
            // 
            // FormTable
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewCharacters);
            Controls.Add(dataGridViewGames);
            Controls.Add(toolStrip1);
            Name = "FormTable";
            Text = "Form1";
            Load += FormTable_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGames).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCharacters).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButtonClassList;
        private ToolStripButton toolStripButtonListEnemies;
        private ToolStripButton toolStripButtonCombination;
        private DataGridView dataGridViewGames;
        private DataGridView dataGridViewCharacters;
    }
}
