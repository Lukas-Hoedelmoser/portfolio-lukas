# Portfolio Lukas -- Projektstart

**Stand:** 19.12.2026\
**Status:** Konzept teilweise festgelegt, lokale Entwicklung startet

## 1. Ziel

Eine professionelle persönliche IT-Portfolio-Webseite als Ergänzung zum
Lebenslauf. Sie soll Berufserfahrung, technische Kompetenzen und
praktische IT-Projekte präsentieren und als Referenz für Bewerbungen
dienen.

## 2. Domain-Konzept

Die Familien-Domain soll langfristig mehreren Familienmitgliedern eigene
Subdomains ermöglichen.

  --------------------------------------------------------------------------
  Domain                    Zweck                    Status
  ------------------------- ------------------------ -----------------------
  `lukas.hoedelmoser.at`    Persönliches Portfolio   Hauptadresse

  `hoedelmoser.at`          Weiterleitung auf        Für den Anfang
                            `lukas.hoedelmoser.at`   vorgesehen

  `joseph.hoedelmoser.at`   Eigenständige Seite für  Später
                            Joseph                   

  Weitere Subdomains        Webseiten weiterer       Später
                            Familienmitglieder       
  --------------------------------------------------------------------------

**Wichtig:** `hoedelmoser.at` soll später per HTTP-Weiterleitung (301
oder 308) auf `lukas.hoedelmoser.at` zeigen. Die DNS-Konfiguration
allein übernimmt diese Weiterleitung nicht.

## 3. Projekt- und Namenskonventionen

  Ebene              Name
  ------------------ -----------------------
  Git-Repository     `portfolio-lukas`
  Projektordner      `portfolio-lukas`
  .NET-Projekt       `Portfolio.Lukas.Web`
  Namespace          `Portfolio.Lukas.Web`
  Docker-Container   `portfolio-lukas-web`

## 4. Technischer Stack

-   .NET 10
-   Blazor Web App
-   Interactivity: Server
-   Zunächst keine Datenbank
-   Inhalte modular über Models und Data-Strukturen
-   Git und GitHub für Versionsverwaltung
-   Docker Compose für den späteren Betrieb
-   Linux-Server bei Hetzner
-   Nginx als Reverse Proxy
-   HTTPS / TLS

Kubernetes ist für dieses Projekt nicht vorgesehen. Docker Compose ist
für die einzelne Portfolio-Webseite ausreichend.

## 5. Designrichtung und Seitenstruktur

Bisherige gestalterische Richtung:

-   Dark Design
-   Anthrazit als primäre Hintergrundfarbe
-   Technisches Blau als Akzentfarbe
-   Schriftart Inter
-   Responsive Design für Desktop und Mobile
-   Zurückhaltendes, professionelles Erscheinungsbild
-   Single-Page-Website mit Navigation zwischen Sektionen
-   Profilfoto

Geplante Bereiche:

1.  Hero -- Name, Berufsbezeichnung und kurze Vorstellung
2.  About -- berufliches und persönliches Profil
3.  Experience -- Berufserfahrung
4.  Skills -- technische Kompetenzen
5.  Projects -- praktische IT-Projekte
6.  Education -- Ausbildung und Zertifikate
7.  Contact -- Kontaktmöglichkeiten

Zusätzlich sollen Lebenslauf, IT-Kompetenzprofil und gegebenenfalls
Projektprofile als PDF herunterladbar sein.

## 6. Projektprofile -- was damit gemeint ist

Projektprofile sind kurze Beschreibungen praktischer IT-Projekte. Sie
sollen zeigen, dass nicht nur Technologien bekannt sind, sondern damit
auch Lösungen gebaut und betrieben werden können.

Mögliche Themen -- nur aufnehmen, wenn sie tatsächlich umgesetzt wurden
und fachlich vertreten werden können:

-   Self-hosted Infrastructure: Docker, Linux, Reverse Proxy, Netzwerk
    und Serveradministration
-   DevOps: GitHub Actions, CI/CD, automatisierte Builds und Deployments
-   Web/API: .NET, ASP.NET Core, PostgreSQL und REST APIs
-   Homelab: Virtualisierung, Linux-Administration und selbst gehostete
    Dienste

Ein Projektprofil kann enthalten:

-   Ausgangssituation und Ziel
-   Eigene Aufgaben
-   Verwendete Technologien
-   Architektur
-   Herausforderungen und Lösungen
-   Ergebnis, gegebenenfalls Screenshots oder GitHub-Link

## 7. Bestehende Hetzner-Infrastruktur

Auf dem Hetzner-Server läuft bereits `api.baubruder.at`.

Bisherige Annahmen des Nutzers:

-   `api.baubruder.at` läuft vermutlich über Docker Compose.
-   Nginx läuft vermutlich direkt auf dem Host.
-   Nginx verwaltet derzeit nur `api.baubruder.at`.

Diese Annahmen müssen vor dem Deployment überprüft werden.

Geplantes Zielbild (noch nicht verifiziert):

``` text
Hetzner-Server
├── Host
│   ├── Nginx
│   │   ├── api.baubruder.at
│   │   └── lukas.hoedelmoser.at
│   └── Docker Engine
│       ├── bestehende baubruder-API
│       └── portfolio-lukas-web
└── DNS
    ├── api.baubruder.at
    ├── lukas.hoedelmoser.at
    └── hoedelmoser.at
```

Leitplanken für das Deployment:

-   Bestehende Nginx-Konfigurationen nicht überschreiben.
-   Keine Ports bestehender Container belegen.
-   Bestehende API nicht unterbrechen.
-   Portfolio als eigenständigen Dienst betreiben.
-   Nur einen zusätzlichen Nginx-Virtual-Host bzw. eine passende
    Proxy-Regel ergänzen, falls erforderlich.
-   DNS und TLS erst im geplanten Deployment-Schritt konfigurieren.
-   Kubernetes nicht einführen.

## 8. Entwicklungsumgebung

Lokale Umgebung: Mabox Linux / Manjaro, `arch-x64`.

Gemeldete Versionen am 19.12.2026:

``` text
.NET SDK: 10.0.114
ASP.NET Core Runtime: 10.0.14
.NET Runtime: 10.0.14
Git: 2.56.1
```

Ein Systemupdate lief zum Zeitpunkt der Versionsabfrage. Versionsnummern
können sich daher noch leicht ändern.

## 9. Bisherige Projekt-Reihenfolge

1.  Lebenslauf finalisieren -- **erledigt**
2.  IT-Kompetenzprofil erstellen -- **vermutlich erledigt; finalen Stand
    prüfen**
3.  Projektprofile ausarbeiten -- **noch offen / Umfang klären**
4.  Portfolio-Webseite entwickeln -- **offen**
5.  Auf Hetzner deployen -- **offen**

## 10. Geplanter Ablauf

1.  Lokal entwickeln.
2.  Lokal testen: Layout, Responsive Design, Funktionalität, Downloads
    und Build.
3.  Deployment vorbereiten: Docker-Image und Serverkonfiguration.
4.  Hetzner-Deployment durchführen, ohne bestehende Dienste zu
    beeinträchtigen.
5.  Live testen: DNS, HTTPS, Reverse Proxy und Erreichbarkeit.

## 11. Erste lokale Schritte

Nach Abschluss des laufenden Systemupdates:

``` bash
mkdir -p ~/Projects/portfolio-lukas
cd ~/Projects/portfolio-lukas

dotnet new blazor \
  -n Portfolio.Lukas.Web \
  --interactivity Server

git init
git status

dotnet run --project Portfolio.Lukas.Web
```

Anschließend die von `dotnet run` ausgegebene lokale URL im Browser
öffnen.

## 12. Arbeitsweise und Zeitrahmen

Angestrebtes erstes Ergebnis: eine vollständige, lokal lauffähige erste
Version innerhalb von ungefähr zwei Stunden. Das ist ein ambitioniertes
MVP-Ziel; Feinschliff und Deployment können danach folgen.

Arbeitsweise:

-   In kleinen Abschnitten vorgehen.
-   Vor Änderungen erklären, was gemacht wird und warum.
-   Implementieren und anschließend testen.
-   Nächsten Schritt nach Freigabe beginnen.
-   Bestehende Entscheidungen und den vereinbarten Umfang nicht ohne
    Zustimmung ändern.

## 13. Offene Punkte vor dem Deployment

-   Tatsächliche Docker-Compose-Konfiguration der bestehenden API
    prüfen.
-   Tatsächliche Nginx-Konfiguration auf dem Host prüfen.
-   Portbelegung und Docker-Netzwerke prüfen.
-   DNS-Verwaltung und aktuelle DNS-Einträge für `hoedelmoser.at`
    prüfen.
-   TLS-Zertifikate und Erneuerungskonzept festlegen.
-   Festlegen, ob die Root-Domain per Nginx-Redirect oder über einen
    anderen geeigneten Redirect-Dienst weiterleitet.

------------------------------------------------------------------------

**Nächster konkreter Schritt:** Systemupdate abschließen, Projektgerüst
lokal erstellen und prüfen, ob die Blazor-Anwendung im Browser startet.
