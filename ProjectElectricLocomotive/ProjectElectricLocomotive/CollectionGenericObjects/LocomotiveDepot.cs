using ProjectElectricLocomotive.Drawnings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectElectricLocomotive.CollectionGenericObjects;

public class LocomotiveDepot : AbstractCompany
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="picWidth">Ширина</param>
    /// <param name="picHeight">Высота</param>
    /// <param name="collection">Коллекция</param>
    public LocomotiveDepot(int picWidth, int picHeight, ICollectionGenericObjects<DrawningLocomotive> collection) : base(picWidth, picHeight, collection)
    {
    }

    protected override void DrawBackgound(Graphics g)
    {

        int count_width = _pictureWidth / _placeSizeWidth; // кол-во мест в ширину
        int count_height = _pictureHeight / _placeSizeHeight; // кол-во мест в длинну
        Pen pen = new(Color.Black, 3);
        for (int i = 0; i < count_width ; i++)
        {
            for (int j = 0; j < count_height + 1 ; ++j)
            {
                g.DrawLine(pen, i * _placeSizeWidth + 10, j * _placeSizeHeight + 5 , i * _placeSizeWidth + _placeSizeWidth - 50, j * _placeSizeHeight + 5); 
                g.DrawLine(pen, i * _placeSizeWidth + 10, j * _placeSizeHeight , i * _placeSizeWidth + 10, j * _placeSizeHeight + _placeSizeHeight );
            }
        }
    }

    protected override void SetObjectsPosition()
    {

        int width = _pictureWidth / _placeSizeWidth;
        int height = _pictureHeight / _placeSizeHeight;
        int positionWidth = 0;
        int positionHeight = height - 1;

        if (_collection?.Count != null)
        {
            for (int i = 0; i < (_collection?.Count); i++)
            {
                try
                {
                    _collection?.Get(i)?.SetPictureSize(_pictureWidth, _pictureHeight);
                    _collection?.Get(i)?.SetPosition(_placeSizeWidth * positionWidth + 25, positionHeight * _placeSizeHeight + 10);
                }
                catch(Exception)
                {
                    
                }

                if (positionWidth < width - 1)
                {
                    positionWidth++;
                }
                else
                {
                    positionWidth = 0;
                    positionHeight--;
                }
                if (positionHeight < 0)
                {
                    return;
                }
            }
        }

    }
}
