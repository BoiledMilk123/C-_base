
namespace ProjectElectricLocomotive.Entities;

/// <summary>
/// Класс-сущность "Электровоз"
/// </summary>
public class EntityElectricLocomotive : EntityLocomotive
{
    /// <summary>
    /// Дополнительный цвет (для дополнительных элементов)
    /// </summary>
    public Color AdditionalColor { get; private set; }

    /// <summary>
    /// Признак (опция) наличия "рогов"
    /// </summary>
    public bool ElectricHorns { get; private set; }

    /// <summary>
    /// Признак (опция) наличия места под батарею
    /// </summary>
    public bool BatteryPlacement { get; private set; }

    /// <summary>
    /// Инициализация полей объекта-класса тепловоза
    /// </summary>
    /// <param name="speed"></param>
    /// <param name="weight"></param>
    /// <param name="bodycolor"></param>
    /// <param name="additionalcolor"></param>
    /// <param name="electrichorns"></param>
    /// <param name="batteryplacement"></param>

    public EntityElectricLocomotive(int speed, double weight, Color bodyColor, Color additionalColor, bool electricHorns, bool batteryPlacement) : base(speed, weight, bodyColor)
    {
        AdditionalColor = additionalColor;
        ElectricHorns = electricHorns;
        BatteryPlacement = batteryPlacement;
    }

    public void SetAdditionalColor(Color color)
    {
        AdditionalColor = color;
    }

    /// <summary>
    /// Получение строк с значениями свойств объекта класса-сущности
    /// </summary>
    /// <returns></returns>
    public override string[] GetStringRepresentation()
    {
        return new[] { nameof(EntityElectricLocomotive), Speed.ToString(), Weight.ToString(), BodyColor.Name, AdditionalColor.Name, ElectricHorns.ToString(), BatteryPlacement.ToString() };
    }

    /// <summary>
    /// Создание объекта из массива строк
    /// </summary>
    /// <param name="strs"></param>
    /// <returns></returns>
    public static EntityElectricLocomotive? CreateEntityElectricLocomotive(string[] strs)
    {
        if (strs.Length != 7 || strs[0] != nameof(EntityElectricLocomotive))
        {
            return null;
        }
        return new EntityElectricLocomotive(Convert.ToInt32(strs[1]), Convert.ToDouble(strs[2]), Color.FromName(strs[3]), Color.FromName(strs[4]), Convert.ToBoolean(strs[5]), Convert.ToBoolean(strs[6]));
    }
}
