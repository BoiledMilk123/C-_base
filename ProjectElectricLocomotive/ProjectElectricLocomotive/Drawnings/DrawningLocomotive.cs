using ProjectElectricLocomotive.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.Drawnings;

public class DrawningLocomotive
{
    /// <summary>
    /// Класс-сущность
    /// </summary>
    public EntityLocomotive? EntityLocomotive { get; protected set; }

    /// <summary>
    /// Ширина окна
    /// </summary>
    private int? _pictureWidth;

    /// <summary>
    /// Высота окна
    /// </summary>
    private int? _pictureHeight;

    /// <summary>
    /// Левая координата прорисовки локомотива
    /// </summary>
    protected int? _startPosX;

    /// <summary>
    /// Верхняя координата прорисовки локомотива
    /// </summary>
    protected int? _startPosY;

    /// <summary>
    /// Ширина прорисовки локомотива
    /// </summary>
    private readonly int _drawningLocomotiveWidth = 83;


    /// <summary>
    /// Высота прорисовки локомотива
    /// </summary>
    private readonly int _drawningLocomotiveHeight = 40;

    /// <summary>
    /// Координата X объекта
    /// </summary>
    public int? GetPosX => _startPosX;

    /// <summary>
    /// Координата Y объекта
    /// </summary>
    public int? GetPosY => _startPosY;

    /// <summary>
    /// Ширина объекта
    /// </summary>
    public int GetWidth => _drawningLocomotiveWidth;

    /// <summary>
    /// Высота объекта
    /// </summary>
    public int GetHeight => _drawningLocomotiveHeight;

    /// <summary>
    /// Пустой конструктор
    /// </summary>
    private DrawningLocomotive()
    {
        _pictureWidth = null;
        _pictureHeight = null;
        _startPosX = null;
        _startPosY = null;
    }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="speed"></param>
    /// <param name="weight"></param>
    /// <param name="bodyColor"></param>
    public DrawningLocomotive(int speed, double weight, Color bodyColor) : this()
    {
        EntityLocomotive = new EntityLocomotive(speed, weight, bodyColor);
    }

    public DrawningLocomotive(EntityLocomotive locomotive)
    {
        EntityLocomotive = locomotive;
    }

    /// <summary>
    /// Конструктор для наследников
    /// </summary>
    /// <param name="drawningLocomotiveWidth">Ширина прорисовки локомотива</param>
    /// <param name="drawningLocomotiveHeight">Высота прорисовки локомотива</param>
    protected DrawningLocomotive(int drawningLocomotiveWidth, int drawningLocomotiveHeight) : this()
    {
        _drawningLocomotiveWidth = drawningLocomotiveWidth;
        _drawningLocomotiveHeight = drawningLocomotiveHeight;
    }

    /// <summary>
    /// Установка границ поля
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns>true - границы заданы, false - проверка не пройдена, нельзя разместить объект в этих размерах</returns>
    public bool SetPictureSize(int width, int height)
    {
        if (_drawningLocomotiveHeight > height || _drawningLocomotiveWidth > width)
        {
            return false;
        }
        _pictureWidth = width;
        _pictureHeight = height;
        if (_startPosY.HasValue && _startPosY + _drawningLocomotiveHeight < _pictureHeight)
        {
            _startPosY = _pictureHeight - _drawningLocomotiveHeight;
        }
        if (_startPosX.HasValue && _startPosX + _drawningLocomotiveWidth < _pictureWidth)
        {
            _startPosX = _pictureWidth - _drawningLocomotiveWidth;
        }
        return true;
    }

    /// <summary>
    /// Установка позиции
    /// </summary>
    /// <param name="x">КоОрдината X</param>
    /// <param name="y">Координата Y</param>
    public void SetPosition(int x, int y)
    {
        if (!_pictureHeight.HasValue || !_pictureWidth.HasValue)
        {
            return;
        }

        _startPosX = x;
        _startPosY = y;

        if (_drawningLocomotiveHeight + y > _pictureHeight)
        {
            _startPosY = _pictureHeight - _drawningLocomotiveHeight;
        }
        if (_drawningLocomotiveWidth + x > _pictureWidth)
        {
            _startPosX = _pictureWidth - _drawningLocomotiveWidth;
        }
        if (x < 0)
        {
            _startPosX = 0;

        }
        if (y < 0)
        {
            _startPosY = 0;

        }

    }

    /// <summary>
    /// Изменение направления перемещения
    /// </summary>
    /// <param name="direction">Направление</param>
    /// <returns>true - перемещение выполнено, false - перемещение невозможно</returns>
    public bool MoveTransport(DirectionType direction)
    {
        if (EntityLocomotive == null || !_startPosX.HasValue || !_startPosY.HasValue)
        {
            return false;
        }

        switch (direction)
        {
            //влево
            case DirectionType.Left:
                if (_startPosX.Value - EntityLocomotive.Step > 0)
                {
                    _startPosX -= (int)EntityLocomotive.Step;
                }
                return true;
            //вверх
            case DirectionType.Up:
                if (_startPosY.Value - EntityLocomotive.Step > 0)
                {
                    _startPosY -= (int)EntityLocomotive.Step;
                }
                return true;
            //вправо
            case DirectionType.Right:
                if (_startPosX.Value + _drawningLocomotiveWidth + EntityLocomotive.Step < _pictureWidth)
                {
                    _startPosX += (int)EntityLocomotive.Step;
                }
                return true;
            //вниз
            case DirectionType.Down:
                if (_startPosY.Value + _drawningLocomotiveHeight + EntityLocomotive.Step < _pictureHeight)
                {
                    _startPosY += (int)EntityLocomotive.Step;
                }
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Прорисовка объекта
    /// </summary>
    /// <param name="g"></param>
    public virtual void DrawTransport(Graphics g)
    {
        if (EntityLocomotive == null || !_startPosX.HasValue || !_startPosY.HasValue)
        {
            return;
        }

        //Создание перьев и кистей для прорисовки электровоза
        Pen pen = new(Color.Black);
        Pen penSolid = new(Color.Black, 2);
        Pen penSolidYellow = new(Color.Yellow, 0.5f);
        Pen windowPen = new(Color.DeepSkyBlue);
        Brush blackBrush = new SolidBrush(Color.Black);
        Brush whiteBrush = new SolidBrush(Color.White);
        Brush additionalBrush = new SolidBrush(EntityLocomotive.BodyColor);

        //Инициализация опорных точек для прорисовки корпуса
        Point pointStart = new Point(_startPosX.Value + 75, _startPosY.Value + 15);
        Point point1 = new Point(_startPosX.Value + 75, _startPosY.Value);
        Point point2 = new Point(_startPosX.Value + 10, _startPosY.Value);
        Point pointFinish = new Point(_startPosX.Value + 5, _startPosY.Value + 15);

        //Инициализация опорных точек для прорисовки первой "юбки"
        Point point3 = new Point(_startPosX.Value + 7, _startPosY.Value + 32);
        Point point4 = new Point(_startPosX.Value, _startPosY.Value + 32 + 6);
        Point point5 = new Point(_startPosX.Value + 7, _startPosY.Value + 32 + 6);

        //Инициализация опорных точек для прорисовки второй "юбки"
        Point point6 = new Point(_startPosX.Value + 69, _startPosY.Value + 32);
        Point point7 = new Point(_startPosX.Value + 75 + 7, _startPosY.Value + 32 + 6);
        Point point8 = new Point(_startPosX.Value + 69, _startPosY.Value + 32 + 6);

        //Совокупность точек полигона уголка первой "юбки"
        Point[] firstTrianglePoints =
             {

                 point3,
                 point4,
                 point5,

             };
        //Совокупность точек полигона уголка второй "юбки"
        Point[] secondTrianglePoints =
             {

                 point6,
                 point7,
                 point8,

             };

        // Прорисовка уголков "юбок"
        g.FillPolygon(blackBrush, firstTrianglePoints);
        g.FillPolygon(blackBrush, secondTrianglePoints);

        //Прорисовка корпуса
        g.DrawRectangle(pen, _startPosX.Value + 5, _startPosY.Value + 15, 70, 17);
        g.DrawLine(pen, point3, point4);

        g.DrawLine(pen, pointStart, point1);
        g.DrawLine(pen, point1, point2);
        g.DrawLine(pen, point2, pointFinish);


        Brush brWhite = new SolidBrush(Color.White);
        g.DrawRectangle(windowPen, _startPosX.Value + 24.3f, _startPosY.Value + 4, 8, 8);

        g.DrawRectangle(pen, _startPosX.Value + 35, _startPosY.Value + 9, 8, 12);

        g.FillRectangle(brWhite, _startPosX.Value + 36, _startPosY.Value + 11, 7, 10);

        //Прорисовка передней и задней "юбки"
        g.FillRectangle(blackBrush, _startPosX.Value + 7, _startPosY.Value + 32, 25, 5.3f);
        g.FillRectangle(blackBrush, _startPosX.Value + 47, _startPosY.Value + 32, 22, 5.3f);

        //Прорисовка двух передних колёс
        g.FillEllipse(whiteBrush, _startPosX.Value + 6.3f, _startPosY.Value + 32, 10, 10);
        g.DrawEllipse(penSolid, _startPosX.Value + 9, _startPosY.Value + 32, 8, 8);
        g.DrawEllipse(penSolid, _startPosX.Value + 24, _startPosY.Value + 32, 8, 8);


        //Прорисовка двух задних колёс
        g.FillEllipse(whiteBrush, _startPosX.Value + 25 + 38, _startPosY.Value + 32, 10, 10);
        g.DrawEllipse(penSolid, _startPosX.Value + 25 + 26, _startPosY.Value + 32, 8, 8);
        g.DrawEllipse(penSolid, _startPosX.Value + 25 + 37, _startPosY.Value + 32, 8, 8);

        //Прорисовка заднего "шлюза"
        g.FillRectangle(blackBrush, _startPosX.Value + 75, _startPosY.Value + 4, 5.7f, 27.4f);

        //Прорисовка первого и третьего окна
        g.DrawRectangle(windowPen, _startPosX.Value + 12, _startPosY.Value + 4, 8, 8);
        g.DrawRectangle(windowPen, _startPosX.Value + 63, _startPosY.Value + 4, 8, 8);

        //Опциональная прорисовка цвета передних колёс
        g.FillEllipse(additionalBrush, _startPosX.Value + 9, _startPosY.Value + 32, 8, 8);
        g.FillEllipse(additionalBrush, _startPosX.Value + 24, _startPosY.Value + 32, 8, 8);

        //Опциональная прорисовка цвета задних колёс
        g.FillEllipse(additionalBrush, _startPosX.Value + 25 + 26, _startPosY.Value + 32, 8, 8);
        g.FillEllipse(additionalBrush, _startPosX.Value + 25 + 37, _startPosY.Value + 32, 8, 8);
    }
}
