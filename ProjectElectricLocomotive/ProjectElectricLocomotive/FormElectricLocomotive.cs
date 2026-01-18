using ProjectElectricLocomotive.Drawnings;
using ProjectElectricLocomotive.MovementStrategy;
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

public partial class FormElectricLocomotive : Form
{
    /// <summary>
    /// Поле-объект для прорисовки объекта
    /// </summary>
    private DrawningLocomotive? _drawningLocomotive;

    private AbstractStrategy? _strategy;


    /// <summary>
    /// Получение объекта
    /// </summary>
    public DrawningLocomotive SetLocomotive
    {
        set
        {
            _drawningLocomotive = value;
            _drawningLocomotive.SetPictureSize(pictureBoxElectricLocomotive.Width, pictureBoxElectricLocomotive.Height);
            comboBoxStrategy.Enabled = true;
            _strategy = null;
            Draw();
        }
    }

    /// <summary>
    /// Конструктор формы
    /// </summary>
    public FormElectricLocomotive()
    {
        InitializeComponent();
        _strategy = null;
    }

    /// <summary>
    /// Метод прорисовки электровоза
    /// </summary>
    private void Draw()
    {
        if (_drawningLocomotive == null)
        {
            return;
        }
        Bitmap bmp = new(pictureBoxElectricLocomotive.Width,
        pictureBoxElectricLocomotive.Height);
        Graphics gr = Graphics.FromImage(bmp);
        _drawningLocomotive.DrawTransport(gr);
        pictureBoxElectricLocomotive.Image = bmp;
    }

    /// <summary>
    /// Перемещение объекта по форме (нажатие кнопок навигации)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void ButtonMove_Click(object sender, EventArgs e)
    {
        if (_drawningLocomotive == null)
        {
            return;
        }
        string name = ((Button)sender)?.Name ?? string.Empty;
        bool result = false;
        switch (name)
        {
            case "buttonUp":
                result =
                _drawningLocomotive.MoveTransport(DirectionType.Up);
                break;
            case "buttonDown":
                result =
                _drawningLocomotive.MoveTransport(DirectionType.Down);
                break;
            case "buttonLeft":
                result =
                _drawningLocomotive.MoveTransport(DirectionType.Left);
                break;
            case "buttonRight":
                result =
                _drawningLocomotive.MoveTransport(DirectionType.Right);
                break;
        }
        if (result)
        {
            Draw();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void buttonStrategyStep_Click(object sender, EventArgs e)
    {
        if (_drawningLocomotive == null) return;
        if (comboBoxStrategy.Enabled)
        {
            _strategy = comboBoxStrategy.SelectedIndex switch
            {
                0 => new MoveToCenter(),
                1 => new MoveToBorder(),
                _ => null,
            };
            if (_strategy == null) return;
            _strategy.SetData(new MoveableLocomotive(_drawningLocomotive), pictureBoxElectricLocomotive.Width, pictureBoxElectricLocomotive.Height);
        }
        if (_strategy == null) return;
        comboBoxStrategy.Enabled = false;
        _strategy.MakeStep();
        Draw();

        if (_strategy.GetStatus() == StrategyStatus.Finish)
        {
            comboBoxStrategy.Enabled = true;
            _strategy = null;
        }
    }
 
}



