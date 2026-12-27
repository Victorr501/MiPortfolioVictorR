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
            new PfcUpdate
            {
                Date = new DateOnly(2026, 12, 27),
                Title = "Hito v0.5: Teclado PS/2 y shell interactiva",
                TitleEn = "Milestone v0.5: PS/2 keyboard and interactive shell",
                Description = "Implementado el driver de teclado: la IRQ1 lee los scancodes del puerto 0x60, los traduce a ASCII (con Shift y Bloq Mayús) y los guarda en un búfer circular que descarta teclas si se llena; mientras no hay nada que leer, la CPU espera con hlt. El driver VGA ahora permite borrar con retroceso y mueve el cursor de hardware. Sobre esa base funciona la shell, que separa cada línea en comando y argumentos y se conecta al sistema de archivos en RAM: help, clear, ls, cd, pwd, tree, mkdir, touch, write, cat y rm.",
                DescriptionEn = "Implemented the keyboard driver: IRQ1 reads scancodes from port 0x60, translates them to ASCII (with Shift and Caps Lock) and stores them in a circular buffer that drops keys when full; while there is nothing to read, the CPU waits with hlt. The VGA driver now supports backspace and moves the hardware cursor. The shell runs on top of this, splitting each line into a command and arguments and connecting to the in-RAM file system: help, clear, ls, cd, pwd, tree, mkdir, touch, write, cat and rm."
            },
            new PfcUpdate
            {
                Date = new DateOnly(2026, 12, 28),
                Title = "Hito v0.6: Paginación, kmalloc y disco persistente",
                TitleEn = "Milestone v0.6: Paging, kmalloc and persistent disk",
                Description = "El kernel reparte la RAM en marcos de 4 KiB, activa la paginación y ofrece kmalloc y kfree. Un driver ATA con DMA (o PIO si no está disponible) guarda carpetas y archivos en disk.img, y la shell suma los comandos sync y format. Para que un corte no mezcle versiones de un archivo, el contenido nuevo se escribe en bloques libres y solo después se cambia el inodo; y un disco con otros datos nunca se formatea sin confirmación. También se detectan los desbordamientos de pila: una página sin mapear los delata y el doble fallo se atiende con su propia TSS y su propia pila. Quedan preparados el cambio de contexto y el paso a anillo 3, aunque todavía no los usa ningún programa.",
                DescriptionEn = "The kernel splits RAM into 4 KiB frames, enables paging and provides kmalloc and kfree. An ATA driver with DMA (or PIO when unavailable) stores folders and files in disk.img, and the shell gains the sync and format commands. To keep a power cut from mixing versions of a file, new content is written to free blocks and only then is the inode switched; and a disk holding other data is never formatted without confirmation. Stack overflows are detected too: an unmapped page exposes them, and the double fault is handled with its own TSS and its own stack. Context switching and the move to ring 3 are in place, although no program uses them yet."
            },
        ];
    }
}
