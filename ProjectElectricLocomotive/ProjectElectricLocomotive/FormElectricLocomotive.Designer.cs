namespace ProjectElectricLocomotive
{
    partial class FormElectricLocomotive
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
            pictureBoxElectricLocomotive = new PictureBox();
            buttonLeft = new Button();
            buttonDown = new Button();
            buttonRight = new Button();
            buttonUp = new Button();
            comboBoxStrategy = new ComboBox();
            buttonStrategyStep = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxElectricLocomotive).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxElectricLocomotive
            // 
            pictureBoxElectricLocomotive.Dock = DockStyle.Fill;
            pictureBoxElectricLocomotive.Location = new Point(0, 0);
            pictureBoxElectricLocomotive.Name = "pictureBoxElectricLocomotive";
            pictureBoxElectricLocomotive.Size = new Size(866, 479);
            pictureBoxElectricLocomotive.TabIndex = 0;
            pictureBoxElectricLocomotive.TabStop = false;
            // 
            // buttonLeft
            // 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackColor = Color.Snow;
            buttonLeft.BackgroundImage = Properties.Resources.buttonLeft;
            buttonLeft.BackgroundImageLayout = ImageLayout.Stretch;
            buttonLeft.Location = new Point(695, 405);
            buttonLeft.Name = "buttonLeft";
            buttonLeft.Size = new Size(45, 45);
            buttonLeft.TabIndex = 2;
            buttonLeft.UseVisualStyleBackColor = false;
            buttonLeft.Click += ButtonMove_Click;
            // 
            // buttonDown
            // 
            buttonDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDown.BackColor = Color.Snow;
            buttonDown.BackgroundImage = Properties.Resources.buttonDown;
            buttonDown.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDown.Location = new Point(746, 405);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new Size(45, 45);
            buttonDown.TabIndex = 3;
            buttonDown.UseVisualStyleBackColor = false;
            buttonDown.Click += ButtonMove_Click;
            // 
            // buttonRight
            // 
            buttonRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRight.BackColor = Color.Snow;
            buttonRight.BackgroundImage = Properties.Resources.buttonRight;
            buttonRight.BackgroundImageLayout = ImageLayout.Stretch;
            buttonRight.Location = new Point(795, 405);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(45, 45);
            buttonRight.TabIndex = 4;
            buttonRight.UseVisualStyleBackColor = false;
            buttonRight.Click += ButtonMove_Click;
            // 
            // buttonUp
            // 
            buttonUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUp.BackColor = Color.Snow;
            buttonUp.BackgroundImage = Properties.Resources.buttonUp;
            buttonUp.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUp.Location = new Point(746, 354);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new Size(45, 45);
            buttonUp.TabIndex = 5;
            buttonUp.UseVisualStyleBackColor = false;
            buttonUp.Click += ButtonMove_Click;
            // 
            // comboBoxStrategy
            // 
            comboBoxStrategy.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStrategy.FormattingEnabled = true;
            comboBoxStrategy.Items.AddRange(new object[] { "К центру", "К краю" });
            comboBoxStrategy.Location = new Point(733, 24);
            comboBoxStrategy.Name = "comboBoxStrategy";
            comboBoxStrategy.Size = new Size(121, 23);
            comboBoxStrategy.TabIndex = 7;
            // 
            // buttonStrategyStep
            // 
            buttonStrategyStep.Location = new Point(764, 72);
            buttonStrategyStep.Name = "buttonStrategyStep";
            buttonStrategyStep.Size = new Size(90, 33);
            buttonStrategyStep.TabIndex = 8;
            buttonStrategyStep.Text = "Шаг";
            buttonStrategyStep.UseVisualStyleBackColor = true;
            buttonStrategyStep.Click += buttonStrategyStep_Click;
            // 
            // FormElectricLocomotive
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 479);
            Controls.Add(buttonStrategyStep);
            Controls.Add(comboBoxStrategy);
            Controls.Add(buttonUp);
            Controls.Add(buttonRight);
            Controls.Add(buttonDown);
            Controls.Add(buttonLeft);
            Controls.Add(pictureBoxElectricLocomotive);
            Name = "FormElectricLocomotive";
            Text = "Электровоз";
            ((System.ComponentModel.ISupportInitialize)pictureBoxElectricLocomotive).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxElectricLocomotive;
        private Button buttonLeft;
        private Button buttonDown;
        private Button buttonRight;
        private Button buttonUp;
        private ComboBox comboBoxStrategy;
        private Button buttonStrategyStep;
    }
}