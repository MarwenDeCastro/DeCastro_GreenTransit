using System;

namespace DeCastro_GreenTransit

{
    // 1. Base Class (Abstraction & Inheritance)
    abstract class Vehicle
    {

        public string VehicleID { get; set; }
        public string ModelName { get; set; }

        public Vehicle(string id, string model) // Constructor
        {
            VehicleID = id;
            ModelName = model;
        }

        // 2. Polymorphism: Virtual method
        public virtual void CalculateRange()
        {
            Console.WriteLine("Generic range calculation...");
        }
    }

    // 3. Sub-Class (Inheritance)
    class ElectricBus : Vehicle
    {
        private double _batteryPercent; // 4. Encapsulation: Private field

        public double BatteryPercent
        {
            get => _batteryPercent;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Battery must be between 0 and 100.");
                _batteryPercent = value;
            }
        }

        public ElectricBus(string id, string model, double battery) : base(id, model)
        {
            BatteryPercent = battery;
        }

        // 2. Polymorphism: Overriding the base method
        public override void CalculateRange()

        {

            if (BatteryPercent < 5)
                throw new Exception("Critical: Battery below 5%! Cannot calculate range.");
            double range = BatteryPercent * 8;
            Console.WriteLine($"[Electric Bus] {ModelName} has {range} km of range left.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 5. Robustness: The Try-Catch-Finally block
            try
            {

                Console.WriteLine("--- Fleet Management System ---");

                // --- TEST 1: Success Case ---
                ElectricBus bus1 = new ElectricBus("EB-01", "EcoLiner", 85);
                bus1.CalculateRange();


                // --- TEST 2: Scenario 1 (Low Battery Exception) ---
                Console.WriteLine("\nTesting Scenario 1 (Low Battery):");

                ElectricBus bus2 = new ElectricBus("EB-02", "VoltCity", 3);

                bus2.CalculateRange();

                // --- TEST 3: Scenario 2 (Invalid Input Exception) ---
                // This will trigger the ArgumentException in the Property setter.
                Console.WriteLine("\nTesting Scenario 2 (Invalid Input):");

                ElectricBus bus3 = new ElectricBus("EB-03", "FaultyUnit", 150);

                bus3.CalculateRange();
            }
            catch (ArgumentException ex)
            {
                // Catches Scenario 2 (Input out of range)

                Console.WriteLine($"Input Error: {ex.Message}");
            }

            catch (Exception ex)
            {

                // Catches Scenario 1 (Low battery)

                Console.WriteLine($"Runtime Error: {ex.Message}");
            }
            finally
            {
                // This block always runs regardless of errors
                Console.WriteLine("\nSystem Session Ended.");
            }
        }
    }
}