
using ProjectElectricLocomotive.Entities;

namespace ProjectElectricLocomotive.Drawnings;

/// <summary>
/// Класс, отвечающий за прорисовку и перемещение объекта - сущности
/// </summary>
public class DrawningElectricLocomotive : DrawningLocomotive
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="speed"></param>
    /// <param name="weight"></param>
    /// <param name="bodyColor"></param>
    /// <param name="additionalColor"></param>
    /// <param name="electricHorns"></param>
    /// <param name="batteryPlacement"></param>
    public DrawningElectricLocomotive(int speed, double weight, Color bodyColor, Color additionalColor, bool electricHorns, bool batteryPlacement) : base(83,45)
    {
        EntityLocomotive = new EntityElectricLocomotive(speed, weight, bodyColor, additionalColor, electricHorns, batteryPlacement);
    }

    public DrawningElectricLocomotive(EntityLocomotive locomotive) : base(locomotive)
    {

    }

    public override void DrawTransport(Graphics g)
    {
        if (EntityLocomotive == null || EntityLocomotive is not EntityElectricLocomotive electricLocomotive ||  !_startPosX.HasValue || !_startPosY.HasValue)
        {
            return;
        }

        //Создание перьев и кистей для прорисовки электровоза
        Brush blackBrush = new SolidBrush(Color.Black);
        Pen penSolid = new(electricLocomotive.AdditionalColor, 2);
        Pen penSolidYellow = new(Color.Yellow, 0.5f);
        Brush additionalBrush = new SolidBrush(electricLocomotive.AdditionalColor);

        //Прорисовка дополнительного элемента (рогов)
        if (electricLocomotive.ElectricHorns)
        {

            //Инициализация опорных точек для прорисовки "рогов"
            Point pointHorns1 = new Point(_startPosX.Value + 13, _startPosY.Value + 5);
            Point pointHorns2 = new Point(_startPosX.Value + 16, _startPosY.Value + 2);
            Point pointHorns3 = new Point(_startPosX.Value + 11, _startPosY.Value);

            //Прорисовка "рогов" электровоза
            g.DrawLine(penSolid, pointHorns1, pointHorns2);
            g.DrawLine(penSolid, pointHorns2, pointHorns3);
        }
        //Прорисовка дополнительного элемента (места под батарею)
        if (electricLocomotive.BatteryPlacement)
        {
            //Инициализация опорных точек для прорисовки молнии на хранилище батарей
            Point pointLightning1 = new Point(_startPosX.Value + 39, _startPosY.Value + 37);
            Point pointLightning2 = new Point(_startPosX.Value + 37, _startPosY.Value + 39);
            Point pointLightning3 = new Point(_startPosX.Value + 39, _startPosY.Value + 40);
            Point pointLightning4 = new Point(_startPosX.Value + 37, _startPosY.Value + 41);

            //Прорисовка "хранилища батарей" электровоза
            g.FillRectangle(additionalBrush, _startPosX.Value + 36, _startPosY.Value + 37, 8, 4.5f);
            g.DrawLine(penSolidYellow, pointLightning1, pointLightning2);
            g.DrawLine(penSolidYellow, pointLightning2, pointLightning3);
            g.DrawLine(penSolidYellow, pointLightning3, pointLightning4);

        }

        _startPosY += 5;
        base.DrawTransport(g);
        _startPosY -= 5;

    }

}
