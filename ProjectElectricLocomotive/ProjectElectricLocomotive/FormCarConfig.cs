using ProjectElectricLocomotive.Drawnings;
using ProjectElectricLocomotive.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectElectricLocomotive;

/// <summary>
/// Форма конфигурации объекта
/// </summary>
public partial class FormLocomotiveConfig : Form
{

    /// <summary>
    /// Объект - прорисовка объекта
    /// </summary>
    private DrawningLocomotive? _locomotive;

    /// <summary>
    /// Событие для передачи объекта
    /// </summary>
    private event Action<DrawningLocomotive>? _locomotiveDelegate;

    /// <summary>
    /// Конструктор
    /// </summary>
    public FormLocomotiveConfig()
    {
        InitializeComponent();
        panelRed.MouseDown += Panel_MouseDown;
        panelGreen.MouseDown += Panel_MouseDown;
        panelBlue.MouseDown += Panel_MouseDown;
        panelYellow.MouseDown += Panel_MouseDown;
        panelBlack.MouseDown += Panel_MouseDown;
        panelWhite.MouseDown += Panel_MouseDown;
        panelGray.MouseDown += Panel_MouseDown;
        panelPurple.MouseDown += Panel_MouseDown;
        buttonCancel.Click += (e, sender) => Close();


    }
    
    /// <summary>
    /// Привязка внешнего метода к событию
    /// </summary>
    /// <param name="locomotiveDelegate"></param>
    public void AddEvent(Action<DrawningLocomotive> locomotiveDelegate)
    {
        _locomotiveDelegate += locomotiveDelegate;
    }

    /// <summary>
    /// Прорисовка объекта
    /// </summary>
    private void DrawObject()
    {
        Bitmap bmp = new(pictureBoxObject.Width, pictureBoxObject.Height);
        Graphics gr = Graphics.FromImage(bmp);
        _locomotive?.SetPictureSize(pictureBoxObject.Width, pictureBoxObject.Height);
        _locomotive?.SetPosition(5, 5);
        _locomotive?.DrawTransport(gr);
        pictureBoxObject.Image = bmp;
    }



    /// <summary>
    /// Передаем информацию при нажатии на label
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void LabelObject_MouseDown(object sender, MouseEventArgs e)
    {
        (sender as Label)?.DoDragDrop((sender as Label)?.Name ?? string.Empty, DragDropEffects.Move | DragDropEffects.Copy);
    }

    /// <summary>
    /// Проверка получаемой информации(на её соответсвие требуемому)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void PanelObject_DragEnter(object sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.Text) ?? false ? DragDropEffects.Copy : DragDropEffects.None;
    }

    /// <summary>
    /// Действия при приеме перетаскиваемой информации
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void PanelObject_DragDrop(object sender, DragEventArgs e)
    {
        switch (e.Data?.GetData(DataFormats.Text)?.ToString())
        {
            case "labelSimpleObject":
                _locomotive = new DrawningLocomotive((int)numericUpDownSpeed.Value, (double)numericUpDownWeight.Value, Color.White);
                break;
            case "labelModifiedObject":
                _locomotive = new DrawningElectricLocomotive((int)numericUpDownSpeed.Value, (double)numericUpDownWeight.Value, Color.White,
                    Color.Black, checkBoxHorns.Checked, checkBoxBattery.Checked);
                break;
        }
        DrawObject();
    }

    private void Panel_MouseDown(object? sender, MouseEventArgs e)
    {
        (sender as Panel)?.DoDragDrop((sender as Panel)?.BackColor ?? Color.White, DragDropEffects.Move | DragDropEffects.Copy);
    }

    private void LabelObject_DragEnter(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(Color)))
        {
            e.Effect = DragDropEffects.None;
        }
        else
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void LabelColor_DragDrop(object sender, DragEventArgs e)
    {
        if (_locomotive == null) return;
        switch ((sender as Label).Name)
        {
            case "labelBaseColor":
                _locomotive.EntityLocomotive?.SetBodyColor((Color)e.Data.GetData(typeof(Color)));
                break;
            case "labelAdditionalColor":
                if (_locomotive is DrawningElectricLocomotive electricLocomotive)
                {
                    ((EntityElectricLocomotive)electricLocomotive.EntityLocomotive)?.SetAdditionalColor((Color)e.Data.GetData(typeof(Color)));
                }
                break;
        }


        DrawObject();
    }

    /// <summary>
    /// Передача объекта
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        if (_locomotive != null)
        {
            _locomotiveDelegate?.Invoke(_locomotive);
            Close();
        }
    }
}
