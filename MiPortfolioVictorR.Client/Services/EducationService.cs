using MiPortfolioVictorR.Shared.Models;
using MiPortfolioVictorR.Shared.Constants;

namespace MiPortfolioVictorR.Client.Services
{
    public class EducationService
    {
        // Certificate codes distinguish courses with the same title but different issues.
        public string? GetCertificateImage(Course course) => course.CertificateCode switch
        {
            "w9SGGG-H9dR" => "images/AzureFundamentals.png",
            "6eba7a1f-1374-4892-b84b-3dc3fc235042" => "images/AprendeSQL.png",
            "dkuiobpqxrhd" => "images/Claude_with_google.png",
            "sokg7x5cq5uk" => "images/ClaudeWithAmazon.png",
            "dwvj2opty2h6" => "images/Screenshot 2026-12-22 212159.png",
            "k7o8rpzghmjj" => "images/Screenshot 2026-12-22 212225.png",
            "crxfjc9mr3zj" => "images/Screenshot 2026-12-22 212258.png",
            "9no8dksetih2" => "images/Screenshot 2026-12-22 212308.png",
            "w83645waksha" => "images/Screenshot 2026-12-22 212316.png",
            "iz88pdhhjtng" => "images/Screenshot 2026-12-22 212326.png",
            "zkj422fhq4sy" => "images/Screenshot 2026-12-22 212345.png",
            "47k785wx8dhx" => "images/Screenshot 2026-12-22 212355.png",
            "od3rmxzceuun" => "images/Screenshot 2026-12-22 212407.png",
            "y7m6cx8gscu8" => "images/Screenshot 2026-12-22 212420.png",
            "ghw276ehbf7q" => "images/Screenshot 2026-12-22 212431.png",
            "9z9oqgo6npae" => "images/Screenshot 2026-12-22 212439.png",
            "gypqcghet2ao" => "images/Screenshot 2026-12-22 212451.png",
            "uvqdto95pcud" => "images/Screenshot 2026-12-22 212508.png",
            "1064f2fa6f39ef2466efb2d5fcbf62e7" => "images/Screenshot 2026-12-22 213026.png",
            "daad85c29cf37c53472c9a6efb62ad27" => "images/Screenshot 2026-12-22 213036.png",
            _ => null
        };

        public List<Education> GetEducation() => [
            new Education
            {
                Period   = "2026 – Present",
                Title    = "Grado Universitario en Ingeniería Informática",
                TitleEn  = "Bachelor's Degree in Computer Engineering",
                Center   = "Universidad Internacional de La Rioja - Online",
                Location = "Madrid, España"
            },
            new Education
            {
                Period   = "2023 – 2025",
                Title    = "Grado Superior en Desarrollo de Aplicaciones Multiplataforma",
                TitleEn  = "Higher National Diploma in Multiplatform Application Development",
                Center   = "IES Enrique Tierno Galván",
                Location = "Madrid, España"
            },
            new Education
            {
                Period   = "2021 – 2023",
                Title    = "Grado Medio en Sistemas Microinformáticos y Redes",
                TitleEn  = "Intermediate National Diploma in Microcomputer Systems and Networks",
                Center   = "Salesianos Ciudad de los Muchachos",
                Location = "Madrid, España"
            },
            new Education
            {
                Period   = "2017 – 2021",
                Title    = "Educación Secundaria Obligatoria (ESO)",
                TitleEn  = "Compulsory Secondary Education (ESO)",
                Center   = "Salesianos Ciudad de los Muchachos",
                Location = "Madrid, España"
            }
        ];

        public List<Course> GetCourses() => [
            // Cursos de Microsoft
            new Course { Name = "Certificación Microsoft Certified: Azure Fundamentals", NameEn = "Microsoft Certified: Azure Fundamentals Certification", CertificateCode = "w9SGGG-H9dR" , Platform = "Microsoft Learn", Url = "archivos/Azure_Fundamentals.pdf" },
            new Course { Name = "Expediente completo Microsoft Learn",                                                        NameEn = "Full Microsoft Learn Transcript",                                                  Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/es-es/users/vctorrubnrubio-7324/transcript/deq20c1q5klpg4n"},
            new Course { Name = "Creación de aplicaciones en .NET con C#",                                                    NameEn = "Building .NET Applications with C#",                                               Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/vthujkbm" },
            new Course { Name = "Escribir el primer código con C# (parte 1)",                                                 NameEn = "Write Your First Code with C# (Part 1)",                                          Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/DUA48YPJ?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Creación y ejecución de aplicaciones de consola de C# sencillas (parte 2)",                  NameEn = "Create and Run Simple C# Console Applications (Part 2)",                           Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/FQL7EMVX?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Adición de lógica a aplicaciones de consola de C# (parte 3)",                               NameEn = "Add Logic to C# Console Applications (Part 3)",                                    Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/AK99ZC57?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Trabajo con datos de variables en aplicaciones de consola de C# (parte 4)",                  NameEn = "Work with Variable Data in C# Console Applications (Part 4)",                      Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/KCATYSUB?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Creación de métodos en aplicaciones de consola de C# (parte 5)",                             NameEn = "Create Methods in C# Console Applications (Part 5)",                               Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/9RBB76ZU?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Depuración de aplicaciones de consola de C# (parte 6)",                                     NameEn = "Debug C# Console Applications (Part 6)",                                           Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/AKUNJSM7?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Comprender los aspectos básicos de ASP.NET Core",                                            NameEn = "Understand ASP.NET Core Fundamentals",                                             Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/9RDHDWKU?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Compilación de aplicaciones web con ASP.NET Core para principiantes",                        NameEn = "Build Web Apps with ASP.NET Core for Beginners",                                   Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/ZD8QVFS2?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Creación de aplicaciones y servicios nativos en la nube con .NET y ASP.NET Core",           NameEn = "Build Cloud-Native Apps and Services with .NET and ASP.NET Core",                   Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/B9ZLCCRD?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Introducción a la infraestructura en la nube: Conceptos de la nube",                         NameEn = "Introduction to Cloud Infrastructure: Cloud Concepts",                             Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/7BHGYNDZ?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Introducción a la infraestructura en la nube: Arquitectura y servicios de Azure",            NameEn = "Introduction to Cloud Infrastructure: Azure Architecture and Services",              Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/AK3Y6TA7?sharingId=7BA3BE6C81F7F8" },
            new Course { Name = "Introducción a la infraestructura en la nube: Administración y gobernanza de Azure",         NameEn = "Introduction to Cloud Infrastructure: Azure Management and Governance",             Platform = "Microsoft Learn", Url = "https://learn.microsoft.com/api/achievements/share/es-es/VctorRubnRubio-7324/AK3Y9BN7?sharingId=7BA3BE6C81F7F8" },


            // UNIR - Universidad Internacional de La Rioja
            new Course { Name = "Curso de Programación en Python", Platform = "UNIR - Universidad Internacional de La Rioja", CertificateCode = "PER 17015"},
            new Course { Name = "Curso de preparación para la Certificación AWS Cloud Practitioner", Platform = "UNIR - Universidad Internacional de La Rioja", CertificateCode = "PER 17017"},
            new Course { Name = "Curso de preparación para la Certificación AZ-900: Microsoft Azure Fundamentals", Platform = "UNIR - Universidad Internacional de La Rioja", CertificateCode = "PER 17016"},

            // Otros cursos
            new Course { Name = "Prompting responsable: maximiza la IA en tu negocio",  NameEn = "Responsible Prompting: Maximize AI in Your Business",        Platform = "Santander Open Academy", CertificateCode = "OA-2025-1027001886068" },
            new Course { Name = "Copilot",                                               NameEn = "Copilot",                                                     Platform = "Santander Open Academy", CertificateCode = "OA-2025-1023001873792" },
            new Course { Name = "Cursor con Python: desarrollo inteligente con IA",      NameEn = "Cursor with Python: Intelligent Development with AI",          Platform = "Santander Open Academy", CertificateCode = "OA-2025-1023001873028" },
            new Course { Name = "Python",                                                NameEn = "Python",                                                      Platform = "Santander Open Academy", CertificateCode = "OA-2025-1024001877514" },
            new Course { Name = "Curso de Iniciación al Desarrollo con IA. Versión 1",              NameEn = "Introduction to AI Development Course. Version 1",                       Platform = "Big School" },
            new Course { Name = "Curso de Iniciación al Desarrollo con IA. Versión 4",              NameEn = "Introduction to AI Development Course",                       Platform = "Big School",  Url= "archivos/BigData_Desarrollo_Con_IA_Version4.pdf"},

            // Anthropic
            new Course { Name = "Claude Code in Action", Date = new DateOnly(2026, 12, 22), CertificateCode = "1064f2fa6f39ef2466efb2d5fcbf62e7", Platform = "Anthropic", Url = "https://academy.claude.com/verify/1064f2fa6f39ef2466efb2d5fcbf62e7" },
            new Course { Name = "Certificate of completion: Claude Code 101", Date = new DateOnly(2026, 12, 22), CertificateCode = "daad85c29cf37c53472c9a6efb62ad27", Platform = "Anthropic", Url = "https://academy.claude.com/verify/daad85c29cf37c53472c9a6efb62ad27" },
            new Course { Name = "Claude with Google Cloud's Vertex AI",                    Platform = "Anthropic", CertificateCode = "dkuiobpqxrhd", Url= "https://verify.skilljar.com/c/dkuiobpqxrhd" },
            new Course { Name = "Claude in Amazon Bedrock",                                Platform = "Anthropic", CertificateCode = "sokg7x5cq5uk", Url= "https://verify.skilljar.com/c/sokg7x5cq5uk" },
            new Course { Name = "Building with the Claude API",                            Platform = "Anthropic", CertificateCode = "dwvj2opty2h6", Url= "https://verify.skilljar.com/c/dwvj2opty2h6" },
            new Course { Name = "Certificate of completion: AI Capabilities and Limitations", Platform = "Anthropic", CertificateCode = "k7o8rpzghmjj", Url= "https://verify.skilljar.com/c/k7o8rpzghmjj" },
            new Course { Name = "Certificate of completion: Introduction to subagents",    Platform = "Anthropic", CertificateCode = "crxfjc9mr3zj", Url= "https://verify.skilljar.com/c/crxfjc9mr3zj" },
            new Course { Name = "Certificate of completion: Introduction to agent skills", Platform = "Anthropic", CertificateCode = "9no8dksetih2", Url= "https://verify.skilljar.com/c/9no8dksetih2" },
            new Course { Name = "Introduction to Model Context Protocol",                  Platform = "Anthropic", CertificateCode = "w83645waksha", Url= "https://verify.skilljar.com/c/w83645waksha" },
            new Course { Name = "Model Context Protocol: Advanced Topics",                 Platform = "Anthropic", CertificateCode = "iz88pdhhjtng", Url= "https://verify.skilljar.com/c/iz88pdhhjtng" },
            new Course { Name = "Certificate of Completion: AI Fluency Framework & Foundations", Platform = "Anthropic", CertificateCode = "zkj422fhq4sy", Url= "https://verify.skilljar.com/c/zkj422fhq4sy" },
            new Course { Name = "Certificate of completion: AI Fluency for nonprofits",    Platform = "Anthropic", CertificateCode = "47k785wx8dhx", Url= "https://verify.skilljar.com/c/47k785wx8dhx" },
            new Course { Name = "Certificate of completion: Teaching the AI Fluency Framework", Platform = "Anthropic", CertificateCode = "od3rmxzceuun", Url= "https://verify.skilljar.com/c/od3rmxzceuun" },
            new Course { Name = "Certificate of completion: AI Fluency for students",      Platform = "Anthropic", CertificateCode = "y7m6cx8gscu8", Url="https://verify.skilljar.com/c/y7m6cx8gscu8" },
            new Course { Name = "Certificate of completion: AI Fluency for educators",     Platform = "Anthropic", CertificateCode = "ghw276ehbf7q", Url= "https://verify.skilljar.com/c/ghw276ehbf7q" },
            new Course { Name = "Claude Code in Action", Date = new DateOnly(2026, 4, 23), Platform = "Anthropic", CertificateCode = "9z9oqgo6npae", Url= "https://verify.skilljar.com/c/9z9oqgo6npae" },
            new Course { Name = "Certificate of completion: Introduction to Claude Cowork", Platform = "Anthropic", CertificateCode = "gypqcghet2ao", Url= "https://verify.skilljar.com/c/gypqcghet2ao" },
            new Course { Name = "Certificate of completion: Claude code 101", Date = new DateOnly(2026, 4, 23), Platform = "Anthropic", CertificateCode = "uvqdto95pcud", Url= "https://verify.skilljar.com/c/uvqdto95pcud" },
            new Course { Name = "Certificate of completion: Claude 101",                   Platform = "Anthropic", CertificateCode = "e5y2kpn3teyi", Url= "https://verify.skilljar.com/c/e5y2kpn3teyi" },

            // Midudev
            new Course { Name = "Aprende SQL - Curso completo", Platform = "midudev", CertificateCode = "6eba7a1f-1374-4892-b84b-3dc3fc235042", Url = "https://certificados.midudev.com/6eba7a1f-1374-4892-b84b-3dc3fc235042.pdf"},


        ];
    }
}
