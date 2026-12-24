namespace MestreDoPC
{
    public static class CategoryLabels
    {
        public static string Of(ComponentCategory c) => c switch
        {
            ComponentCategory.Motherboard => "Placa-mãe",
            ComponentCategory.Cpu         => "CPU",
            ComponentCategory.Ram         => "Memória",
            ComponentCategory.Storage     => "Armazenamento",
            ComponentCategory.Gpu         => "GPU",
            ComponentCategory.Psu         => "Fonte",
            ComponentCategory.Cooler      => "Cooler",
            ComponentCategory.Case        => "Gabinete",
            _                             => c.ToString()
        };

        public static string Short(ComponentCategory c) => c switch
        {
            ComponentCategory.Motherboard => "MOBO",
            ComponentCategory.Cpu         => "CPU",
            ComponentCategory.Ram         => "RAM",
            ComponentCategory.Storage     => "HD",
            ComponentCategory.Gpu         => "GPU",
            ComponentCategory.Psu         => "PSU",
            ComponentCategory.Cooler      => "COOL",
            ComponentCategory.Case        => "GAB",
            _                             => "?"
        };
    }
}
