using MiPortfolioVictorR.Shared.Models;

namespace MiPortfolioVictorR.Client.Services
{
    public static class OperatingSystemUpdates
    {
        // Añade aquí una entrada con su fecha cada vez que se actualice el proyecto.
        public static List<PfcUpdate> GetUpdates() =>
        [
            new PfcUpdate
            {
                Date = new DateOnly(2026, 11, 15),
                Title = "Primer borrador del proyecto",
                TitleEn = "First project draft",
                Description = "Definición inicial de la visión, las tecnologías previstas, la documentación y la hoja de ruta de OS.",
                DescriptionEn = "Initial definition of the vision, planned technologies, documentation and roadmap for OS."
            },
            new PfcUpdate
            {
                Date = new DateOnly(2026, 11, 27),
                Title = "Estructurar el proyecto y comprender la complejidad",
                TitleEn = "Structure the project and understand the complexity",
                Description = "Construir un sistema operativo desde cero es como escalar el Everest. Tras investigar cómo abordar la implementación, vi que necesitaba asentar muchos conceptos internos y de lenguaje. Por eso, he decidido centrarme primero en aprender C y Ensamblador, además de estudiar 'Sistemas Operativos Modernos' (3.ª ed.) de Andrew S. Tanenbaum.",
                DescriptionEn = "Building an OS from scratch feels like climbing Mount Everest. After researching how to implement the project, I realized I needed a stronger foundation in low-level internals and systems languages. Because of that, I decided to focus on learning C and Assembly while studying Andrew S. Tanenbaum's 'Modern Operating Systems' (3rd Ed.)."
            },
            new PfcUpdate
            {
                Date = new DateOnly(2026, 11, 30),
                Title = "Creación del entorno de desarrollo",
                TitleEn = "Create the development environment",
                Description = "Hoy hemos creado y configurado el entorno de desarrollo para optimizar el flujo de trabajo utilizando WSL2 integrado con Visual Studio Code. Para el toolchain en Ubuntu hemos instalado los paquetes build-essential, nasm, qemu-system-x86, make, gdb y gcc-multilib",
                DescriptionEn = "Today we set up and configured the development environment to streamline the workflow using WSL2 integrated with Visual Studio Code. For the Ubuntu toolchain, we installed build-essential, nasm, qemu-system-x86, make, gdb, and gcc-multilib."
            },
            new PfcUpdate
            {
                Date = new DateOnly(2026, 12, 17),
                Title = "Hito v0.2: Modo Protegido (32 bits) y Kernel en C",
                TitleEn = "Milestone v0.2: Protected Mode (32-bit) and C Kernel",
                Description = "Implementado el salto de 16 a 32 bits en boot.asm (A20, GDT, CR0 y far jump), la carga del kernel desde disco (int 0x13), el puente kernel_entry.asm y el driver VGA modular (vga.h/vga.c). Se configuró el enlazado con linker.ld y Makefile, logrando arrancar un kernel en C en QEMU con pantalla limpia y salida en color.",
                DescriptionEn = "Implemented the 16-bit to 32-bit switch in boot.asm (A20, GDT, CR0, and far jump), disk kernel loading (int 0x13), the kernel_entry.asm bridge, and the modular VGA driver (vga.h/vga.c). Configured linking with linker.ld and Makefile, successfully booting a C kernel in QEMU with a cleared screen and colored text output."
            },
            new PfcUpdate
            {
                Date = new DateOnly(2026, 12, 25),
                Title = "Hito v0.4: Sistema de archivos en RAM",
                TitleEn = "Milestone v0.4: In-RAM file system",
                Description = "Implementado un sistema de archivos jerárquico en memoria (src/kernel/fs/) para crear, leer, escribir, borrar, navegar entre carpetas y mostrar el árbol, con una demostración al arrancar. Durante el desarrollo se resolvieron dos problemas: el bootloader ahora carga todos los sectores del kernel mediante LBA en lugar de dos fijos, y kernel_entry.asm pone a cero la sección .bss antes de llamar a kernel_main.",
                DescriptionEn = "Implemented a hierarchical in-memory file system (src/kernel/fs/) to create, read, write, delete, navigate between folders and display the tree, with a demo at boot. Two problems were solved along the way: the bootloader now loads every kernel sector through LBA instead of a fixed two, and kernel_entry.asm clears the .bss section before calling kernel_main."
            },
        ];
    }
}
