
using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            Console.WriteLine("Parking Assignment Starter");

            // TODO 1: สร้างเมนูและวนซ้ำ
            int choice = -1;

            do
            {
                Console.WriteLine();
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string choiceInput = Console.ReadLine();

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                if (!int.TryParse(choiceInput, out choice))
                {
                    Console.WriteLine("Invalid input.");
                    choice = -1;
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            int vehicleCount = 0;
                            bool validCount = false;

                            while (!validCount)
                            {
                                Console.Write("Vehicle count: ");
                                string countInput = Console.ReadLine();

                                validCount =
                                    int.TryParse(countInput, out vehicleCount)
                                    && vehicleCount >= 1
                                    && vehicleCount <= 20;

                                if (!validCount)
                                {
                                    Console.WriteLine("Invalid input.");
                                }
                            }

                            // กำหนดค่าเริ่มต้นของแต่ละรอบ
                            decimal totalRevenue = 0m;
                            int motorcycles = 0;
                            int cars = 0;

                            // TODO 3: วนรับประเภทรถและชั่วโมง
                            for (int i = 1; i <= vehicleCount; i++)
                            {
                                int vehicleType = 0;
                                bool validType = false;

                                while (!validType)
                                {
                                    Console.Write($"Vehicle {i} type (1/2): ");
                                    string typeInput = Console.ReadLine();

                                    validType =
                                        int.TryParse(typeInput, out vehicleType)
                                        && (vehicleType == 1 || vehicleType == 2);

                                    if (!validType)
                                    {
                                        Console.WriteLine("Invalid input.");
                                    }
                                }

                                int hours = 0;
                                bool validHours = false;

                                while (!validHours)
                                {
                                    Console.Write("Hours: ");
                                    string hoursInput = Console.ReadLine();

                                    validHours =
                                        int.TryParse(hoursInput, out hours)
                                        && hours >= 1
                                        && hours <= 24;

                                    if (!validHours)
                                    {
                                        Console.WriteLine("Invalid input.");
                                    }
                                }

                                // TODO 4: เลือกอัตราและส่วนลด
                                decimal rate;

                                switch (vehicleType)
                                {
                                    case 1:
                                        rate = MotorcycleRate;
                                        motorcycles++;
                                        break;

                                    case 2:
                                        rate = CarRate;
                                        cars++;
                                        break;

                                    default:
                                        rate = 0m;
                                        break;
                                }

                                decimal discountRate;

                                if (hours >= 1 && hours <= 4)
                                {
                                    discountRate = 0m;
                                }
                                else if (hours >= 5 && hours <= 9)
                                {
                                    discountRate = MediumDiscount;
                                }
                                else
                                {
                                    discountRate = HighDiscount;
                                }

                                // TODO 5: คำนวณและสะสมผลรายคัน
                                decimal parkingFee = hours * rate;

                                decimal discount = parkingFee * discountRate;

                                decimal netFee = parkingFee - discount;

                                totalRevenue += netFee;

                                Console.WriteLine($"Fee: {netFee:N2} Baht");
                            }

                            // TODO 6: แสดงรายงานและกลับสู่เมนู
                            Console.WriteLine();
                            Console.WriteLine("=== Batch Summary ===");
                            Console.WriteLine($"Vehicles: {vehicleCount}");
                            Console.WriteLine($"Motorcycles: {motorcycles}");
                            Console.WriteLine($"Cars: {cars}");
                            Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");

                            break;

                        case 0:
                            Console.WriteLine("Goodbye.");
                            break;

                        default:
                            Console.WriteLine("Invalid input.");
                            break;
                    }
                }

            } while (choice != 0);
        }
    }
}
