namespace MifMaker
{
    partial class Form1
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
            this.mainButton = new System.Windows.Forms.Button();
            this.resizeButton = new System.Windows.Forms.Button();
            this.tilesListBox = new System.Windows.Forms.ListBox();
            this.addTileButton = new System.Windows.Forms.Button();
            this.makeTilesetMifButton = new System.Windows.Forms.Button();
            this.makeFromTextFileButton = new System.Windows.Forms.Button();
            this.removeSelectedListItemButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.moveTileUpButton = new System.Windows.Forms.Button();
            this.moveTileDownButton = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.removeAllListItemsButton = new System.Windows.Forms.Button();
            this.hexMakerButton = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.seperationHeightNumbox = new System.Windows.Forms.NumericUpDown();
            this.seperationWidthNumbox = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.tileSeperatorButton = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.previewColorConversionButton = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.seperationHeightNumbox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.seperationWidthNumbox)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainButton
            // 
            this.mainButton.Location = new System.Drawing.Point(3, 3);
            this.mainButton.Name = "mainButton";
            this.mainButton.Size = new System.Drawing.Size(237, 147);
            this.mainButton.TabIndex = 0;
            this.mainButton.Text = "Make Mif From Any Image";
            this.mainButton.UseVisualStyleBackColor = true;
            this.mainButton.Click += new System.EventHandler(this.mainButton_Click);
            // 
            // resizeButton
            // 
            this.resizeButton.Location = new System.Drawing.Point(3, 233);
            this.resizeButton.Name = "resizeButton";
            this.resizeButton.Size = new System.Drawing.Size(237, 95);
            this.resizeButton.TabIndex = 1;
            this.resizeButton.Text = "Make 480x640";
            this.resizeButton.UseVisualStyleBackColor = true;
            this.resizeButton.Click += new System.EventHandler(this.resizeButton_Click);
            // 
            // tilesListBox
            // 
            this.tilesListBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tilesListBox.FormattingEnabled = true;
            this.tilesListBox.ItemHeight = 20;
            this.tilesListBox.Location = new System.Drawing.Point(132, 35);
            this.tilesListBox.Name = "tilesListBox";
            this.tilesListBox.Size = new System.Drawing.Size(416, 304);
            this.tilesListBox.TabIndex = 2;
            // 
            // addTileButton
            // 
            this.addTileButton.Location = new System.Drawing.Point(6, 35);
            this.addTileButton.Name = "addTileButton";
            this.addTileButton.Size = new System.Drawing.Size(120, 37);
            this.addTileButton.TabIndex = 3;
            this.addTileButton.Text = "Add";
            this.addTileButton.UseVisualStyleBackColor = true;
            this.addTileButton.Click += new System.EventHandler(this.addTileButton_Click);
            // 
            // makeTilesetMifButton
            // 
            this.makeTilesetMifButton.Location = new System.Drawing.Point(6, 257);
            this.makeTilesetMifButton.Name = "makeTilesetMifButton";
            this.makeTilesetMifButton.Size = new System.Drawing.Size(120, 41);
            this.makeTilesetMifButton.TabIndex = 4;
            this.makeTilesetMifButton.Text = "Make Mif";
            this.makeTilesetMifButton.UseVisualStyleBackColor = true;
            this.makeTilesetMifButton.Click += new System.EventHandler(this.makeTilesetMifButton_Click);
            // 
            // makeFromTextFileButton
            // 
            this.makeFromTextFileButton.Location = new System.Drawing.Point(6, 164);
            this.makeFromTextFileButton.Name = "makeFromTextFileButton";
            this.makeFromTextFileButton.Size = new System.Drawing.Size(120, 50);
            this.makeFromTextFileButton.TabIndex = 5;
            this.makeFromTextFileButton.Text = "Import From Text File";
            this.makeFromTextFileButton.UseVisualStyleBackColor = true;
            this.makeFromTextFileButton.Click += new System.EventHandler(this.importFromTextFileButton_Click);
            // 
            // removeSelectedListItemButton
            // 
            this.removeSelectedListItemButton.Location = new System.Drawing.Point(6, 78);
            this.removeSelectedListItemButton.Name = "removeSelectedListItemButton";
            this.removeSelectedListItemButton.Size = new System.Drawing.Size(120, 41);
            this.removeSelectedListItemButton.TabIndex = 6;
            this.removeSelectedListItemButton.Text = "Remove";
            this.removeSelectedListItemButton.UseVisualStyleBackColor = true;
            this.removeSelectedListItemButton.Click += new System.EventHandler(this.removeSelectedListItemButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "List of tiles to combine into a mif or hex:";
            // 
            // moveTileUpButton
            // 
            this.moveTileUpButton.Location = new System.Drawing.Point(6, 214);
            this.moveTileUpButton.Name = "moveTileUpButton";
            this.moveTileUpButton.Size = new System.Drawing.Size(50, 37);
            this.moveTileUpButton.TabIndex = 8;
            this.moveTileUpButton.Text = "↑";
            this.moveTileUpButton.UseVisualStyleBackColor = true;
            this.moveTileUpButton.Click += new System.EventHandler(this.moveTileUpButton_Click);
            // 
            // moveTileDownButton
            // 
            this.moveTileDownButton.Location = new System.Drawing.Point(77, 214);
            this.moveTileDownButton.Name = "moveTileDownButton";
            this.moveTileDownButton.Size = new System.Drawing.Size(49, 37);
            this.moveTileDownButton.TabIndex = 9;
            this.moveTileDownButton.Text = "↓";
            this.moveTileDownButton.UseVisualStyleBackColor = true;
            this.moveTileDownButton.Click += new System.EventHandler(this.moveTileDownButton_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(562, 381);
            this.tabControl1.TabIndex = 10;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.removeAllListItemsButton);
            this.tabPage1.Controls.Add(this.hexMakerButton);
            this.tabPage1.Controls.Add(this.addTileButton);
            this.tabPage1.Controls.Add(this.moveTileDownButton);
            this.tabPage1.Controls.Add(this.tilesListBox);
            this.tabPage1.Controls.Add(this.moveTileUpButton);
            this.tabPage1.Controls.Add(this.makeTilesetMifButton);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.makeFromTextFileButton);
            this.tabPage1.Controls.Add(this.removeSelectedListItemButton);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(554, 348);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Combine Tiles";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // removeAllListItemsButton
            // 
            this.removeAllListItemsButton.Location = new System.Drawing.Point(10, 125);
            this.removeAllListItemsButton.Name = "removeAllListItemsButton";
            this.removeAllListItemsButton.Size = new System.Drawing.Size(116, 33);
            this.removeAllListItemsButton.TabIndex = 11;
            this.removeAllListItemsButton.Text = "Remove All";
            this.removeAllListItemsButton.UseVisualStyleBackColor = true;
            this.removeAllListItemsButton.Click += new System.EventHandler(this.removeAllListItemsButton_Click);
            // 
            // hexMakerButton
            // 
            this.hexMakerButton.Location = new System.Drawing.Point(6, 305);
            this.hexMakerButton.Name = "hexMakerButton";
            this.hexMakerButton.Size = new System.Drawing.Size(120, 34);
            this.hexMakerButton.TabIndex = 10;
            this.hexMakerButton.Text = "Make Hex";
            this.hexMakerButton.UseVisualStyleBackColor = true;
            this.hexMakerButton.Click += new System.EventHandler(this.hexMakerButton_Click_1);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.seperationHeightNumbox);
            this.tabPage2.Controls.Add(this.seperationWidthNumbox);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.tileSeperatorButton);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(554, 348);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Seperator";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(167, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Height:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(167, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Width:";
            // 
            // seperationHeightNumbox
            // 
            this.seperationHeightNumbox.Location = new System.Drawing.Point(233, 78);
            this.seperationHeightNumbox.Maximum = new decimal(new int[] {
            480,
            0,
            0,
            0});
            this.seperationHeightNumbox.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.seperationHeightNumbox.Name = "seperationHeightNumbox";
            this.seperationHeightNumbox.Size = new System.Drawing.Size(120, 26);
            this.seperationHeightNumbox.TabIndex = 3;
            this.seperationHeightNumbox.Value = new decimal(new int[] {
            32,
            0,
            0,
            0});
            // 
            // seperationWidthNumbox
            // 
            this.seperationWidthNumbox.Location = new System.Drawing.Point(233, 42);
            this.seperationWidthNumbox.Maximum = new decimal(new int[] {
            640,
            0,
            0,
            0});
            this.seperationWidthNumbox.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.seperationWidthNumbox.Name = "seperationWidthNumbox";
            this.seperationWidthNumbox.Size = new System.Drawing.Size(120, 26);
            this.seperationWidthNumbox.TabIndex = 2;
            this.seperationWidthNumbox.Value = new decimal(new int[] {
            32,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(163, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(333, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Seperates a given image to WidthxHeight tiles";
            // 
            // tileSeperatorButton
            // 
            this.tileSeperatorButton.Location = new System.Drawing.Point(7, 7);
            this.tileSeperatorButton.Name = "tileSeperatorButton";
            this.tileSeperatorButton.Size = new System.Drawing.Size(149, 97);
            this.tileSeperatorButton.TabIndex = 0;
            this.tileSeperatorButton.Text = "Seperate To Tiles";
            this.tileSeperatorButton.UseVisualStyleBackColor = true;
            this.tileSeperatorButton.Click += new System.EventHandler(this.tileSeperatorButton_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.previewColorConversionButton);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.mainButton);
            this.tabPage3.Controls.Add(this.resizeButton);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(554, 348);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Misc";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(246, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(272, 60);
            this.label2.TabIndex = 2;
            this.label2.Text = "Scales the image down proportionally\r\nthen places it on the top left corner of\r\na" +
    " white 480x640 bitmap";
            // 
            // previewColorConversionButton
            // 
            this.previewColorConversionButton.Location = new System.Drawing.Point(321, 4);
            this.previewColorConversionButton.Name = "previewColorConversionButton";
            this.previewColorConversionButton.Size = new System.Drawing.Size(167, 146);
            this.previewColorConversionButton.TabIndex = 3;
            this.previewColorConversionButton.Text = "Preview Color Conversion";
            this.previewColorConversionButton.UseVisualStyleBackColor = true;
            this.previewColorConversionButton.Click += new System.EventHandler(this.previewColorConversionButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(586, 405);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.seperationHeightNumbox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.seperationWidthNumbox)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button mainButton;
        private System.Windows.Forms.Button resizeButton;
        private System.Windows.Forms.ListBox tilesListBox;
        private System.Windows.Forms.Button addTileButton;
        private System.Windows.Forms.Button makeTilesetMifButton;
        private System.Windows.Forms.Button makeFromTextFileButton;
        private System.Windows.Forms.Button removeSelectedListItemButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button moveTileUpButton;
        private System.Windows.Forms.Button moveTileDownButton;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button tileSeperatorButton;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.Button hexMakerButton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown seperationHeightNumbox;
        private System.Windows.Forms.NumericUpDown seperationWidthNumbox;
        private System.Windows.Forms.Button removeAllListItemsButton;
        private System.Windows.Forms.Button previewColorConversionButton;
    }
}

