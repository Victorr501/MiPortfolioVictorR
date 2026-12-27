namespace MiPortfolioVictorR.Client.Services
{
    /// <summary>Un punto de la hoja de ruta. Con fecha está completado; sin fecha, pendiente.</summary>
    public class RoadmapStop
    {
        public string? Version { get; init; }
        public DateOnly? Date { get; init; }
        public string? Image { get; init; }
        public required string Title { get; init; }
        public required string TitleEn { get; init; }
        public required string Summary { get; init; }
        public required string SummaryEn { get; init; }
        public bool IsDone => Date is not null;
    }

    public static class OperatingSystemRoadmap
    {
        // Al terminar una versión: ponle Version, Date e Image (en wwwroot/images). Los puntos se muestran en este orden.
        public static List<RoadmapStop> GetStops() =>
        [
            new RoadmapStop
            {
                Version = "v0.2",
                Date = new DateOnly(2026, 12, 17),
                Title = "Salto a C en 32 bits",
                TitleEn = "Jump to 32-bit C",
                Summary = "El bootloader pasa a modo protegido y arranca un kernel en C que escribe en pantalla con colores.",
                SummaryEn = "The bootloader switches to protected mode and starts a C kernel that writes to the screen in color."
            },
            new RoadmapStop
            {
                Version = "v0.4",
                Date = new DateOnly(2026, 12, 25),
                Image = "images/os-v0.4.png",
                Title = "Sistema de archivos en RAM",
                TitleEn = "In-RAM file system",
                Summary = "Archivos y carpetas en memoria: crear, leer, escribir, borrar, navegar y ver el árbol. Además, el kernel se carga entero mediante LBA y la sección .bss se limpia al arrancar.",
                SummaryEn = "Files and folders in memory: create, read, write, delete, navigate and view the tree. The whole kernel is now loaded through LBA, and the .bss section is cleared at boot."
            },
            new RoadmapStop
            {
                Version = "v0.5",
                Date = new DateOnly(2026, 12, 27),
                Image = "images/os-v0.5.png",
                Title = "Teclado y shell",
                TitleEn = "Keyboard and shell",
                Summary = "Ya se puede escribir en el sistema: driver de teclado PS/2 con búfer circular y una shell con 11 comandos para navegar por los archivos en RAM, crearlos, leerlos y borrarlos.",
                SummaryEn = "You can now type into the system: a PS/2 keyboard driver with a circular buffer, and a shell with 11 commands to navigate, create, read and delete the files in RAM."
            },
            new RoadmapStop
            {
                Version = "v0.6",
                Date = new DateOnly(2026, 12, 28),
                Image = "images/os-v0.6.png",
                Title = "Memoria y disco real",
                TitleEn = "Memory and real disk",
                Summary = "Los archivos ya sobreviven a un reinicio: se guardan en un disco ATA con DMA. Además, el kernel gestiona la memoria con paginación y kmalloc, y tiene lista la base de la multiprogramación.",
                SummaryEn = "Files now survive a reboot: they are stored on an ATA disk with DMA. The kernel also manages memory with paging and kmalloc, and has the groundwork for multiprogramming in place."
            },
            new RoadmapStop
            {
                Title = "Conexión a la red",
                TitleEn = "Network connection",
                Summary = "Driver RTL8139 con DMA, DHCP y el primer ping a internet.",
                SummaryEn = "RTL8139 driver with DMA, DHCP and the first ping to the internet."
            },
            new RoadmapStop
            {
                Title = "Sistema completo",
                TitleEn = "Complete system",
                Summary = "DNS, TCP/HTTP básico, multitarea y spooling, todo integrado para cerrar la v1.0.",
                SummaryEn = "DNS, basic TCP/HTTP, multitasking and spooling, all integrated to complete v1.0."
            },
        ];
    }
}
