# Media Bar 3.0.0.10 für Jellyfin 12.2

In den Plugin-Einstellungen unter **Darstellung und Inhalte** Halloween oder Weihnachten wählen, nach einem Filmtitel suchen und die gewünschten Filme hinzufügen. Jede Saison hat ihre eigene Liste. Eine leere Liste aktiviert die bisherigen Genre- und Schlagwortregeln. Titelanzahl, Bibliotheksfilter, Benutzerrechte und Saisonzeitraum gelten weiterhin.

Der Folienwechsel berücksichtigt verspätete Trailer-Ereignisse und pausierte Tabs. Vorschauvideos und Navigationspunkte verwenden DOM-Methoden, die auch ältere Web-Engines unterstützen. In den Client-Einstellungen lassen sich YouTube-Traileruntertitel ausschalten. Standardmäßig bleiben sie zugelassen.

Zum Testen den [Test-Katalog](https://github.com/S3NTIN3LOne/jellyfin-plugins/releases/download/v3.0.0.10-jellyfin-12.2/manifest.json) als Plugin-Repository hinzufügen, Media Bar 3.0.0.10 installieren, Jellyfin neu starten und den Client neu laden. Die Asset-Version sollte auf `embedded` stehen. File Transformation bleibt auf Version 3.0.0.1.

Build und automatisierte Auswahl-, Browser- und Saisonkalendertests erfolgreich. Die Prüfung auf einem laufenden Jellyfin-Server und echter webOS-Hardware steht aus.
