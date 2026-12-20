using Portfolio.Lukas.Web.Models;

namespace Portfolio.Lukas.Web.Data;

public static class PortfolioData
{
    public static PortfolioProfile Profile => new(
        Name: "Lukas Hödelmoser",
        RoleTitle: "IT Systems Engineer | Linux & Infrastructure | Cloud & DevOps",
        Tagline: "Systemtechniker mit Schwerpunkt auf stabilem Serverbetrieb, Virtualisierung und praxisnaher Automatisierung.",
        AboutSummary: "IT-Systemtechniker mit HTL-Ausbildung und praktischer Erfahrung in Serveradministration, Virtualisierung sowie 2nd-Level-Support in anspruchsvollen Unternehmensumgebungen.",
        WorkingStyle: "Strukturierte Fehleranalyse, saubere Dokumentation und pragmatische Automatisierung wiederkehrender Betriebsaufgaben.",
        Direction: "Aktive Vertiefung in Richtung Linux-Infrastruktur, Containerisierung (Docker), CI/CD und Cloud-/DevOps-Praktiken.",
        Email: "lukas@hoedelmoser.at",
        Location: "Niederösterreich / Raum Wien",
        GitHubUrl: "https://github.com/", // TODO: echten GitHub-Link eintragen oder auf null setzen
        LinkedInUrl: null,                // TODO: echten LinkedIn-Link eintragen oder auf null lassen
        PhotoPath: null                   // Optional: "/images/profile.webp"
    );

    public static IReadOnlyList<ExperienceItem> Experiences =>
    [
        new(
            Company: "Octapharma",
            Role: "System Engineer",
            Period: "YYYY – YYYY", // TODO: exakten Zeitraum aus Lebenslauf eintragen
            Location: "Wien",
            Summary: "Betrieb, Wartung und Weiterentwicklung von Server- und Infrastrukturkomponenten im regulierten Unternehmensumfeld.",
            Highlights:
            [
                "Administration von Windows-Server- und Active-Directory-Umgebungen",
                "Betreuung und Betrieb virtualisierter Systeme auf Basis von VMware vSphere / ESXi",
                "Bearbeitung komplexer Störungen im 2nd-Level-Support inklusive Dokumentation"
            ],
            Technologies: ["Windows Server", "Active Directory", "VMware vSphere", "ESXi", "2nd-Level-Support"]
        ),
        new(
            Company: "Frequentis AG",
            Role: "System Engineer",
            Period: "YYYY – YYYY", // TODO: exakten Zeitraum aus Lebenslauf eintragen
            Location: "Wien / Projektstandorte",
            Summary: "Infrastruktur- und Systembetrieb für sicherheitskritische Kommunikations- und Leitsysteme.",
            Highlights:
            [
                "Installation, Konfiguration und Wartung von Linux- und Windows-Serversystemen",
                "Fehleranalyse und Systemstabilisierung im laufenden Projekt- und Kundenbetrieb",
                "Zusammenarbeit mit Fachabteilungen bei Rollouts und Systemupdates"
            ],
            Technologies: ["Linux", "Windows Server", "Netzwerktechnik", "Virtualisierung"]
        )
    ];

    public static IReadOnlyList<SkillCategory> SkillCategories =>
    [
        new("Operating Systems",
        [
            new("Windows Server", SkillLevel.Berufserfahrung, "Administration, Rollen & Dienste im Produktivbetrieb"),
            new("Linux (Debian / Arch / Ubuntu)", SkillLevel.Berufserfahrung, "Serverbetrieb, Shell-Administration, Troubleshooting")
        ]),
        new("Infrastructure & Virtualization",
        [
            new("VMware vSphere / ESXi", SkillLevel.Berufserfahrung, "VM-Lifecycle, Ressourcenverwaltung, Host-Betrieb"),
            new("Active Directory", SkillLevel.Berufserfahrung, "Benutzer-, Gruppen- und Richtlinienverwaltung"),
            new("Docker & Docker Compose", SkillLevel.PraktischeAnwendung, "Containerisierter Betrieb eigener Dienste und Web-Apps")
        ]),
        new("Networking",
        [
            new("TCP/IP, DNS, HTTP/TLS", SkillLevel.Berufserfahrung, "Fehlersuche, Zertifikate, Domain- und Routing-Konzepte"),
            new("Nginx Reverse Proxy", SkillLevel.PraktischeAnwendung, "TLS-Terminierung und Multi-Service-Routing auf Linux-Hosts")
        ]),
        new("Automation & Scripting",
        [
            new("Bash / Shell-Scripting", SkillLevel.PraktischeAnwendung, "Automatisierung von Routineaufgaben auf Linux-Systemen"),
            new("PowerShell", SkillLevel.PraktischeAnwendung, "Windows-Administration und wiederkehrende Abfragen")
        ]),
        new("Cloud & DevOps",
        [
            new("Git & GitHub", SkillLevel.PraktischeAnwendung, "Versionsverwaltung, strukturierte Workflows"),
            new("CI/CD (GitHub Actions)", SkillLevel.Lernbereich, "Automatisierte Builds und containerisierte Deployments"),
            new("Cloud-Grundlagen (Hetzner / IaaS)", SkillLevel.PraktischeAnwendung, "Aufbau und Absicherung eigener Linux-Server")
        ]),
        new("Development",
        [
            new(".NET / ASP.NET Core / Blazor", SkillLevel.Lernbereich, "Umsetzung dieses Portfolios und eigener Web-Komponenten")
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
            RepositoryUrl: null,
            LiveUrl: "https://lukas.hoedelmoser.at"
        )
        // Weitere reale Projekte (z. B. Homelab, Self-Hosted Services, CI/CD) hier ergänzen, sobald ausgearbeitet.
    ];

    public static IReadOnlyList<EducationItem> Education =>
    [
        new(
            Institution: "HTL Mödling",
            Program: "Kolleg Informatik – Systemtechnik",
            Period: "2018 – 2020",
            Details: "Vertiefung in Systemtechnik, Netzwerkinfrastruktur, Betriebssysteme und Softwareentwicklung."
        ),
        new(
            Institution: "HTL Mödling",
            Program: "Fachschule Maschinenbau- und Anlagentechnik",
            Period: "2012 – 2016",
            Details: "Technische Grundlagenausbildung mit starkem Praxisbezug."
        )
    ];

    public static IReadOnlyList<DocumentItem> Documents =>
    [
        new("Lebenslauf (PDF)", "Aktueller tabellarischer Lebenslauf", "/docs/Lebenslauf_Lukas_Hoedelmoser.pdf", IsAvailable: false),
        new("IT-Kompetenzprofil (PDF)", "Detaillierte Übersicht über Technologien und Schwerpunkte", "/docs/Kompetenzprofil_Lukas_Hoedelmoser.pdf", IsAvailable: false)
    ];
}

