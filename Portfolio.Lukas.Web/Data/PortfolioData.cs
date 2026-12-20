using Portfolio.Lukas.Web.Models;

namespace Portfolio.Lukas.Web.Data;

public static class PortfolioData
{
    public static PortfolioProfile Profile => new(
        Name: "Lukas Hödelmoser",
        RoleTitle: "IT Systems Engineer | Linux & Infrastructure | Cloud & DevOps",
        Tagline: "IT-Systemtechniker mit HTL-Ausbildung und praktischer Erfahrung in Serveradministration, Virtualisierung und 2nd-Level-Support.",
        AboutSummary: "IT-Systemtechniker mit Abschluss am Kolleg für Informatik und Systemtechnik (HTL Mödling) sowie praktischer Erfahrung im Betrieb von Windows-, Linux- und VMware-Umgebungen.",
        WorkingStyle: "Analytische Fehlerdiagnose, strukturierte Prozessoptimierung, saubere Dokumentation und zuverlässiger Betrieb unter realen Produktionsbedingungen.",
        Direction: "Gezielte Weiterentwicklung in den Bereichen Docker, .NET-Webentwicklung, Datenbanken (PostgreSQL) und automatisierte DevOps-Workflows.",
        Email: "l.hoedelmoser@live.de",
        Location: "Ternitz / Raum Wien, Österreich",
        GitHubUrl: "https://github.com/Lukas-Hoedelmoser",
        LinkedInUrl: "https://www.linkedin.com/in/lukas-h%C3%B6delmoser-6a4602230/",
        PhotoPath: null // Optional: Profilbild als /images/profile.webp ablegen und Pfad hier eintragen
    );

    public static IReadOnlyList<ExperienceItem> Experiences =>
    [
        new(
            Company: "cp-consult (Projekteinsatz bei Octapharma)",
            Role: "System Engineer / 2nd Level Support",
            Period: "01/2022 – 07/2022",
            Location: "Wien (Vollzeit)",
            Summary: "Serveradministration, Virtualisierung, Migrationen und 2nd-Level-Support im laufenden Unternehmensbetrieb.",
            Highlights:
            [
                "Administration von Windows-Servern, Active Directory, Updates und Diensten",
                "Administration virtueller Server mit VMware vSphere sowie Betreuung von RHEL- und SUSE-Linux-Servern",
                "Überwachung und Fehleranalyse von Backups sowie Zertifikatsverwaltung für interne Webserver",
                "Administration von Box und Verantwortung für die SharePoint-Migration inkl. Benutzersupport",
                "Selbstständige Fehleranalyse und Problemlösung im laufenden Betrieb"
            ],
            Technologies: ["Windows Server", "Active Directory", "VMware vSphere", "RHEL", "SUSE Linux", "SharePoint", "TLS/Zertifikate"]
        ),
        new(
            Company: "cp-consult (Projekteinsatz bei Frequentis AG)",
            Role: "System Engineer",
            Period: "01/2021 – 08/2021",
            Location: "Norwegen (Vollzeit)",
            Summary: "Midlife Upgrade von ICCS-3020-Systemen für sicherheitskritische Feuerwehr-Notrufzentralen.",
            Highlights:
            [
                "Serverhardware-Aufbau, Einbau und strukturierte Verkabelung vor Ort",
                "Installation und Konfiguration von VMware ESXi",
                "Einrichtung von 10-GbE-Netzwerk- und Storage-Anbindungen",
                "Konfiguration von VLANs und IP-Adresskonzepten",
                "Mitarbeit bei Hardwaremigrationen und Systemumschaltungen im laufenden Betrieb"
            ],
            Technologies: ["VMware ESXi", "10-GbE Networking", "VLANs", "Storage", "Serverhardware", "ICCS 3020"]
        ),
        new(
            Company: "LernQuadrat",
            Role: "Nachhilfelehrer",
            Period: "10/2018 – 03/2020",
            Location: "Österreich",
            Summary: "Vermittlung technischer und mathematischer Grundlagen.",
            Highlights:
            [
                "Einzel- und Gruppenunterricht in Mathematik, Informatik und verschiedenen Programmiersprachen",
                "Strukturierte Aufbereitung komplexer technischer Zusammenhänge"
            ],
            Technologies: ["Informatik", "Programmierung", "Mathematik"]
        )
    ];

    public static IReadOnlyList<SkillCategory> SkillCategories =>
    [
        new("Operating Systems",
        [
            new("Linux (RHEL, SUSE, Arch/Debian)", SkillLevel.Berufserfahrung, "Serverbetrieb, Shell-Administration und Troubleshooting"),
            new("Windows Server", SkillLevel.Berufserfahrung, "Administration, Updates, Rollen- und Dienstverwaltung")
        ]),
        new("Infrastructure & Virtualization",
        [
            new("VMware vSphere & ESXi", SkillLevel.Berufserfahrung, "Installation, Konfiguration und Betrieb virtueller Serverlandschaften"),
            new("Active Directory & SharePoint", SkillLevel.Berufserfahrung, "Verzeichnisdienst-Administration, Migrationen und Benutzersupport"),
            new("Docker & Docker Compose", SkillLevel.Lernbereich, "Containerisierung eigener Webanwendungen und Self-Hosting")
        ]),
        new("Networking",
        [
            new("TCP/IP, VLANs, 10-GbE & Storage", SkillLevel.Berufserfahrung, "Netzwerk- und Storage-Anbindung bei Infrastruktur-Upgrades"),
            new("Zertifikatsverwaltung & Nginx", SkillLevel.PraktischeAnwendung, "TLS-Zertifikate für interne Webserver und Reverse-Proxy-Konzepte"),
            new("Cisco Packet Tracer", SkillLevel.PraktischeAnwendung, "Netzwerkplanung und Routing-Grundlagen")
        ]),
        new("Automation & Scripting",
        [
            new("Python", SkillLevel.PraktischeAnwendung, "Skripting, Automatisierung und Softwareentwicklung"),
            new("Bash", SkillLevel.PraktischeAnwendung, "Automatisierung und Systemadministration unter Linux")
        ]),
        new("Development & Databases",
        [
            new("C# & .NET / Blazor", SkillLevel.PraktischeAnwendung, "Objektorientierte Entwicklung und Aufbau dieses Portfolios"),
            new("SQL & PostgreSQL", SkillLevel.PraktischeAnwendung, "Relationale Datenbanken, Abfragen und Datenmodellierung"),
            new("HTML, CSS, JavaScript", SkillLevel.PraktischeAnwendung, "Responsive Webentwicklung und UI/UX-Grundlagen"),
            new("C, Kotlin, PHP", SkillLevel.PraktischeAnwendung, "Ausbildungs- und Projektkenntnisse (u. a. Android & Mikrocontroller)")
        ])
    ];

    public static IReadOnlyList<ProjectItem> Projects =>
    [
        new(
            Title: "Portfolio-Webseite & Self-Hosted Deployment",
            Subtitle: "Statische Blazor-Web-App mit Docker Compose und Nginx Reverse Proxy",
            Status: "In Arbeit",
            ContextAndGoal: "Aufbau einer schnellen, wartbaren Portfolio-Webseite als digitale Ergänzung zum Lebenslauf ohne unnötige Laufzeitkomplexität.",
            MyRole: "Konzeption, Umsetzung in .NET / Blazor (Static SSR), Containerisierung und Integration auf einem bestehenden Hetzner-Linux-Server.",
            Architecture: "Blazor Static SSR im Docker-Container hinter einem hostseitigen Nginx-Reverse-Proxy mit TLS und sauberer Trennung zu bestehenden Diensten.",
            ChallengesAndDecisions: "Bewusste Entscheidung für Static SSR statt dauerhafter SignalR-Verbindungen für bessere Core Web Vitals und einfacheres Proxy-Setup.",
            Result: "Schlanke, barrierearme Single-Page-Anwendung mit modularer Datenstruktur und reproduzierbarem Docker-Deployment.",
            Technologies: [".NET", "Blazor Static SSR", "Docker Compose", "Nginx", "Linux", "Git"],
            RepositoryUrl: "https://github.com/Lukas-Hoedelmoser",
            LiveUrl: "https://lukas.hoedelmoser.at"
        )
    ];

    public static IReadOnlyList<EducationItem> Education =>
    [
        new(
            Institution: "HTL Mödling",
            Program: "Kolleg für Informatik und Systemtechnik",
            Period: "09/2018 – 10/2020",
            Details: "Vertiefung in Systemtechnik, Netzwerkinfrastruktur, Betriebssysteme und Softwareentwicklung."
        ),
        new(
            Institution: "HTL Mödling",
            Program: "Fachschule für Maschinenbau und Anlagentechnik",
            Period: "09/2012 – 10/2016",
            Details: "Technische Grundlagenausbildung mit starkem Praxisbezug."
        )
    ];

    public static IReadOnlyList<DocumentItem> Documents =>
    [
        new(
            Title: "Lebenslauf (PDF)",
            Description: "Vollständiger tabellarischer Lebenslauf inkl. aller Stationen und Sprachkenntnisse",
            FilePath: "/docs/Lukas_Hoedelmoser_Lebenslauf.pdf",
            IsAvailable: true
        ),
        new(
            Title: "IT-Kompetenzprofil (PDF)",
            Description: "Detaillierte Übersicht über Technologien und Schwerpunkte",
            FilePath: "/docs/Kompetenzprofil_Lukas_Hoedelmoser.pdf",
            IsAvailable: false
        )
    ];
}

