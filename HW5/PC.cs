namespace HW5
{
    /// <summary>
    /// Класс, описывающий стационарный персональный компьютер.
    /// </summary>
    public class DesktopPC
    {
        public string Model { get; set; }
        public double CpuFrequencyGHz { get; set; }  // тактовая частота в ГГц
        public int RamGB { get; set; }               // ОЗУ в ГБ
        public int HddGB { get; set; }               // объём жёсткого диска в ГБ

        public DesktopPC(string model, double cpuFreq, int ram, int hdd)
        {
            Model = model;
            CpuFrequencyGHz = cpuFreq;
            RamGB = ram;
            HddGB = hdd;
        }

       
        public string GetInfo()
        {
            return $"Модель: {Model}, CPU: {CpuFrequencyGHz} ГГц, RAM: {RamGB} ГБ, HDD: {HddGB} ГБ";
        }
    }
}