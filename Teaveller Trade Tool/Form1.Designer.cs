namespace Teaveller_Trade_Tool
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            generate = new Button();
            clear = new Button();
            population = new NumericUpDown();
            label1 = new Label();
            Ag = new CheckBox();
            As = new CheckBox();
            Ba = new CheckBox();
            De = new CheckBox();
            Fl = new CheckBox();
            Ga = new CheckBox();
            Hi = new CheckBox();
            Ht = new CheckBox();
            Ic = new CheckBox();
            In = new CheckBox();
            Lo = new CheckBox();
            Lt = new CheckBox();
            Na = new CheckBox();
            Ni = new CheckBox();
            Po = new CheckBox();
            Ri = new CheckBox();
            Va = new CheckBox();
            Wa = new CheckBox();
            blackMarketCheck = new CheckBox();
            output = new DataGridView();
            outputKey = new DataGridViewTextBoxColumn();
            outputType = new DataGridViewTextBoxColumn();
            outputNumAvail = new DataGridViewTextBoxColumn();
            outputBasePrice = new DataGridViewTextBoxColumn();
            outputPurchaseDM = new DataGridViewTextBoxColumn();
            outputSaleDM = new DataGridViewTextBoxColumn();
            Amb = new CheckBox();
            Red = new CheckBox();
            SaleMode = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)population).BeginInit();
            ((System.ComponentModel.ISupportInitialize)output).BeginInit();
            SuspendLayout();
            // 
            // generate
            // 
            generate.Location = new Point(21, 12);
            generate.Name = "generate";
            generate.Size = new Size(112, 34);
            generate.TabIndex = 0;
            generate.Text = "Generate";
            generate.UseVisualStyleBackColor = true;
            generate.Click += button1_Click;
            // 
            // clear
            // 
            clear.Location = new Point(139, 12);
            clear.Name = "clear";
            clear.Size = new Size(112, 34);
            clear.TabIndex = 1;
            clear.Text = "Clear";
            clear.UseVisualStyleBackColor = true;
            clear.Click += button2_Click;
            // 
            // population
            // 
            population.Hexadecimal = true;
            population.Location = new Point(147, 52);
            population.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            population.Name = "population";
            population.Size = new Size(180, 31);
            population.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 54);
            label1.Name = "label1";
            label1.Size = new Size(97, 25);
            label1.TabIndex = 3;
            label1.Text = "Population";
            // 
            // Ag
            // 
            Ag.AutoSize = true;
            Ag.Location = new Point(21, 89);
            Ag.Name = "Ag";
            Ag.Size = new Size(166, 29);
            Ag.TabIndex = 4;
            Ag.Text = "Agricultural (Ag)";
            Ag.UseVisualStyleBackColor = true;
            // 
            // As
            // 
            As.AutoSize = true;
            As.Location = new Point(206, 89);
            As.Name = "As";
            As.Size = new Size(148, 29);
            As.TabIndex = 5;
            As.Text = "Asteroids (As)";
            As.UseVisualStyleBackColor = true;
            // 
            // Ba
            // 
            Ba.AutoSize = true;
            Ba.Location = new Point(21, 124);
            Ba.Name = "Ba";
            Ba.Size = new Size(122, 29);
            Ba.TabIndex = 6;
            Ba.Text = "Barren (Ba)";
            Ba.UseVisualStyleBackColor = true;
            // 
            // De
            // 
            De.AutoSize = true;
            De.Location = new Point(206, 124);
            De.Name = "De";
            De.Size = new Size(126, 29);
            De.TabIndex = 7;
            De.Text = "Desert (De)";
            De.UseVisualStyleBackColor = true;
            // 
            // Fl
            // 
            Fl.AutoSize = true;
            Fl.Location = new Point(206, 194);
            Fl.Name = "Fl";
            Fl.Size = new Size(167, 29);
            Fl.TabIndex = 11;
            Fl.Text = "Fluid Oceans (Fl)";
            Fl.UseVisualStyleBackColor = true;
            // 
            // Ga
            // 
            Ga.AutoSize = true;
            Ga.Location = new Point(21, 194);
            Ga.Name = "Ga";
            Ga.Size = new Size(131, 29);
            Ga.TabIndex = 10;
            Ga.Text = "Garden (Ga)";
            Ga.UseVisualStyleBackColor = true;
            // 
            // Hi
            // 
            Hi.AutoSize = true;
            Hi.Location = new Point(206, 159);
            Hi.Name = "Hi";
            Hi.Size = new Size(198, 29);
            Hi.TabIndex = 9;
            Hi.Text = "High Population (Hi)";
            Hi.UseVisualStyleBackColor = true;
            // 
            // Ht
            // 
            Ht.AutoSize = true;
            Ht.Location = new Point(21, 159);
            Ht.Name = "Ht";
            Ht.Size = new Size(149, 29);
            Ht.TabIndex = 8;
            Ht.Text = "High Tech (Ht)";
            Ht.UseVisualStyleBackColor = true;
            // 
            // Ic
            // 
            Ic.AutoSize = true;
            Ic.Location = new Point(206, 264);
            Ic.Name = "Ic";
            Ic.Size = new Size(157, 29);
            Ic.TabIndex = 15;
            Ic.Text = "Ice-Capped (Ic)";
            Ic.UseVisualStyleBackColor = true;
            // 
            // In
            // 
            In.AutoSize = true;
            In.Location = new Point(21, 264);
            In.Name = "In";
            In.Size = new Size(141, 29);
            In.TabIndex = 14;
            In.Text = "Industrial (In)";
            In.UseVisualStyleBackColor = true;
            // 
            // Lo
            // 
            Lo.AutoSize = true;
            Lo.Location = new Point(206, 229);
            Lo.Name = "Lo";
            Lo.Size = new Size(194, 29);
            Lo.TabIndex = 13;
            Lo.Text = "Low Population (Lo)";
            Lo.UseVisualStyleBackColor = true;
            // 
            // Lt
            // 
            Lt.AutoSize = true;
            Lt.Location = new Point(21, 229);
            Lt.Name = "Lt";
            Lt.Size = new Size(138, 29);
            Lt.TabIndex = 12;
            Lt.Text = "Low Tech (Lt)";
            Lt.UseVisualStyleBackColor = true;
            // 
            // Na
            // 
            Na.AutoSize = true;
            Na.Location = new Point(206, 334);
            Na.Name = "Na";
            Na.Size = new Size(206, 29);
            Na.TabIndex = 19;
            Na.Text = "Non-Agricultural (Na)";
            Na.UseVisualStyleBackColor = true;
            // 
            // Ni
            // 
            Ni.AutoSize = true;
            Ni.Location = new Point(21, 334);
            Ni.Name = "Ni";
            Ni.Size = new Size(184, 29);
            Ni.TabIndex = 18;
            Ni.Text = "Non-Industrial (Ni)";
            Ni.UseVisualStyleBackColor = true;
            // 
            // Po
            // 
            Po.AutoSize = true;
            Po.Location = new Point(206, 299);
            Po.Name = "Po";
            Po.Size = new Size(110, 29);
            Po.TabIndex = 17;
            Po.Text = "Poor (Po)";
            Po.UseVisualStyleBackColor = true;
            // 
            // Ri
            // 
            Ri.AutoSize = true;
            Ri.Location = new Point(21, 299);
            Ri.Name = "Ri";
            Ri.Size = new Size(101, 29);
            Ri.TabIndex = 16;
            Ri.Text = "Rich (Ri)";
            Ri.UseVisualStyleBackColor = true;
            // 
            // Va
            // 
            Va.AutoSize = true;
            Va.Location = new Point(21, 369);
            Va.Name = "Va";
            Va.Size = new Size(135, 29);
            Va.TabIndex = 20;
            Va.Text = "Vacuum (Va)";
            Va.UseVisualStyleBackColor = true;
            // 
            // Wa
            // 
            Wa.AutoSize = true;
            Wa.Location = new Point(206, 369);
            Wa.Name = "Wa";
            Wa.Size = new Size(177, 29);
            Wa.TabIndex = 21;
            Wa.Text = "Water World (Wa)";
            Wa.UseVisualStyleBackColor = true;
            // 
            // blackMarketCheck
            // 
            blackMarketCheck.AutoSize = true;
            blackMarketCheck.Location = new Point(21, 404);
            blackMarketCheck.Name = "blackMarketCheck";
            blackMarketCheck.Size = new Size(138, 29);
            blackMarketCheck.TabIndex = 23;
            blackMarketCheck.Text = "Black Market";
            blackMarketCheck.UseVisualStyleBackColor = true;
            // 
            // output
            // 
            output.AllowUserToAddRows = false;
            output.AllowUserToDeleteRows = false;
            output.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            output.Columns.AddRange(new DataGridViewColumn[] { outputKey, outputType, outputNumAvail, outputBasePrice, outputPurchaseDM, outputSaleDM });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            output.DefaultCellStyle = dataGridViewCellStyle1;
            output.EditMode = DataGridViewEditMode.EditProgrammatically;
            output.Location = new Point(418, 12);
            output.Name = "output";
            output.ReadOnly = true;
            output.RowHeadersWidth = 62;
            output.Size = new Size(830, 480);
            output.TabIndex = 24;
            // 
            // outputKey
            // 
            outputKey.HeaderText = "Key";
            outputKey.MinimumWidth = 8;
            outputKey.Name = "outputKey";
            outputKey.ReadOnly = true;
            outputKey.Width = 50;
            // 
            // outputType
            // 
            outputType.HeaderText = "Type";
            outputType.MinimumWidth = 8;
            outputType.Name = "outputType";
            outputType.ReadOnly = true;
            outputType.Width = 340;
            // 
            // outputNumAvail
            // 
            outputNumAvail.HeaderText = "NumAvail";
            outputNumAvail.MinimumWidth = 8;
            outputNumAvail.Name = "outputNumAvail";
            outputNumAvail.ReadOnly = true;
            outputNumAvail.Width = 60;
            // 
            // outputBasePrice
            // 
            outputBasePrice.HeaderText = "Base Price";
            outputBasePrice.MinimumWidth = 8;
            outputBasePrice.Name = "outputBasePrice";
            outputBasePrice.ReadOnly = true;
            outputBasePrice.Width = 200;
            // 
            // outputPurchaseDM
            // 
            outputPurchaseDM.HeaderText = "Purchase DM";
            outputPurchaseDM.MinimumWidth = 8;
            outputPurchaseDM.Name = "outputPurchaseDM";
            outputPurchaseDM.ReadOnly = true;
            outputPurchaseDM.Width = 60;
            // 
            // outputSaleDM
            // 
            outputSaleDM.HeaderText = "Sale DM";
            outputSaleDM.MinimumWidth = 8;
            outputSaleDM.Name = "outputSaleDM";
            outputSaleDM.ReadOnly = true;
            outputSaleDM.Width = 60;
            // 
            // Amb
            // 
            Amb.AutoSize = true;
            Amb.Location = new Point(206, 404);
            Amb.Name = "Amb";
            Amb.Size = new Size(137, 29);
            Amb.TabIndex = 25;
            Amb.Text = "Amber Zone";
            Amb.UseVisualStyleBackColor = true;
            // 
            // Red
            // 
            Red.AutoSize = true;
            Red.Location = new Point(21, 439);
            Red.Name = "Red";
            Red.Size = new Size(113, 29);
            Red.TabIndex = 26;
            Red.Text = "Red Zone";
            Red.UseVisualStyleBackColor = true;
            // 
            // SaleMode
            // 
            SaleMode.AutoSize = true;
            SaleMode.Location = new Point(257, 16);
            SaleMode.Name = "SaleMode";
            SaleMode.Size = new Size(122, 29);
            SaleMode.TabIndex = 27;
            SaleMode.Text = "Sale Mode";
            SaleMode.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1258, 544);
            Controls.Add(SaleMode);
            Controls.Add(Red);
            Controls.Add(Amb);
            Controls.Add(output);
            Controls.Add(blackMarketCheck);
            Controls.Add(Wa);
            Controls.Add(Va);
            Controls.Add(Na);
            Controls.Add(Ni);
            Controls.Add(Po);
            Controls.Add(Ri);
            Controls.Add(Ic);
            Controls.Add(In);
            Controls.Add(Lo);
            Controls.Add(Lt);
            Controls.Add(Fl);
            Controls.Add(Ga);
            Controls.Add(Hi);
            Controls.Add(Ht);
            Controls.Add(De);
            Controls.Add(Ba);
            Controls.Add(As);
            Controls.Add(Ag);
            Controls.Add(label1);
            Controls.Add(population);
            Controls.Add(clear);
            Controls.Add(generate);
            Name = "Form1";
            Text = "Traveller Trade Tool";
            ((System.ComponentModel.ISupportInitialize)population).EndInit();
            ((System.ComponentModel.ISupportInitialize)output).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button generate;
        private Button clear;
        private NumericUpDown population;
        private Label label1;
        private CheckBox Ag;
        private CheckBox As;
        private CheckBox Ba;
        private CheckBox De;
        private CheckBox Fl;
        private CheckBox Ga;
        private CheckBox Hi;
        private CheckBox Ht;
        private CheckBox Ic;
        private CheckBox In;
        private CheckBox Lo;
        private CheckBox Lt;
        private CheckBox Na;
        private CheckBox Ni;
        private CheckBox Po;
        private CheckBox Ri;
        private CheckBox Va;
        private CheckBox Wa;
        private CheckBox blackMarketCheck;
        private DataGridView output;
        private CheckBox Amb;
        private CheckBox Red;
        private DataGridViewTextBoxColumn outputKey;
        private DataGridViewTextBoxColumn outputType;
        private DataGridViewTextBoxColumn outputNumAvail;
        private DataGridViewTextBoxColumn outputBasePrice;
        private DataGridViewTextBoxColumn outputPurchaseDM;
        private DataGridViewTextBoxColumn outputSaleDM;
        private CheckBox SaleMode;
    }
}
