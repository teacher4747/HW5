namespace Hardware
{
    
    public class Laptop
    {
        public string Model { get; set; }
        public double CpuFrequencyGHz { get; set; }
        public int RamGB { get; set; }
        public int HddGB { get; set; }
        public double WeightKg { get; set; } 

        public Laptop(string model, double cpuFreq, int ram, int hdd, double weight)
        {
            Model = model;
            CpuFrequencyGHz = cpuFreq;
            RamGB = ram;
            HddGB = hdd;
            WeightKg = weight;
        }

       
        public string GetInfo()
        {
            return $"Модель: {Model}, CPU: {CpuFrequencyGHz} ГГц, RAM: {RamGB} ГБ, HDD: {HddGB} ГБ, Масса: {WeightKg} кг";
        }
    }
}
