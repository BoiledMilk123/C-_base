using ProjectElectricLocomotive.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.Drawnings;

/// <summary>
/// Сравнение по цвету, скорости, весу
/// </summary>
public class DrawningLocomotiveCompareByColor : IComparer<DrawningLocomotive?>
{
    public int Compare(DrawningLocomotive? x, DrawningLocomotive? y)
    {
        if (x == null && y == null) return 0;
        if (x == null || x.EntityLocomotive == null) return -1;
        if (y == null || y.EntityLocomotive == null) return 1;
        if (x.GetType().Name != y.GetType().Name) return -1;

        var colorCompare = x.EntityLocomotive.BodyColor.ToArgb().CompareTo(y.EntityLocomotive.BodyColor.ToArgb());
        if (colorCompare != 0)
        {
            return colorCompare;
        }

        if (x is DrawningElectricLocomotive && y is DrawningElectricLocomotive)
        {
            colorCompare = ((EntityElectricLocomotive)x.EntityLocomotive).AdditionalColor.ToArgb().CompareTo(((EntityElectricLocomotive)y.EntityLocomotive).AdditionalColor.ToArgb());
            if (colorCompare != 0)
            {
                return colorCompare;
            }
        }

        var speedCompare = x.EntityLocomotive.Speed.CompareTo(y.EntityLocomotive.Speed);
        if (speedCompare != 0)
        {
            return speedCompare;
        }

        return x.EntityLocomotive.Weight.CompareTo(y.EntityLocomotive.Weight);
    }
}
