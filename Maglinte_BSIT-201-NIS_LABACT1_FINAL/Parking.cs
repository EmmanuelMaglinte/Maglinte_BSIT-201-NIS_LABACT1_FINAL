using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maglinte_BSIT_201_NIS_LABACT1_FINAL
{
    public class Parking
    {
        public string PlateNumber;
        public string VehicleType;
        public int Hours;
        public string Slot;

        public Parking(string plate, string type, int hours, string slot)
        {
            PlateNumber = plate;
            VehicleType = type;
            Hours = hours;
            Slot = slot;
        }

        public double GetRate()
        {
            if (VehicleType == "Car") return 50;
            if (VehicleType == "Motorcycle") return 30;
            if (VehicleType == "Van") return 70;
            return 0;
        }

        public double StandardFee()
        {
            return GetRate() * Hours;
        }

        public double OvertimeFee()
        {
            if (Hours > 8)
                return (Hours - 8) * 10;
            return 0;
        }

        public double ServiceCharge()
        {
            return 20;
        }

        public double TotalFee()
        {
            return StandardFee() + OvertimeFee() + ServiceCharge();
        }
    }
}
