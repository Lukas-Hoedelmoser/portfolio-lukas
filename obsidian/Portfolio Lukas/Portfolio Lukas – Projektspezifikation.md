# Portfolio Lukas – Projektspezifikation

**Version:** 1.0  
**Stand:** 19.12.2026  
**Status:** Konzept / Grundlage für die Implementierung  
**Primärer Zweck:** Bewerbungsinstrument für IT-Stellen

---

## 1. Projektziel

Die Website ist die professionelle digitale Ergänzung zum Lebenslauf. Sie richtet sich an Recruiter, Personalverantwortliche, IT-Teamleiter und technische Entscheider.

Sie soll in kurzer Zeit vermitteln:

- Wer ist Lukas?
    
- Welche IT-Erfahrung und Kompetenzen bringt er mit?
    
- Welche praktischen Arbeiten belegen diese Kompetenzen?
    
- Wie kann man Kontakt aufnehmen und den Lebenslauf herunterladen?
    

**Erfolgskriterien:**

1. Berufliches Profil und angestrebte Richtung sind unmittelbar verständlich.
    
2. Relevante Berufserfahrung und Kompetenzen sind leicht auffindbar.
    
3. Aussagen werden durch konkrete Tätigkeiten und Projekte belegt.
    
4. Lebenslauf und ergänzende Unterlagen sind einfach zugänglich.
    
5. Die Seite funktioniert auf Mobilgeräten und ist barrierearm, schnell und wartbar.
    

Die Technologie und Gestaltung dienen dem Bewerbungszweck. Die Website ist kein allgemeiner Blog und kein technisches Experiment.

## 2. Zielgruppen

- Recruiter und Personalverantwortliche
    
- IT-Teamleiter und Hiring Manager
    
- Technische Entscheider und potenzielle Kollegen
    

Die Seite muss sowohl einen schnellen Überblick als auch eine vertiefte technische Betrachtung ermöglichen.

## 3. Positionierung und berufliche Inhalte

Vorläufige Positionierung:

**IT Systems Engineer | Linux & Infrastructure | Cloud & DevOps**

Die Formulierung ist vor Veröffentlichung anhand tatsächlicher Erfahrung und angestrebter Stellen zu überprüfen. Entwicklungsfelder dürfen nicht als langjährige Berufserfahrung dargestellt werden.

Bekannte berufliche Ausgangspunkte:

- IT-Systemtechniker mit HTL-Ausbildung
    
- Praktische Erfahrung in Serveradministration, Virtualisierung und 2nd-Level-Support
    
- Erfahrung mit Windows Server, Active Directory, Linux, VMware vSphere und ESXi
    
- Berufliche Stationen bei Frequentis und Octapharma
    
- Weiterbildung und praktische Vertiefung im DevOps-Bereich
    

Alle Angaben müssen mit Lebenslauf und Kompetenzprofil übereinstimmen. Unbestätigte oder übertriebene Kompetenzbehauptungen sind zu vermeiden.

## 4. Domain-Konzept

|Domain|Zweck|Status|
|---|---|---|
|`lukas.hoedelmoser.at`|Persönliches Portfolio|Primäre kanonische URL|
|`hoedelmoser.at`|Weiterleitung auf Lukas' Portfolio|Für den Start vorgesehen|
|`joseph.hoedelmoser.at`|Eigenständige Seite für Joseph|Später|
|Weitere Subdomains|Seiten weiterer Familienmitglieder|Zukunftsoption|

Die Root-Domain soll per HTTP-Weiterleitung (beispielsweise 301 oder 308) auf `https://lukas.hoedelmoser.at` zeigen. DNS allein führt keine HTTP-Weiterleitung aus.

**Canonical URL:** `https://lukas.hoedelmoser.at`

## 5. Informationsarchitektur und Seitenstruktur

Zunächst ist eine übersichtliche Single-Page-Website mit klarer Navigation vorgesehen.

### 5.1 Hero

- Name und prägnante berufliche Positionierung
    
- Kurzer Profiltext
    
- Primäre Aktion: Lebenslauf ansehen oder herunterladen
    
- Sekundäre Aktion: Kontakt aufnehmen oder Projekte ansehen
    
- Optional professionelles Profilfoto
    

Die wichtigsten Informationen sollen sofort erkennbar sein.

### 5.2 About / Profil

- Kurzes berufliches Profil
    
- Schwerpunkte und Arbeitsweise
    
- Berufliche Entwicklungsrichtung
    
- Keine unnötig privaten Angaben
    

### 5.3 Experience

- Berufliche Stationen in umgekehrt chronologischer Reihenfolge
    
- Unternehmen, Rolle und Zeitraum
    
- Aufgaben, Verantwortungsbereich und Technologien
    
- Konkrete Tätigkeiten und Ergebnisse statt allgemeiner Floskeln
    

Insbesondere relevante Erfahrungen bei Frequentis und Octapharma.

### 5.4 Skills

Kompetenzen nach Themen gruppieren:

- Operating Systems
    
- Infrastructure & Virtualization
    
- Networking
    
- Automation & Scripting
    
- Cloud & DevOps
    
- Development
    

Keine unbelegten oder scheinpräzisen Skill-Balken als Hauptdarstellung.

Stattdessen Kompetenzen mit konkreten Tätigkeiten und Projektbelegen verknüpfen. Kenntnisstände ehrlich unterscheiden:

- Berufserfahrung
    
- Praktische Anwendung
    
- Lern- und Vertiefungsbereich
    

### 5.5 Projects

Ausgewählte praktische Projekte als kompakte Case Studies. Nur tatsächlich umgesetzte oder klar als in Arbeit gekennzeichnete Projekte aufnehmen.

Ein Projektprofil enthält nach Möglichkeit:

- Ausgangslage und Ziel
    
- Eigener Beitrag und Verantwortungsbereich
    
- Architektur und Lösungsweg
    
- Eingesetzte Technologien
    
- Herausforderungen und getroffene Entscheidungen
    
- Ergebnis und Erkenntnisse
    
- Optional Screenshots, Diagramme, Repository oder Live-Demo
    

Mögliche Themen zur Prüfung:

- Self-hosted Infrastructure
    
- Docker- und Linux-Serverbetrieb
    
- CI/CD und GitHub Actions
    
- .NET / ASP.NET Core API oder Webanwendung
    
- Homelab und Virtualisierung
    

Diese Themen sind Vorschläge, keine automatisch als fertig vorausgesetzten Projekte.

### 5.6 Education

- HTL-Ausbildung
    
- Relevante Weiterbildungen
    
- Zertifikate, sofern vorhanden und belegbar
    

### 5.7 Contact

- Professionelle Kontaktmöglichkeit
    
- E-Mail-Adresse oder geeigneter Kontaktweg
    
- Links zu relevanten beruflichen Profilen, sofern vorhanden
    

### 5.8 Dokumente

- Aktueller Lebenslauf als PDF
    
- IT-Kompetenzprofil als PDF, sofern final
    
- Projektprofile als PDF, wenn sie einen echten Mehrwert bieten
    

Dokumente müssen aktuell sein und mit den Angaben auf der Website übereinstimmen.

## 6. Design und UX

Bisherige Designrichtung:

- Dark Design
    
- Anthrazit als primäre Hintergrundfarbe
    
- Technisches Blau als Akzentfarbe
    
- Schriftart Inter
    
- Responsive Design
    
- Zurückhaltendes, professionelles Erscheinungsbild
    
- Single-Page-Navigation
    
- Profilfoto optional
    

Gestaltungsprinzipien:

- Lesbarkeit und Informationshierarchie vor Dekoration
    
- Klare, aussagekräftige Überschriften
    
- Ausreichend Weißraum
    
- Konsistente Abstände, Farben und Komponenten
    
- Dezente Interaktionen, keine unnötigen Animationen
    
- Keine überladenen Dashboards oder Effekte
    
- Mobile Darstellung von Anfang an berücksichtigen
    

## 7. Qualitäts- und Best-Practice-Anforderungen

### 7.1 UX und Bewerbungsorientierung

- Berufliche Positionierung muss sofort verständlich sein.
    
- Lebenslauf, Projekte und Kontakt müssen schnell erreichbar sein.
    
- Relevante Inhalte stehen vor dekorativen Elementen.
    
- Navigation ist klar und vorhersehbar.
    
- Keine unnötigen Formulare oder Interaktionshürden.
    

### 7.2 Accessibility

**Ziel: WCAG 2.2 AA**, soweit für die Website anwendbar.

- Semantisches HTML und sinnvolle Überschriftenhierarchie
    
- Vollständige Tastaturbedienbarkeit
    
- Sichtbare Fokusindikatoren
    
- Ausreichende Farbkontraste
    
- Sinnvolle Alternativtexte für informative Bilder
    
- Labels für Formularelemente
    
- Informationen nicht ausschließlich über Farbe vermitteln
    
- Vergrößerung und Screenreader-Nutzung berücksichtigen
    

### 7.3 Performance

Zielwerte für gute Core Web Vitals am 75. Perzentil realer Seitenaufrufe:

|Metrik|Zielwert|
|---|---|
|LCP|≤ 2,5 Sekunden|
|INP|≤ 200 Millisekunden|
|CLS|≤ 0,1|

Umsetzung:

- Bilder passend dimensionieren und WebP/AVIF verwenden
    
- Bilder außerhalb des initial sichtbaren Bereichs verzögert laden
    
- Schriftarten effizient bereitstellen
    
- JavaScript und externe Abhängigkeiten minimieren
    
- Layoutverschiebungen vermeiden
    
- Performance auf Mobilgeräten testen
    

### 7.4 SEO und Link-Vorschau

- Individueller Seitentitel und Meta Description
    
- Korrekte Canonical URL
    
- Open-Graph-Metadaten
    
- Sitemap.xml
    
- robots.txt
    
- Semantische Überschriften
    
- Aussagekräftige Linktexte
    
- Strukturierte Daten (z. B. `Person` und gegebenenfalls `ProfilePage`) nur mit korrekten, sichtbaren und belegbaren Angaben
    

### 7.5 Security und Datenschutz

- HTTPS für alle öffentlichen Zugriffe
    
- Geeignete Security Headers
    
- Keine Secrets oder Zugangsdaten im Git-Repository
    
- Abhängigkeiten aktuell halten
    
- Externe Dienste und Tracker vermeiden, sofern nicht erforderlich
    
- Kontaktfunktion datenschutzfreundlich gestalten
    
- Server- und Anwendungslogs ohne unnötige personenbezogene Daten
    
- Fehlerseiten ohne interne Details oder Stacktraces
    
- Rechtliche Anforderungen wie Datenschutz- und Impressumspflichten vor Veröffentlichung prüfen
    

## 8. Technische Architektur

### 8.1 Bisherige technische Richtung

- .NET 10
    
- Blazor Web App
    
- Zunächst keine Datenbank
    
- Inhalte modular über Models und Data-Strukturen
    
- Git und GitHub
    
- Docker Compose für den späteren Betrieb
    
- Hetzner Linux-Server
    
- Nginx als Reverse Proxy
    
- HTTPS / TLS
    

### 8.2 Rendering-Modell – noch offen

Bisher war Blazor Web App mit Interactive Server vorgesehen.

Da die Website überwiegend Inhalte darstellt, soll vor dem Projektgerüst geprüft werden, ob **Static Server-Side Rendering (SSR)** die passendere und einfachere Wahl ist.

Grundsätze:

- So wenig clientseitige bzw. dauerhafte Interaktivität wie möglich
    
- Interaktive Komponenten nur dort einsetzen, wo sie konkreten Nutzen bieten
    
- Keine Architekturkomplexität ohne funktionale Anforderung
    

Die endgültige Wahl zwischen Static SSR und Interactive