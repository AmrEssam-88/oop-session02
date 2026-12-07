/*
==================================================================================
Part 01: Theoretical Questions
==================================================================================
Question 1
------------
a)What is the difference between a class and a struct
-------------------------------------------------------
الاجابة :الـ
- Class: Reference Type
بياناته بتتخزن في الـ 
Heap
وبيدعم الوراثة وممكن ياخد
null
ولما بتنسخه بينسخ الـ 
Reference

-Struct:Value Type
بياناته بتتخزن في الـ 
Stack
ومش بيدعم الوراثة ومينفعش ياخد
null
لما بتنسخه بينسخ القيمة كلها
Value
-----------------------------------------------------------------------
b) Why are classes more suitable than structs for large applications?
-----------------------------------------------------------------------
الاجابة :الـ
class
أنسب للمشاريع الكبيرة عشان بيدعم كل مميزات الـ
OOP
زي الوراثة
Inheritance
وكمان عشان بيشتغل بالـ
Reference
فبنقدر نشارك نفس الـ
Object
بين أكتر من مكان من غير ما ننسخ بيانات كبيرة
===================================================================================
Question 2
------------
a) Which class is the parent class?
------------------------------------
Parent Class   :  Shipment                
------------------------------------
b) Which class is the child class?
------------------------------------
Child Class    :  ExpressShipment          
------------------------------------
c) What members are inherited by ExpressShipment?
-----------------------------------------------------------------------------------
الحاجات اللي اتورثت لـ
ExpressShipment
هي 
TrackingCode
من نوع 
string
-----------------------------------------------------------------------------------
d) Why is inheritance better than duplicating the same code in multiple classes?
-----------------------------------------------------------------------------------
ليه الوراثة أحسن من تكرار الكود : عشان بتمنع تكرار نفس الكود في كذا مكان 
وبتخلي التعديل أسهل لو حبيت تغير أو تصلح حاجة بتعدلها في مكان واحد بس هو 
Parent Class 
وبتتطبق على كل الأبناء تلقائيا
-----------------------------------------------------------------------------------
 */
/*
==================================================================================
Part 02 : Practical
==================================================================================
 */
namespace assignment_2_OOP
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    public class Shipment
    {
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1m;
        private decimal _deliveryFee = 50m;

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m,
                   new DeliveryAddress("Cairo", "Default Street", 1))
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode.Trim();
            }

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public string TrackingCode => _trackingCode;

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value.Trim();
                }
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        protected virtual string ShipmentType => "Shipment";

        protected virtual void PrintExtraDetails()
        {
        }

        public void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            PrintExtraDetails();
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        protected override string ShipmentType => "Standard Shipment";
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        protected override string ShipmentType => "Express Shipment";

        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value.Trim();
                }
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        protected override string ShipmentType => "International Shipment";

        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee    : {CustomsFee} EGP");
        }
    }

    public class DeliveryCenter
    {
        private const int MaxCapacity = 20;

        private string _centerName = "Unnamed Center";
        private Shipment[] _shipments = new Shipment[MaxCapacity];
        private int _count = 0;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public string CenterName
        {
            get => _centerName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _centerName = value.Trim();
                }
            }
        }

        public int Count => _count;

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                {
                    return _shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < _count && value != null)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                int index = FindIndex(trackingCode);
                return index >= 0 ? _shipments[index] : null;
            }
        }

        private int FindIndex(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return -1;
            }

            for (int i = 0; i < _count; i++)
            {
                if (string.Equals(_shipments[i].TrackingCode, trackingCode.Trim(),
                                  StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
            {
                return false;
            }

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);
            if (index < 0)
            {
                return false;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _shipments[i] = _shipments[i + 1];
            }

            _shipments[_count - 1] = null!;
            _count--;
            return true;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();
            }
        }
    }

    internal class Program
    {
        static decimal ReadDecimal(string label)
        {
            Console.Write(label);
            decimal.TryParse(Console.ReadLine(), out decimal value);
            return value;
        }

        static string ReadText(string label)
        {
            Console.Write(label);
            return Console.ReadLine() ?? string.Empty;
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingNumber);
            return new DeliveryAddress(city, street, buildingNumber);
        }

        static void Main(string[] args)
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? string.Empty;
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine();

            Console.WriteLine("--- Standard Shipment Data ---");
            string code1 = ReadText("Tracking Code: ");
            string desc1 = ReadText("Description: ");
            decimal weight1 = ReadDecimal("Weight: ");
            decimal fee1 = ReadDecimal("Delivery Fee: ");
            DeliveryAddress addr1 = ReadAddress();
            StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, addr1);
            Console.WriteLine();

            Console.WriteLine("--- Express Shipment Data ---");
            string code2 = ReadText("Tracking Code: ");
            string desc2 = ReadText("Description: ");
            decimal weight2 = ReadDecimal("Weight: ");
            decimal fee2 = ReadDecimal("Delivery Fee: ");
            DeliveryAddress addr2 = ReadAddress();
            decimal extraFee = ReadDecimal("Extra Fee: ");
            ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, addr2, extraFee);
            Console.WriteLine();

            Console.WriteLine("--- International Shipment Data ---");
            string code3 = ReadText("Tracking Code: ");
            string desc3 = ReadText("Description: ");
            decimal weight3 = ReadDecimal("Weight: ");
            decimal fee3 = ReadDecimal("Delivery Fee: ");
            DeliveryAddress addr3 = ReadAddress();
            string country = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ");
            InternationalShipment international =
                new InternationalShipment(code3, desc3, weight3, fee3, addr3, country, customsFee);
            Console.WriteLine();

            Console.WriteLine(center.AddShipment(standard) ? "Shipment Added Successfully." : "Delivery center is full.");
            Console.WriteLine(center.AddShipment(express) ? "Shipment Added Successfully." : "Delivery center is full.");
            Console.WriteLine(center.AddShipment(international) ? "Shipment Added Successfully." : "Delivery center is full.");
            Console.WriteLine();

            Console.WriteLine("========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");
            center.PrintAllShipments();

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? string.Empty;
            Shipment? found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? string.Empty;

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            center.PrintAllShipments();
        }
    }
}