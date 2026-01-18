namespace ProjectElectricLocomotive
{
    partial class FormLocomotiveConfig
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
            groupBoxConfig = new GroupBox();
            groupBoxColors = new GroupBox();
            panelPurple = new Panel();
            panelYellow = new Panel();
            panelBlack = new Panel();
            panelBlue = new Panel();
            panelGray = new Panel();
            panelWhite = new Panel();
            panelGreen = new Panel();
            panelRed = new Panel();
            checkBoxBattery = new CheckBox();
            checkBoxHorns = new CheckBox();
            numericUpDownWeight = new NumericUpDown();
            labelWeight = new Label();
            numericUpDownSpeed = new NumericUpDown();
            labelSpeed = new Label();
            labelModifiedObject = new Label();
            labelSimpleObject = new Label();
            pictureBoxObject = new PictureBox();
            buttonAdd = new Button();
            buttonCancel = new Button();
            panelObject = new Panel();
            labelAdditionalColor = new Label();
            labelBaseColor = new Label();
            groupBoxConfig.SuspendLayout();
            groupBoxColors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxObject).BeginInit();
            panelObject.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxConfig
            // 
            groupBoxConfig.Controls.Add(groupBoxColors);
            groupBoxConfig.Controls.Add(checkBoxBattery);
            groupBoxConfig.Controls.Add(checkBoxHorns);
            groupBoxConfig.Controls.Add(numericUpDownWeight);
            groupBoxConfig.Controls.Add(labelWeight);
            groupBoxConfig.Controls.Add(numericUpDownSpeed);
            groupBoxConfig.Controls.Add(labelSpeed);
            groupBoxConfig.Controls.Add(labelModifiedObject);
            groupBoxConfig.Controls.Add(labelSimpleObject);
            groupBoxConfig.Dock = DockStyle.Left;
            groupBoxConfig.Location = new Point(0, 0);
            groupBoxConfig.Name = "groupBoxConfig";
            groupBoxConfig.Size = new Size(544, 171);
            groupBoxConfig.TabIndex = 0;
            groupBoxConfig.TabStop = false;
            groupBoxConfig.Text = "Параметры";
            // 
            // groupBoxColors
            // 
            groupBoxColors.Controls.Add(panelPurple);
            groupBoxColors.Controls.Add(panelYellow);
            groupBoxColors.Controls.Add(panelBlack);
            groupBoxColors.Controls.Add(panelBlue);
            groupBoxColors.Controls.Add(panelGray);
            groupBoxColors.Controls.Add(panelWhite);
            groupBoxColors.Controls.Add(panelGreen);
            groupBoxColors.Controls.Add(panelRed);
            groupBoxColors.Location = new Point(262, 12);
            groupBoxColors.Name = "groupBoxColors";
            groupBoxColors.Size = new Size(254, 103);
            groupBoxColors.TabIndex = 8;
            groupBoxColors.TabStop = false;
            groupBoxColors.Text = "Цвета";
            // 
            // panelPurple
            // 
            panelPurple.BackColor = Color.Purple;
            panelPurple.Location = new Point(210, 68);
            panelPurple.Name = "panelPurple";
            panelPurple.Size = new Size(38, 29);
            panelPurple.TabIndex = 7;
            // 
            // panelYellow
            // 
            panelYellow.BackColor = Color.Yellow;
            panelYellow.Location = new Point(210, 22);
            panelYellow.Name = "panelYellow";
            panelYellow.Size = new Size(38, 29);
            panelYellow.TabIndex = 3;
            // 
            // panelBlack
            // 
            panelBlack.BackColor = Color.Black;
            panelBlack.Location = new Point(140, 68);
            panelBlack.Name = "panelBlack";
            panelBlack.Size = new Size(38, 29);
            panelBlack.TabIndex = 6;
            // 
            // panelBlue
            // 
            panelBlue.BackColor = Color.Blue;
            panelBlue.Location = new Point(140, 22);
            panelBlue.Name = "panelBlue";
            panelBlue.Size = new Size(38, 29);
            panelBlue.TabIndex = 2;
            // 
            // panelGray
            // 
            panelGray.BackColor = Color.Gray;
            panelGray.Location = new Point(72, 68);
            panelGray.Name = "panelGray";
            panelGray.Size = new Size(38, 29);
            panelGray.TabIndex = 5;
            // 
            // panelWhite
            // 
            panelWhite.BackColor = Color.White;
            panelWhite.Location = new Point(6, 68);
            panelWhite.Name = "panelWhite";
            panelWhite.Size = new Size(38, 29);
            panelWhite.TabIndex = 4;
            // 
            // panelGreen
            // 
            panelGreen.BackColor = Color.Green;
            panelGreen.Location = new Point(72, 22);
            panelGreen.Name = "panelGreen";
            panelGreen.Size = new Size(38, 29);
            panelGreen.TabIndex = 1;
            // 
            // panelRed
            // 
            panelRed.BackColor = Color.Red;
            panelRed.Location = new Point(6, 22);
            panelRed.Name = "panelRed";
            panelRed.Size = new Size(38, 29);
            panelRed.TabIndex = 0;
            panelRed.MouseDown += Panel_MouseDown;
            // 
            // checkBoxBattery
            // 
            checkBoxBattery.AutoSize = true;
            checkBoxBattery.Location = new Point(6, 128);
            checkBoxBattery.Name = "checkBoxBattery";
            checkBoxBattery.Size = new Size(231, 19);
            checkBoxBattery.TabIndex = 7;
            checkBoxBattery.Text = "Признак наличия места под батарею";
            checkBoxBattery.UseVisualStyleBackColor = true;
            // 
            // checkBoxHorns
            // 
            checkBoxHorns.AutoSize = true;
            checkBoxHorns.Location = new Point(6, 103);
            checkBoxHorns.Name = "checkBoxHorns";
            checkBoxHorns.Size = new Size(168, 19);
            checkBoxHorns.TabIndex = 6;
            checkBoxHorns.Text = "Признак наличия \"рогов\"";
            checkBoxHorns.UseVisualStyleBackColor = true;
            // 
            // numericUpDownWeight
            // 
            numericUpDownWeight.Location = new Point(74, 63);
            numericUpDownWeight.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownWeight.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numericUpDownWeight.Name = "numericUpDownWeight";
            numericUpDownWeight.Size = new Size(120, 23);
            numericUpDownWeight.TabIndex = 5;
            numericUpDownWeight.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // labelWeight
            // 
            labelWeight.AutoSize = true;
            labelWeight.Location = new Point(6, 65);
            labelWeight.Name = "labelWeight";
            labelWeight.Size = new Size(29, 15);
            labelWeight.TabIndex = 4;
            labelWeight.Text = "Вес:";
            // 
            // numericUpDownSpeed
            // 
            numericUpDownSpeed.Location = new Point(74, 30);
            numericUpDownSpeed.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownSpeed.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numericUpDownSpeed.Name = "numericUpDownSpeed";
            numericUpDownSpeed.Size = new Size(120, 23);
            numericUpDownSpeed.TabIndex = 3;
            numericUpDownSpeed.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // labelSpeed
            // 
            labelSpeed.AutoSize = true;
            labelSpeed.Location = new Point(6, 30);
            labelSpeed.Name = "labelSpeed";
            labelSpeed.Size = new Size(62, 15);
            labelSpeed.TabIndex = 2;
            labelSpeed.Text = "Скорость:";
            // 
            // labelModifiedObject
            // 
            labelModifiedObject.BorderStyle = BorderStyle.FixedSingle;
            labelModifiedObject.Location = new Point(416, 118);
            labelModifiedObject.Name = "labelModifiedObject";
            labelModifiedObject.Size = new Size(100, 36);
            labelModifiedObject.TabIndex = 1;
            labelModifiedObject.Text = "Продвинутый";
            labelModifiedObject.TextAlign = ContentAlignment.MiddleCenter;
            labelModifiedObject.MouseDown += LabelObject_MouseDown;
            // 
            // labelSimpleObject
            // 
            labelSimpleObject.BorderStyle = BorderStyle.FixedSingle;
            labelSimpleObject.Location = new Point(262, 118);
            labelSimpleObject.Name = "labelSimpleObject";
            labelSimpleObject.Size = new Size(100, 36);
            labelSimpleObject.TabIndex = 0;
            labelSimpleObject.Text = "Простой";
            labelSimpleObject.TextAlign = ContentAlignment.MiddleCenter;
            labelSimpleObject.MouseDown += LabelObject_MouseDown;
            // 
            // pictureBoxObject
            // 
            pictureBoxObject.Location = new Point(3, 34);
            pictureBoxObject.Name = "pictureBoxObject";
            pictureBoxObject.Size = new Size(148, 93);
            pictureBoxObject.TabIndex = 1;
            pictureBoxObject.TabStop = false;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(550, 136);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 2;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(631, 136);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // panelObject
            // 
            panelObject.AllowDrop = true;
            panelObject.Controls.Add(labelAdditionalColor);
            panelObject.Controls.Add(labelBaseColor);
            panelObject.Controls.Add(pictureBoxObject);
            panelObject.Location = new Point(550, 0);
            panelObject.Name = "panelObject";
            panelObject.Size = new Size(156, 130);
            panelObject.TabIndex = 4;
            panelObject.DragDrop += PanelObject_DragDrop;
            panelObject.DragEnter += PanelObject_DragEnter;
            // 
            // labelAdditionalColor
            // 
            labelAdditionalColor.AllowDrop = true;
            labelAdditionalColor.BorderStyle = BorderStyle.FixedSingle;
            labelAdditionalColor.Location = new Point(81, 9);
            labelAdditionalColor.Name = "labelAdditionalColor";
            labelAdditionalColor.Size = new Size(70, 18);
            labelAdditionalColor.TabIndex = 10;
            labelAdditionalColor.Text = "Доп.цвет";
            labelAdditionalColor.TextAlign = ContentAlignment.MiddleCenter;
            labelAdditionalColor.DragDrop += LabelColor_DragDrop;
            labelAdditionalColor.DragEnter += LabelObject_DragEnter;
            // 
            // labelBaseColor
            // 
            labelBaseColor.AllowDrop = true;
            labelBaseColor.BorderStyle = BorderStyle.FixedSingle;
            labelBaseColor.Location = new Point(3, 9);
            labelBaseColor.Name = "labelBaseColor";
            labelBaseColor.Size = new Size(62, 18);
            labelBaseColor.TabIndex = 9;
            labelBaseColor.Text = "Цвет";
            labelBaseColor.TextAlign = ContentAlignment.MiddleCenter;
            labelBaseColor.DragDrop += LabelColor_DragDrop;
            labelBaseColor.DragEnter += LabelObject_DragEnter;
            // 
            // FormLocomotiveConfig
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(713, 171);
            Controls.Add(panelObject);
            Controls.Add(buttonCancel);
            Controls.Add(buttonAdd);
            Controls.Add(groupBoxConfig);
            Name = "FormLocomotiveConfig";
            Text = "Создание объекта";
            groupBoxConfig.ResumeLayout(false);
            groupBoxConfig.PerformLayout();
            groupBoxColors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxObject).EndInit();
            panelObject.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxConfig;
        private Label labelSimpleObject;
        private Label labelWeight;
        private NumericUpDown numericUpDownSpeed;
        private Label labelSpeed;
        private Label labelModifiedObject;
        private CheckBox checkBoxHorns;
        private NumericUpDown numericUpDownWeight;
        private CheckBox checkBoxBattery;
        private GroupBox groupBoxColors;
        private Panel panelYellow;
        private Panel panelBlue;
        private Panel panelGreen;
        private Panel panelRed;
        private Panel panelPurple;
        private Panel panelBlack;
        private Panel panelGray;
        private Panel panelWhite;
        private PictureBox pictureBoxObject;
        private Button buttonAdd;
        private Button buttonCancel;
        private Panel panelObject;
        private Label labelBaseColor;
        private Label labelAdditionalColor;
    }
}