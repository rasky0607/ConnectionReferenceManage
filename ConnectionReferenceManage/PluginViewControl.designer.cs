namespace ConnectionReferenceManage
{
    partial class PluginViewControl
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.toolStripMenu = new System.Windows.Forms.ToolStrip();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.tssSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.MidPannel = new System.Windows.Forms.Panel();
            this.gridReferencesConnections = new System.Windows.Forms.DataGridView();
            this.gridConnections = new System.Windows.Forms.DataGridView();
            this.TopPannel = new System.Windows.Forms.Panel();
            this.lbtitle2 = new System.Windows.Forms.Label();
            this.lbTitile1 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.toolStripMenu.SuspendLayout();
            this.MidPannel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReferencesConnections)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridConnections)).BeginInit();
            this.TopPannel.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripMenu
            // 
            this.toolStripMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStripMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbClose,
            this.tssSeparator1});
            this.toolStripMenu.Location = new System.Drawing.Point(0, 0);
            this.toolStripMenu.Name = "toolStripMenu";
            this.toolStripMenu.Size = new System.Drawing.Size(1413, 25);
            this.toolStripMenu.TabIndex = 4;
            this.toolStripMenu.Text = "toolStrip1";
            // 
            // tsbClose
            // 
            this.tsbClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(86, 22);
            this.tsbClose.Text = "Close this tool";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            // 
            // tssSeparator1
            // 
            this.tssSeparator1.Name = "tssSeparator1";
            this.tssSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // MidPannel
            // 
            this.MidPannel.Controls.Add(this.gridReferencesConnections);
            this.MidPannel.Controls.Add(this.gridConnections);
            this.MidPannel.Controls.Add(this.TopPannel);
            this.MidPannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MidPannel.Location = new System.Drawing.Point(0, 25);
            this.MidPannel.Name = "MidPannel";
            this.MidPannel.Size = new System.Drawing.Size(1413, 801);
            this.MidPannel.TabIndex = 5;
            // 
            // gridReferencesConnections
            // 
            this.gridReferencesConnections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridReferencesConnections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReferencesConnections.Location = new System.Drawing.Point(240, 100);
            this.gridReferencesConnections.Name = "gridReferencesConnections";
            this.gridReferencesConnections.Size = new System.Drawing.Size(1173, 701);
            this.gridReferencesConnections.TabIndex = 6;
            // 
            // gridConnections
            // 
            this.gridConnections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridConnections.Dock = System.Windows.Forms.DockStyle.Left;
            this.gridConnections.Location = new System.Drawing.Point(0, 100);
            this.gridConnections.Name = "gridConnections";
            this.gridConnections.Size = new System.Drawing.Size(240, 701);
            this.gridConnections.TabIndex = 5;
            // 
            // TopPannel
            // 
            this.TopPannel.Controls.Add(this.lbtitle2);
            this.TopPannel.Controls.Add(this.lbTitile1);
            this.TopPannel.Controls.Add(this.btnSearch);
            this.TopPannel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopPannel.Location = new System.Drawing.Point(0, 0);
            this.TopPannel.Name = "TopPannel";
            this.TopPannel.Size = new System.Drawing.Size(1413, 100);
            this.TopPannel.TabIndex = 4;
            // 
            // lbtitle2
            // 
            this.lbtitle2.AutoSize = true;
            this.lbtitle2.Location = new System.Drawing.Point(314, 81);
            this.lbtitle2.Name = "lbtitle2";
            this.lbtitle2.Size = new System.Drawing.Size(119, 13);
            this.lbtitle2.TabIndex = 5;
            this.lbtitle2.Text = "Connections references";
            // 
            // lbTitile1
            // 
            this.lbTitile1.AutoSize = true;
            this.lbTitile1.Location = new System.Drawing.Point(74, 81);
            this.lbTitile1.Name = "lbTitile1";
            this.lbTitile1.Size = new System.Drawing.Size(66, 13);
            this.lbTitile1.TabIndex = 4;
            this.lbTitile1.Text = "Connections";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(340, 32);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // PluginViewControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.MidPannel);
            this.Controls.Add(this.toolStripMenu);
            this.Name = "PluginViewControl";
            this.Size = new System.Drawing.Size(1413, 826);
            this.Load += new System.EventHandler(this.MyPluginControl_Load);
            this.toolStripMenu.ResumeLayout(false);
            this.toolStripMenu.PerformLayout();
            this.MidPannel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReferencesConnections)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridConnections)).EndInit();
            this.TopPannel.ResumeLayout(false);
            this.TopPannel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStrip toolStripMenu;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.ToolStripSeparator tssSeparator1;
        private System.Windows.Forms.Panel MidPannel;
        private System.Windows.Forms.Panel TopPannel;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView gridReferencesConnections;
        private System.Windows.Forms.DataGridView gridConnections;
        private System.Windows.Forms.Label lbTitile1;
        private System.Windows.Forms.Label lbtitle2;
    }
}
