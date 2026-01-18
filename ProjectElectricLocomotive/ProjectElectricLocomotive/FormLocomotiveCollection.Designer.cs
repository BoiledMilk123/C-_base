namespace ProjectElectricLocomotive
{
    partial class FormLocomotiveCollection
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
            groupBoxTools = new GroupBox();
            buttonCreateCompany = new Button();
            comboBoxSelectorCompany = new ComboBox();
            panelCompanyTools = new Panel();
            buttonAddLocomotive = new Button();
            buttonRefresh = new Button();
            maskedTextBoxPosition = new MaskedTextBox();
            buttonGoToCheck = new Button();
            buttonRemoveLocomotive = new Button();
            panelStorage = new Panel();
            buttonCollectionDel = new Button();
            listBoxCollection = new ListBox();
            buttonCollectionAdd = new Button();
            radioButtonList = new RadioButton();
            radioButtonMassive = new RadioButton();
            textBoxCollectionName = new TextBox();
            labelCollectionName = new Label();
            pictureBox = new PictureBox();
            colorDialog1 = new ColorDialog();
            menuStrip = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            loadToolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
            buttonSortByColor = new Button();
            buttonSortByType = new Button();
            groupBoxTools.SuspendLayout();
            panelCompanyTools.SuspendLayout();
            panelStorage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTools
            // 
            groupBoxTools.Controls.Add(buttonCreateCompany);
            groupBoxTools.Controls.Add(comboBoxSelectorCompany);
            groupBoxTools.Controls.Add(panelCompanyTools);
            groupBoxTools.Controls.Add(panelStorage);
            groupBoxTools.Dock = DockStyle.Right;
            groupBoxTools.Location = new Point(640, 24);
            groupBoxTools.Name = "groupBoxTools";
            groupBoxTools.Size = new Size(200, 678);
            groupBoxTools.TabIndex = 0;
            groupBoxTools.TabStop = false;
            groupBoxTools.Text = "Инструменты";
            // 
            // buttonCreateCompany
            // 
            buttonCreateCompany.Location = new Point(6, 336);
            buttonCreateCompany.Name = "buttonCreateCompany";
            buttonCreateCompany.Size = new Size(188, 22);
            buttonCreateCompany.TabIndex = 7;
            buttonCreateCompany.Text = "Создать компанию";
            buttonCreateCompany.UseVisualStyleBackColor = true;
            buttonCreateCompany.Click += ButtonCreateCompany_Click;
            // 
            // comboBoxSelectorCompany
            // 
            comboBoxSelectorCompany.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxSelectorCompany.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSelectorCompany.FormattingEnabled = true;
            comboBoxSelectorCompany.Items.AddRange(new object[] { "Хранилище" });
            comboBoxSelectorCompany.Location = new Point(6, 307);
            comboBoxSelectorCompany.Name = "comboBoxSelectorCompany";
            comboBoxSelectorCompany.Size = new Size(182, 23);
            comboBoxSelectorCompany.TabIndex = 0;
            comboBoxSelectorCompany.SelectedIndexChanged += ComboBoxSelectorCompany_SelectedIndexChanged;
            // 
            // panelCompanyTools
            // 
            panelCompanyTools.Controls.Add(buttonSortByColor);
            panelCompanyTools.Controls.Add(buttonSortByType);
            panelCompanyTools.Controls.Add(buttonAddLocomotive);
            panelCompanyTools.Controls.Add(buttonRefresh);
            panelCompanyTools.Controls.Add(maskedTextBoxPosition);
            panelCompanyTools.Controls.Add(buttonGoToCheck);
            panelCompanyTools.Controls.Add(buttonRemoveLocomotive);
            panelCompanyTools.Dock = DockStyle.Bottom;
            panelCompanyTools.Enabled = false;
            panelCompanyTools.Location = new Point(3, 364);
            panelCompanyTools.Name = "panelCompanyTools";
            panelCompanyTools.Size = new Size(194, 311);
            panelCompanyTools.TabIndex = 8;
            // 
            // buttonAddLocomotive
            // 
            buttonAddLocomotive.Location = new Point(3, 3);
            buttonAddLocomotive.Name = "buttonAddLocomotive";
            buttonAddLocomotive.Size = new Size(188, 31);
            buttonAddLocomotive.TabIndex = 1;
            buttonAddLocomotive.Text = "Добавить локомотив";
            buttonAddLocomotive.UseVisualStyleBackColor = true;
            buttonAddLocomotive.Click += ButtonAddLocomotive_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(3, 180);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(188, 37);
            buttonRefresh.TabIndex = 6;
            buttonRefresh.Text = "Обновить";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += ButtonRefresh_Click;
            // 
            // maskedTextBoxPosition
            // 
            maskedTextBoxPosition.Location = new Point(3, 77);
            maskedTextBoxPosition.Mask = "00";
            maskedTextBoxPosition.Name = "maskedTextBoxPosition";
            maskedTextBoxPosition.Size = new Size(188, 23);
            maskedTextBoxPosition.TabIndex = 3;
            maskedTextBoxPosition.ValidatingType = typeof(int);
            // 
            // buttonGoToCheck
            // 
            buttonGoToCheck.Location = new Point(3, 143);
            buttonGoToCheck.Name = "buttonGoToCheck";
            buttonGoToCheck.Size = new Size(188, 31);
            buttonGoToCheck.TabIndex = 5;
            buttonGoToCheck.Text = "Поставить на пути";
            buttonGoToCheck.UseVisualStyleBackColor = true;
            buttonGoToCheck.Click += ButtonGoToCheck_Click;
            // 
            // buttonRemoveLocomotive
            // 
            buttonRemoveLocomotive.Location = new Point(3, 106);
            buttonRemoveLocomotive.Name = "buttonRemoveLocomotive";
            buttonRemoveLocomotive.Size = new Size(188, 31);
            buttonRemoveLocomotive.TabIndex = 4;
            buttonRemoveLocomotive.Text = "Удалить локомотив";
            buttonRemoveLocomotive.UseVisualStyleBackColor = true;
            buttonRemoveLocomotive.Click += ButtonRemoveLocomotive_Click;
            // 
            // panelStorage
            // 
            panelStorage.Controls.Add(buttonCollectionDel);
            panelStorage.Controls.Add(listBoxCollection);
            panelStorage.Controls.Add(buttonCollectionAdd);
            panelStorage.Controls.Add(radioButtonList);
            panelStorage.Controls.Add(radioButtonMassive);
            panelStorage.Controls.Add(textBoxCollectionName);
            panelStorage.Controls.Add(labelCollectionName);
            panelStorage.Dock = DockStyle.Top;
            panelStorage.Location = new Point(3, 19);
            panelStorage.Name = "panelStorage";
            panelStorage.Size = new Size(194, 282);
            panelStorage.TabIndex = 7;
            // 
            // buttonCollectionDel
            // 
            buttonCollectionDel.Location = new Point(3, 245);
            buttonCollectionDel.Name = "buttonCollectionDel";
            buttonCollectionDel.Size = new Size(188, 23);
            buttonCollectionDel.TabIndex = 6;
            buttonCollectionDel.Text = "Удалить коллекцию";
            buttonCollectionDel.UseVisualStyleBackColor = true;
            buttonCollectionDel.Click += ButtonCollectionDel_Click;
            // 
            // listBoxCollection
            // 
            listBoxCollection.FormattingEnabled = true;
            listBoxCollection.ItemHeight = 15;
            listBoxCollection.Location = new Point(3, 130);
            listBoxCollection.Name = "listBoxCollection";
            listBoxCollection.Size = new Size(188, 109);
            listBoxCollection.TabIndex = 5;
            // 
            // buttonCollectionAdd
            // 
            buttonCollectionAdd.Location = new Point(3, 101);
            buttonCollectionAdd.Name = "buttonCollectionAdd";
            buttonCollectionAdd.Size = new Size(188, 23);
            buttonCollectionAdd.TabIndex = 4;
            buttonCollectionAdd.Text = "Добавить коллекцию";
            buttonCollectionAdd.UseVisualStyleBackColor = true;
            buttonCollectionAdd.Click += ButtonCollectionAdd_Click;
            // 
            // radioButtonList
            // 
            radioButtonList.AutoSize = true;
            radioButtonList.Location = new Point(97, 76);
            radioButtonList.Name = "radioButtonList";
            radioButtonList.Size = new Size(66, 19);
            radioButtonList.TabIndex = 3;
            radioButtonList.TabStop = true;
            radioButtonList.Text = "Список";
            radioButtonList.UseVisualStyleBackColor = true;
            // 
            // radioButtonMassive
            // 
            radioButtonMassive.AutoSize = true;
            radioButtonMassive.Location = new Point(15, 76);
            radioButtonMassive.Name = "radioButtonMassive";
            radioButtonMassive.Size = new Size(67, 19);
            radioButtonMassive.TabIndex = 2;
            radioButtonMassive.TabStop = true;
            radioButtonMassive.Text = "Массив";
            radioButtonMassive.UseVisualStyleBackColor = true;
            // 
            // textBoxCollectionName
            // 
            textBoxCollectionName.Location = new Point(3, 47);
            textBoxCollectionName.Name = "textBoxCollectionName";
            textBoxCollectionName.Size = new Size(188, 23);
            textBoxCollectionName.TabIndex = 1;
            // 
            // labelCollectionName
            // 
            labelCollectionName.AutoSize = true;
            labelCollectionName.Location = new Point(27, 15);
            labelCollectionName.Name = "labelCollectionName";
            labelCollectionName.Size = new Size(122, 15);
            labelCollectionName.TabIndex = 0;
            labelCollectionName.Text = "Название коллекции";
            // 
            // pictureBox
            // 
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new Point(0, 24);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(640, 678);
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(840, 24);
            menuStrip.TabIndex = 2;
            menuStrip.Text = "menuStrip";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, loadToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(173, 22);
            saveToolStripMenuItem.Text = "Сохранить";
            saveToolStripMenuItem.Click += SaveToolStripMenuItem_Click;
            // 
            // loadToolStripMenuItem
            // 
            loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            loadToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            loadToolStripMenuItem.Size = new Size(173, 22);
            loadToolStripMenuItem.Text = "Загрузить";
            loadToolStripMenuItem.Click += LoadToolStripMenuItem_Click;
            // 
            // saveFileDialog
            // 
            saveFileDialog.Filter = "txt file|*.txt";
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "txt file|*.txt";
            // 
            // buttonSortByColor
            // 
            buttonSortByColor.Location = new Point(3, 260);
            buttonSortByColor.Name = "buttonSortByColor";
            buttonSortByColor.Size = new Size(188, 31);
            buttonSortByColor.TabIndex = 8;
            buttonSortByColor.Text = "Сортировка по цвету";
            buttonSortByColor.UseVisualStyleBackColor = true;
            buttonSortByColor.Click += ButtonSortByColor_Click;
            // 
            // buttonSortByType
            // 
            buttonSortByType.Location = new Point(3, 223);
            buttonSortByType.Name = "buttonSortByType";
            buttonSortByType.Size = new Size(188, 31);
            buttonSortByType.TabIndex = 7;
            buttonSortByType.Text = "Сортировка по типу";
            buttonSortByType.UseVisualStyleBackColor = true;
            buttonSortByType.Click += ButtonSortByType_Click;
            // 
            // FormLocomotiveCollection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 702);
            Controls.Add(pictureBox);
            Controls.Add(groupBoxTools);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "FormLocomotiveCollection";
            Text = "FormLocomotiveCollection";
            groupBoxTools.ResumeLayout(false);
            panelCompanyTools.ResumeLayout(false);
            panelCompanyTools.PerformLayout();
            panelStorage.ResumeLayout(false);
            panelStorage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxTools;
        private ComboBox comboBoxSelectorCompany;
        private Button buttonAddLocomotive;
        private Button buttonRemoveLocomotive;
        private MaskedTextBox maskedTextBoxPosition;
        private PictureBox pictureBox;
        private Button buttonGoToCheck;
        private Button buttonRefresh;
        private ColorDialog colorDialog1;
        private Panel panelStorage;
        private TextBox textBoxCollectionName;
        private Label labelCollectionName;
        private Button buttonCreateCompany;
        private Button buttonCollectionDel;
        private ListBox listBoxCollection;
        private Button buttonCollectionAdd;
        private RadioButton radioButtonList;
        private RadioButton radioButtonMassive;
        private Panel panelCompanyTools;
        private MenuStrip menuStrip;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem loadToolStripMenuItem;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
        private Button buttonSortByColor;
        private Button buttonSortByType;
    }
}