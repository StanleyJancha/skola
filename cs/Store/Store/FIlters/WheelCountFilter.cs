using Products;

namespace Filters;

public class WheelCountFilter:IFilter
{
    private int WheelCount { get; }

    public WheelCountFilter(int wheelCount)
    {
        WheelCount = wheelCount;
    }


    public bool IsMatch(IProduct item)
    {
        if (item is IWheeledVehicle wheeledVehicle)
        {
            if (wheeledVehicle.WheelCount != this.WheelCount)
            {
                return false;
            }

            return true;
        }

        return false;
    }
}