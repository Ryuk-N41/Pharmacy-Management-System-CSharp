namespace Pharmacy.usercontrolspharmacist
{
    partial class Uc_AddMedicine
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMedName = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txtMedName = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.kryptonContextMenu1 = new ComponentFactory.Krypton.Toolkit.KryptonContextMenu();
            this.lblMFG = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txtMFG = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.lblMedCat = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.comboMedCat = new System.Windows.Forms.ComboBox();
            this.lblMfgDate = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.dateMFG = new ComponentFactory.Krypton.Toolkit.KryptonDateTimePicker();
            this.dateExpiry = new ComponentFactory.Krypton.Toolkit.KryptonDateTimePicker();
            this.lblExp = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lblMedID = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txtMedID = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.lblAddU = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lblAddQ = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txtAddU = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.txtAddQ = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.kryptonButton1 = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblMedName
            // 
            this.lblMedName.Location = new System.Drawing.Point(78, 54);
            this.lblMedName.Name = "lblMedName";
            this.lblMedName.Size = new System.Drawing.Size(221, 40);
            this.lblMedName.StateNormal.ShortText.Font = new System.Drawing.Font("Microsoft PhagsPa", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedName.TabIndex = 0;
            this.lblMedName.Values.Text = "Medicine Name";
            this.lblMedName.Paint += new System.Windows.Forms.PaintEventHandler(this.kryptonLabel1_Paint);
            // 
            // txtMedName
            // 
            this.txtMedName.Location = new System.Drawing.Point(87, 100);
            this.txtMedName.Name = "txtMedName";
            this.txtMedName.Size = new System.Drawing.Size(282, 47);
            this.txtMedName.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.txtMedName.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtMedName.StateCommon.Border.Rounding = 20;
            this.txtMedName.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedName.StateNormal.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedName.TabIndex = 1;
            this.txtMedName.TextChanged += new System.EventHandler(this.txtMedName_TextChanged);
            // 
            // lblMFG
            // 
            this.lblMFG.Location = new System.Drawing.Point(78, 168);
            this.lblMFG.Name = "lblMFG";
            this.lblMFG.Size = new System.Drawing.Size(199, 39);
            this.lblMFG.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMFG.TabIndex = 2;
            this.lblMFG.Values.Text = "Manufacturer";
            // 
            // txtMFG
            // 
            this.txtMFG.Location = new System.Drawing.Point(87, 213);
            this.txtMFG.Name = "txtMFG";
            this.txtMFG.Size = new System.Drawing.Size(282, 47);
            this.txtMFG.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtMFG.StateCommon.Border.Rounding = 20;
            this.txtMFG.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMFG.TabIndex = 3;
            this.txtMFG.TextChanged += new System.EventHandler(this.txtMFG_TextChanged);
            // 
            // lblMedCat
            // 
            this.lblMedCat.Location = new System.Drawing.Point(78, 290);
            this.lblMedCat.Name = "lblMedCat";
            this.lblMedCat.Size = new System.Drawing.Size(142, 39);
            this.lblMedCat.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedCat.TabIndex = 4;
            this.lblMedCat.Values.Text = "Category";
            this.lblMedCat.Paint += new System.Windows.Forms.PaintEventHandler(this.kryptonLabel3_Paint);
            // 
            // comboMedCat
            // 
            this.comboMedCat.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboMedCat.FormattingEnabled = true;
            this.comboMedCat.Items.AddRange(new object[] {
            "Paracetamol",
            "Painkiller",
            "Antibiotics",
            "Antifungal",
            "Antacid",
            "Aspirin",
            "Anti-depressents"});
            this.comboMedCat.Location = new System.Drawing.Point(87, 335);
            this.comboMedCat.Name = "comboMedCat";
            this.comboMedCat.Size = new System.Drawing.Size(302, 37);
            this.comboMedCat.TabIndex = 5;
            this.comboMedCat.SelectedIndexChanged += new System.EventHandler(this.comboMedCat_SelectedIndexChanged);
            // 
            // lblMfgDate
            // 
            this.lblMfgDate.Location = new System.Drawing.Point(601, 55);
            this.lblMfgDate.Name = "lblMfgDate";
            this.lblMfgDate.Size = new System.Drawing.Size(287, 39);
            this.lblMfgDate.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMfgDate.TabIndex = 6;
            this.lblMfgDate.Values.Text = "Manufacturing Date";
            // 
            // dateMFG
            // 
            this.dateMFG.Location = new System.Drawing.Point(601, 118);
            this.dateMFG.Name = "dateMFG";
            this.dateMFG.Size = new System.Drawing.Size(293, 29);
            this.dateMFG.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateMFG.TabIndex = 7;
            this.dateMFG.ValueChanged += new System.EventHandler(this.dateMFG_ValueChanged);
            // 
            // dateExpiry
            // 
            this.dateExpiry.Location = new System.Drawing.Point(601, 231);
            this.dateExpiry.Name = "dateExpiry";
            this.dateExpiry.Size = new System.Drawing.Size(293, 29);
            this.dateExpiry.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateExpiry.TabIndex = 8;
            this.dateExpiry.ValueChanged += new System.EventHandler(this.dateExpiry_ValueChanged);
            // 
            // lblExp
            // 
            this.lblExp.Location = new System.Drawing.Point(601, 168);
            this.lblExp.Name = "lblExp";
            this.lblExp.Size = new System.Drawing.Size(176, 39);
            this.lblExp.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExp.TabIndex = 9;
            this.lblExp.Values.Text = "Expiry Date";
            // 
            // lblMedID
            // 
            this.lblMedID.Location = new System.Drawing.Point(601, 290);
            this.lblMedID.Name = "lblMedID";
            this.lblMedID.Size = new System.Drawing.Size(180, 39);
            this.lblMedID.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedID.TabIndex = 10;
            this.lblMedID.Values.Text = "Medicine ID";
            // 
            // txtMedID
            // 
            this.txtMedID.Location = new System.Drawing.Point(601, 335);
            this.txtMedID.Name = "txtMedID";
            this.txtMedID.Size = new System.Drawing.Size(252, 35);
            this.txtMedID.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtMedID.StateCommon.Border.Rounding = 20;
            this.txtMedID.TabIndex = 11;
            this.txtMedID.TextChanged += new System.EventHandler(this.txtMedID_TextChanged);
            // 
            // lblAddU
            // 
            this.lblAddU.Location = new System.Drawing.Point(87, 406);
            this.lblAddU.Name = "lblAddU";
            this.lblAddU.Size = new System.Drawing.Size(132, 38);
            this.lblAddU.StateCommon.ShortText.Font = new System.Drawing.Font("Roboto SemiCondensed", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddU.TabIndex = 12;
            this.lblAddU.Values.Text = "Unit Price";
            // 
            // lblAddQ
            // 
            this.lblAddQ.Location = new System.Drawing.Point(602, 376);
            this.lblAddQ.Name = "lblAddQ";
            this.lblAddQ.Size = new System.Drawing.Size(115, 38);
            this.lblAddQ.StateCommon.ShortText.Font = new System.Drawing.Font("Roboto SemiCondensed", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddQ.TabIndex = 13;
            this.lblAddQ.Values.Text = "Quantity";
            // 
            // txtAddU
            // 
            this.txtAddU.Location = new System.Drawing.Point(87, 450);
            this.txtAddU.Name = "txtAddU";
            this.txtAddU.Size = new System.Drawing.Size(119, 39);
            this.txtAddU.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtAddU.StateCommon.Border.Rounding = 20;
            this.txtAddU.StateCommon.Content.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddU.TabIndex = 14;
            this.txtAddU.TextChanged += new System.EventHandler(this.txtAddU_TextChanged);
            // 
            // txtAddQ
            // 
            this.txtAddQ.Location = new System.Drawing.Point(602, 420);
            this.txtAddQ.Name = "txtAddQ";
            this.txtAddQ.Size = new System.Drawing.Size(114, 39);
            this.txtAddQ.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtAddQ.StateCommon.Border.Rounding = 20;
            this.txtAddQ.StateCommon.Content.Font = new System.Drawing.Font("Roboto", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddQ.TabIndex = 15;
            this.txtAddQ.TextChanged += new System.EventHandler(this.txtAddQ_TextChanged);
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(602, 480);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.Size = new System.Drawing.Size(110, 47);
            this.kryptonButton1.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.kryptonButton1.StateCommon.Border.Rounding = 20;
            this.kryptonButton1.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Roboto ExtraBold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonButton1.TabIndex = 16;
            this.kryptonButton1.Values.Text = "Add";
            this.kryptonButton1.Click += new System.EventHandler(this.kryptonButton1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Location = new System.Drawing.Point(483, 54);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(5, 500);
            this.panel1.TabIndex = 17;
            // 
            // Uc_AddMedicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.kryptonButton1);
            this.Controls.Add(this.txtAddQ);
            this.Controls.Add(this.txtAddU);
            this.Controls.Add(this.lblAddQ);
            this.Controls.Add(this.lblAddU);
            this.Controls.Add(this.txtMedID);
            this.Controls.Add(this.lblMedID);
            this.Controls.Add(this.lblExp);
            this.Controls.Add(this.dateExpiry);
            this.Controls.Add(this.dateMFG);
            this.Controls.Add(this.lblMfgDate);
            this.Controls.Add(this.comboMedCat);
            this.Controls.Add(this.lblMedCat);
            this.Controls.Add(this.txtMFG);
            this.Controls.Add(this.lblMFG);
            this.Controls.Add(this.txtMedName);
            this.Controls.Add(this.lblMedName);
            this.Name = "Uc_AddMedicine";
            this.Size = new System.Drawing.Size(991, 684);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblMedName;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txtMedName;
        private ComponentFactory.Krypton.Toolkit.KryptonContextMenu kryptonContextMenu1;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblMFG;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txtMFG;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblMedCat;
        private System.Windows.Forms.ComboBox comboMedCat;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblMfgDate;
        private ComponentFactory.Krypton.Toolkit.KryptonDateTimePicker dateMFG;
        private ComponentFactory.Krypton.Toolkit.KryptonDateTimePicker dateExpiry;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblExp;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblMedID;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txtMedID;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblAddU;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lblAddQ;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txtAddU;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txtAddQ;
        private ComponentFactory.Krypton.Toolkit.KryptonButton kryptonButton1;
        private System.Windows.Forms.Panel panel1;
    }
}
