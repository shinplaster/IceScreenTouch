# IceScreen Touch verwenden

[English](USER-GUIDE.md) | [日本語](USER-GUIDE.ja.md) | [Español](USER-GUIDE.es.md) | [한국어](USER-GUIDE.ko.md)

*Diese Anleitung wurde von einer KI aus dem Englischen übersetzt und kann Fehler enthalten. Wenn etwas unklar ist, richten Sie sich bitte nach der [englischen Anleitung](USER-GUIDE.md). Bitte melden Sie Fehler in einem [GitHub-Issue](https://github.com/shinplaster/IceScreenTouch/issues). Issues sind öffentlich; geben Sie dort deshalb keine persönlichen Daten an.*

Mit IceScreen Touch steuern Sie ein iPhone über seinen gespiegelten Bildschirm auf einem Windows-PC, mit Maus und Tastatur. Der PC gibt sich als Bluetooth-Eingabegerät für Berührungen und als Bluetooth-Tastatur aus: Klicken und Ziehen auf dem gespiegelten Bildschirm kommen auf dem iPhone als Berührungen an, und was Sie tippen, kommt dort als Tastatureingabe an.

**IceScreen Touch empfängt das Bild nicht selbst.** Um den Bildschirm des iPhone auf dem PC anzuzeigen, brauchen Sie einen separaten AirPlay-Empfänger (siehe [Einen AirPlay-Empfänger installieren](#installing-an-airplay-receiver)). IceScreen Touch folgt dem Fenster dieses Programms.

## Was Sie brauchen

| Was | Voraussetzung |
|---|---|
| PC | Windows 10 (Version 2004 oder neuer) oder Windows 11, 64 Bit |
| Bluetooth | Ein Adapter, der als BLE-Peripheriegerät (in der Rolle des Zubehörs) arbeiten kann. Sie können Ihren Adapter vor dem Kauf prüfen (siehe [Bluetooth Ihres PCs prüfen](#checking-your-pcs-bluetooth)) |
| iPhone / iPad | Getestet mit einem iPhone (iOS 26) und einem iPad Air (iPadOS 18). Verbinden Sie es mit demselben Netzwerk (WLAN) wie den PC |
| AirPlay-Empfänger | Ein Programm, das AirPlay empfängt und auf dem PC anzeigt. Getestet: 5KPlayer, AirServer, LonelyScreen, Reflector 4 und UxPlay (wie Sie sie bekommen: [Einen AirPlay-Empfänger installieren](#installing-an-airplay-receiver)). Einem anderen Empfänger kann IceScreen Touch über seinen Prozessnamen folgen, das ist aber noch nicht getestet und wird noch nicht unterstützt. Lassen Sie immer nur einen Empfänger laufen: Laufen mehrere, kann ein Eintrag in der Liste des iPhone fehlen oder das iPhone bei einem anderen Empfänger landen |

Sonst müssen Sie nichts installieren, auch kein .NET.

<a id="checking-your-pcs-bluetooth"></a>
### Bluetooth Ihres PCs prüfen

Prüfen Sie an den folgenden zwei Stellen, ob das vorhandene Bluetooth Ihres PCs geeignet ist, bevor Sie IceScreen Touch kaufen oder sich einen anderen Bluetooth-Adapter zulegen:

- **Im Tab „Status“ von IceScreen Touch** (er zeigt in der Testversion dasselbe): Wenn Schritt 1 „Bluetooth-Adapter“ der Einrichtung einen grünen Punkt hat und dort „Bereit (kann als BLE-Peripheriegerät arbeiten)“ steht, ist der Adapter geeignet. Wenn der Punkt rot ist und dort „Das Bluetooth dieses PCs kann nicht als BLE-Peripheriegerät (in der Rolle des Zubehörs) arbeiten“ steht, funktioniert IceScreen Touch mit Ihrem jetzigen Bluetooth nicht. Auch wenn der Punkt grün ist: Koppeln Sie vor dem Kauf in der Testversion das iPhone und probieren Sie Berührungen aus.
- **Im Geräte-Manager von Windows** (dort können Sie nachsehen, bevor Sie IceScreen Touch installieren): Öffnen Sie unter „Bluetooth“ die Eigenschaften des Bluetooth-Adapters Ihres PCs. Wählen Sie auf der Registerkarte „Details“ in der Liste „Eigenschaft“ den Eintrag, der auf Englisch „Bluetooth radio supports Low Energy Peripheral Role“ heißt (Unterstützung der Peripheriegeräte-Rolle bei Bluetooth Low Energy). Wenn der Adapter geeignet ist, ist der Wert `<true>` (so zeigt es Windows 11 an). Wenn Sie diese Eigenschaft nicht finden, prüfen Sie es stattdessen im Tab **Status**.

Kopplung und Berührungen wurden nur mit dem eingebauten Intel-Bluetooth eines Windows-11-PCs getestet. **Für keinen im Handel erhältlichen USB-Adapter ist bestätigt, dass er funktioniert.** Eine Versionsangabe wie „Bluetooth 5.0“ allein sagt nicht, ob ein Adapter als Peripheriegerät arbeiten kann.

IceScreen Touch verwendet den Standard-Bluetooth-Adapter von Windows; einen anderen können Sie in den Einstellungen nicht auswählen. Um einen USB-Adapter auszuprobieren, deaktivieren Sie das eingebaute Bluetooth im Geräte-Manager, stecken Sie den USB-Adapter ein und klicken Sie dann im Tab **Status** auf **Neu starten**, um Schritt 1 noch einmal zu prüfen. Eine Maus oder Tastatur, die über das eingebaute Bluetooth verbunden ist, funktioniert dann nicht mehr. Halten Sie deshalb vorher andere bereit (zum Beispiel mit Kabel). Wenn der USB-Adapter nicht funktioniert, ziehen Sie ihn ab und aktivieren Sie das eingebaute Bluetooth wieder.

## Installation

Installieren Sie IceScreen Touch aus dem Microsoft Store. Die Store-Version ist signiert und aktualisiert sich selbst.

Die Store-Version können Sie 7 Tage lang kostenlos testen. So können Sie vor dem Kauf prüfen, ob sie mit dem Bluetooth Ihres PCs funktioniert. In dieser Zeit können Sie auch AirPlay-Empfänger ausprobieren und den auswählen, den Sie mit IceScreen Touch verwenden möchten (siehe [Einen AirPlay-Empfänger installieren](#installing-an-airplay-receiver)). IceScreen Touch ist im Store eine kostenpflichtige App (den Preis zeigt die Store-Seite).

- **Während des Testzeitraums**: Oben im Tab **Status** steht, wie viel Zeit noch bleibt, zum Beispiel „Testversion: noch 6 Tage (bis 16. Nov., 21:24)“, mit der Schaltfläche **Kaufen**. Der Tab **Info** zeigt „Lizenz: Testversion (bis …)“.
- **Wenn der Testzeitraum endet**: IceScreen Touch beendet die Verbindung, und der Tab **Status** zeigt „Die Testversion ist abgelaufen“ mit der Schaltfläche **Kaufen**.
- **Kaufen**: Klicken Sie auf **Kaufen**. Der Kauf läuft in einem Fenster des Microsoft Store ab. Danach funktioniert IceScreen Touch sofort wieder, ohne Neustart, und der Tab **Info** zeigt „Lizenz: Gekauft“.

Sie können IceScreen Touch auch selbst aus dem Quellcode erstellen (siehe die README des GitHub-Repositorys). Ein selbst erstelltes Programm ist eine einzelne Datei, `IceScreenTouch.exe`, ohne Codesignatur:

- Beim ersten Öffnen zeigt Windows möglicherweise „Der Computer wurde durch Windows geschützt“ an. Klicken Sie auf „Weitere Informationen“ und dann auf „Trotzdem ausführen“.
- Auf einem Windows-11-PC, auf dem **Smart App Control eingeschaltet** ist, können unsignierte Programme nicht starten (siehe Windows-Sicherheit > App- & Browsersteuerung > Smart App Control).
- Auf einem Firmen-PC können Richtlinien des Administrators es blockieren.

Ein selbst erstelltes Programm hat keine Lizenzprüfung und keinen Testzeitraum (sein Tab **Info** zeigt „Lizenz: Selbst erstellt (keine Lizenzprüfung)“).

<a id="installing-an-airplay-receiver"></a>
## Einen AirPlay-Empfänger installieren

IceScreen Touch empfängt das Bild nicht. Ein separates Programm, ein AirPlay-Empfänger, zeigt den Bildschirm des iPhone auf dem PC, und IceScreen Touch folgt dessen Fenster. Installieren Sie einen Empfänger, bevor Sie mit den Schritten der Einrichtung unten beginnen.

**Zu dieser Liste**

- IceScreen Touch steht in keinerlei Beziehung zu den Entwicklern dieser Programme. Es erhält von ihnen keine Vermittlungsprovisionen und keine anderen Zahlungen.
- Die Programme sind nach Namen sortiert. Die Reihenfolge ist keine Rangfolge.
- Die Links führen nur zu den offiziellen Websites der Entwickler. Preise und Bedingungen sind die, die im November 2026 auf den offiziellen Websites standen. Sie können sich ändern. Sehen Sie deshalb auf der offiziellen Website nach, bevor Sie etwas herunterladen oder kaufen.
- Jedes Programm ist ein eigenes Produkt mit eigener Lizenz, eigenen Bedingungen und eigenem Support. Die Namen sind Marken ihrer Inhaber.
- Getestet wurden sie unter Windows 11 mit einem iPhone 15 Pro. Andere Kombinationen wurden nicht getestet.

**Was für alle gilt**

- Lassen Sie immer **nur einen** Empfänger laufen. Mehrere gleichzeitig laufende Empfänger können sich gegenseitig stören, und es ist nicht garantiert, dass es dann funktioniert. In einem Test, bei dem UxPlay zusammen mit LonelyScreen und Reflector 4 lief, standen in der Liste „Bildschirmsynchronisierung“ des iPhone nur „LonelyScreen“ und der Name des PCs; der Name von UxPlay fehlte, bis die beiden anderen geschlossen wurden.
- iPhone und PC müssen im selben Netzwerk sein.
- Jeder Empfänger hat in der Liste des iPhone (Kontrollzentrum > Bildschirmsynchronisierung) einen eigenen Eintrag. Der Name steht unten im jeweiligen Abschnitt.
- In IceScreen Touch zeigt der Tab **Status** unter „AirPlay-Empfänger auf diesem PC“ die Empfänger dieses PCs: die in ihren üblichen Ordnern installierten und die, die gerade laufen. Klicken Sie auf **Starten**, um einen zu starten, und dann auf **Verwenden**, damit IceScreen Touch ihm folgt (IceScreen Touch startet dabei seine Sitzung neu). Die Liste aktualisiert sich von selbst; Sie können auch auf **Erneut suchen** klicken. Ein Empfänger, der in einem anderen Ordner installiert ist, erscheint nur, solange er läuft. **Anleitung für Empfänger** unter der Liste öffnet dieses Kapitel auf GitHub in der Sprache, in der IceScreen Touch angezeigt wird.
- Dem AirServer aus dem Microsoft Store kann IceScreen Touch erst ab Version **0.2.0** folgen. Ab 0.2.0 stehen auch 5KPlayer und Reflector 4 in der Liste der Empfänger, und Ziehen auf dem Bild verschiebt deren Fenster nicht mehr.

**Auf einen Blick**

Der Name jedes Empfängers ist ein Link zur offiziellen Website des Entwicklers.

| Empfänger | Entwickler | Kosten (offizielle Website, November 2026) | Testversion | Getestete Version | Installation | Hinweise |
|---|---|---|---|---|---|---|
| [5KPlayer](https://www.5kplayer.com/) | DearMob / Digiarty | Kostenlos | Entfällt (kostenlos) | 6.11 | Installationsprogramm von der offiziellen Website | Zeigt beim Start ein Fenster zur kostenlosen Registrierung; die Spiegelung funktionierte auch ohne Registrierung (das Fenster wurde geschlossen) |
| [AirServer](https://www.airserver.com/) | App Dynamic | 19,99 US-Dollar pro PC ([Lizenz für Privatkunden](https://airserver.com/Buy/Consumer)) | Die Ausgabe aus dem Microsoft Store zeigt beim ersten Start „Your AirServer trial will expire in 31 days“ und die Schaltfläche „Continue Trial“ | Ausgabe aus dem Microsoft Store: 2025.2.20<br>Ausgabe mit Installationsprogramm (AirServer Universal): 5.7.2 | Ausgabe aus dem Microsoft Store oder Ausgabe mit Installationsprogramm über winget | Zwei Ausgaben (Store und Installationsprogramm); IceScreen Touch zeigt sie als einen Eintrag „AirServer“ |
| [LonelyScreen](https://www.lonelyscreen.com/) | IMTIGER Technologies | 19,95 US-Dollar pro Jahr (Personal Use, ein Jahresabonnement) | Eine kostenlose Testversion gibt es auf der [Downloadseite](https://www.lonelyscreen.com/download.html) | 1.2.16 | Kleines Downloadprogramm von der offiziellen Website | Beim ersten Start erscheint eine Abfrage der Firewall |
| [Reflector 4](https://www.airsquirrels.com/reflector) | Squirrels | Auf der offiziellen Produktseite nicht angegeben | 7 Tage, bis zum Kauf mit dem Wasserzeichen „TRIAL MODE“ über dem Bild ([Seite zur Testversion](https://www.airsquirrels.com/reflector/try)) | 4.1.3 | Installationsprogramm von der offiziellen Website oder winget | Schalten Sie einmal „Show Frame“ aus (siehe unten) |
| [UxPlay](https://github.com/FDH2/UxPlay) | Das UxPlay-Projekt | Kostenlos (Open Source, GPLv3) | Entfällt | Der Quellcode bei Commit `b1be2bd` (UxPlay 1.74) | Selbst aus dem Quellcode erstellen | Für alle, die es selbst erstellen können |

### 5KPlayer

1. Öffnen Sie die Downloadseite für Windows, <https://www.5kplayer.com/5kplayer-download-windows.htm>, und laden Sie das Installationsprogramm herunter (`5kplayer-64bit.exe`, signiert von Digiarty Software, Inc.). Führen Sie es aus.
2. Beim ersten Start zeigt 5KPlayer ein Fenster zur kostenlosen Registrierung, das nach Land, Name und E-Mail-Adresse fragt. Die Spiegelung funktionierte auch ohne Registrierung: Das Fenster wurde geschlossen.
3. Auf dem iPhone heißt der Eintrag unter „Bildschirmsynchronisierung“ „5KPlayer-“, gefolgt vom Namen des PCs.
4. In IceScreen Touch erscheint „5KPlayer“ in der Liste im Tab **Status**. **Starten** startet 5KPlayer. Das Bild wird von einem separaten Programm angezeigt, `Airplay.exe`, das von 5KPlayer gestartet wird (wenn Sie 5KPlayer schließen, wird es auch beendet). Das Spiegelungsfenster öffnet sich, wenn Sie die Spiegelung starten, und schließt sich, wenn sie endet. Klicken Sie auf **Verwenden**.
5. Das Spiegelungsfenster hat keine Titelleiste. Solange IceScreen Touch steuert, verschiebt Ziehen auf dem Bild das Fenster nicht: IceScreen Touch sendet das Ziehen an das iPhone, sodass Streichen funktioniert. Wenn Sie das Fenster verschieben möchten, halten Sie **Alt** gedrückt und ziehen Sie.

### AirServer

1. Installieren Sie eine der beiden Ausgaben. Beide wurden getestet.
   - **Ausgabe aus dem Microsoft Store**: Suchen Sie nach „AirServer Windows Desktop Edition“ (Produkt-ID im Store: 9NBLGGH52639). Die offizielle Downloadseite, <https://www.airserver.com/download>, leitet Nutzer von Windows 10 zum Microsoft Store weiter. Für diese Ausgabe brauchen Sie IceScreen Touch 0.2.0 oder neuer.
   - **Ausgabe mit Installationsprogramm** (AirServer Universal): Installieren Sie sie mit `winget install --id AppDynamic.AirServer -e`.
2. Beim ersten Start zeigt die Ausgabe aus dem Microsoft Store ein Fenster zur Testversion mit der Schaltfläche „Continue Trial“. Klicken Sie darauf, um AirServer auszuprobieren.
3. Auf dem iPhone ist der Eintrag unter „Bildschirmsynchronisierung“ der Name des PCs.
4. In IceScreen Touch erscheinen beide Ausgaben als eine Zeile, „AirServer“. Klicken Sie auf **Verwenden**.

### LonelyScreen

1. Laden Sie `lonelyscreen-win-installer.exe` (ein kleines Downloadprogramm) von der [Downloadseite](https://www.lonelyscreen.com/download.html) herunter und führen Sie es aus. LonelyScreen wird in `C:\Program Files (x86)\LonelyScreen` installiert.
2. Beim ersten Start fragt die Firewall von Windows, ob Sie den Zugriff zulassen möchten. Lassen Sie ihn zu.
3. Auf dem iPhone heißt der Eintrag unter „Bildschirmsynchronisierung“ „LonelyScreen“.
4. In IceScreen Touch erscheint „LonelyScreen“ in der Liste im Tab **Status**. Klicken Sie auf **Starten** und dann auf **Verwenden**.
5. Zwei Fälle bei LonelyScreen stehen unter [Fehlerbehebung](#troubleshooting): das Flackern und die Meldung, dass es von der Firewall blockiert wird.

<a id="reflector-4"></a>
### Reflector 4

1. Laden Sie die Testversion von der [Seite zur Testversion](https://www.airsquirrels.com/reflector/try) herunter und führen Sie das Installationsprogramm aus. Sie können sie auch mit `winget install --id Squirrels.Reflector.4 -e` installieren.
2. Das Installationsprogramm erstellt seine eigene Firewallregel. Beim ersten Start erschien keine Abfrage.
3. Auf dem iPhone ist der Eintrag unter „Bildschirmsynchronisierung“ der Name des PCs.
4. In IceScreen Touch erscheint „Reflector 4“ in der Liste im Tab **Status**. Klicken Sie auf **Starten** und dann auf **Verwenden**. Das Spiegelungsfenster öffnet sich separat (sein Titel ist „Reflector 4 - “, gefolgt vom Namen des Geräts) und schließt sich, wenn die Spiegelung endet.
5. **Schalten Sie einmal den Geräterahmen aus.** Reflector 4 zeichnet standardmäßig einen Rahmen um das Bild. Solange der Rahmen angezeigt wird, hält IceScreen Touch ihn für einen Teil des Bildes, und Berührungen können neben der Stelle landen, auf die Sie klicken. Öffnen Sie während der Spiegelung die Einstellungen über das Zahnradsymbol in der Leiste unter dem Spiegelungsfenster (oder über das Aufklappmenü in der Zeile des Geräts im kleinen Fenster von Reflector), wählen Sie „Frame“ und entfernen Sie das Häkchen bei „Show Frame“. Die Einstellung wird gespeichert.
6. Reflector 4 verschiebt sein Spiegelungsfenster, wenn darauf gezogen wird. IceScreen Touch (0.2.0 oder neuer) gibt das Ziehen auf dem Bild nicht an Reflector 4 weiter, sondern sendet es an das iPhone. So bleibt das Fenster stehen, und Streichen funktioniert. Wenn Sie das Fenster verschieben möchten, halten Sie **Alt** gedrückt und ziehen Sie.

### UxPlay (für alle, die es selbst erstellen können)

1. Sie erstellen UxPlay selbst aus dem Quellcode. Die Schritte stehen in [Building UxPlay on Windows](BUILD-UXPLAY.md) (Englisch).
2. Beim ersten Start zeigt Windows eine Abfrage der Firewall für `uxplay.exe`. Lassen Sie den Zugriff zu. Sonst erstellt Windows eine Regel, die ihn blockiert, und das iPhone kann sich nicht verbinden.
3. Auf dem iPhone ist der Eintrag unter „Bildschirmsynchronisierung“ der **AirPlay-Name**, der im Tab **Einstellungen** von IceScreen Touch steht (standardmäßig „IceScreen Touch“).
4. IceScreen Touch kann UxPlay selbst starten: Wählen Sie im Tab **Einstellungen** „UxPlay starten“ und geben Sie den Speicherort von `uxplay.exe` an (Einzelheiten in der Anleitung zum Erstellen). Die Decoder-Optionen für eine geringe Verzögerung fügt es dann selbst hinzu.

## Erste Einrichtung

1. Installieren Sie einen AirPlay-Empfänger und starten Sie ihn (siehe [Einen AirPlay-Empfänger installieren](#installing-an-airplay-receiver)). Lassen Sie nur einen laufen.
2. Starten Sie IceScreen Touch. Der Tab **Status** zeigt oben den Zustand (zum Beispiel „Bereit“ oder „Warten auf das iPhone“), den nächsten Schritt und die nummerierten Schritte der **Einrichtung**. Gehen Sie die Schritte von oben nach unten durch, bis jeder einen grünen Punkt hat. Die auf diesem PC gefundenen AirPlay-Empfänger stehen unter „AirPlay-Empfänger auf diesem PC“ (der Bereich öffnet sich von selbst, wenn beim Empfänger etwas zu tun ist). Klicken Sie bei dem, den Sie installiert haben, auf **Verwenden**.
3. **Bluetooth**: Öffnen Sie auf dem iPhone Einstellungen > Bluetooth und wählen Sie den Namen dieses PCs. Bestätigen Sie beim ersten Mal die Kopplung. Danach verbindet sich das iPhone von selbst. Der Name dieses PCs kann in der Liste zweimal stehen. Wenn Sie nur einen Eintrag koppeln, kommen keine Berührungen an. Wählen und koppeln Sie deshalb beide.
4. **Zoom**: Schalten Sie auf dem iPhone Einstellungen > Bedienungshilfen > Zoom ein (vergrößern müssen Sie nichts). **Ohne Zoom kommen keine Berührungen an.**
5. **Bildschirmsynchronisierung**: Öffnen Sie auf dem iPhone das Kontrollzentrum, tippen Sie auf „Bildschirmsynchronisierung“ und wählen Sie den Eintrag des Empfängers (den Namen finden Sie weiter oben im Abschnitt des Empfängers).
6. Klicken Sie auf den gespiegelten Bildschirm. Wenn das iPhone reagiert, sind Sie fertig.

Wenn keine Berührungen ankommen, prüfen Sie es im Tab **Test** mit **Berührungen testen** (beim Schritt „Zoom“ gibt es eine Schaltfläche, die Sie dorthin bringt). Klicken Sie zuerst auf die Schaltfläche und öffnen Sie dann die angezeigte URL in Safari auf dem iPhone.

**Die Form des Bildschirms** (iPhone, iPhone mit Home-Taste, iPad) teilt das Gerät über Bluetooth mit: „Bildschirm des gespiegelten Geräts“ im Tab **Einstellungen** steht standardmäßig auf „Automatisch“. Bei Empfängern, die die Bildgröße nicht melden, zum Beispiel AirServer und LonelyScreen, sucht IceScreen Touch nach einem Bild mit dieser Form. Wenn Berührungen bei einem Modell, das IceScreen Touch nicht kennt, an der falschen Stelle landen, wählen Sie die Form dort selbst aus.

**Wenn mehrere Geräte verbunden sind** (zum Beispiel ein iPhone und ein iPad), gehen Berührungen und Tasten nur an eines davon: an das Gerät, das im Spiegelungsfenster zu sehen ist, oder, wenn IceScreen Touch das nicht erkennen kann, an das zuletzt verbundene. „Eingabe an“ im Tab **Status** zeigt, welches es ist und warum. Dort können Sie auch selbst ein Gerät wählen (mit „Automatisch“ machen Sie das rückgängig). Das Gerät im Spiegelungsfenster wird an seinem Namen erkannt. Ein Name ganz ohne lateinische Buchstaben und Ziffern (zum Beispiel nur auf Japanisch) wird nur erkannt, wenn IceScreen Touch UxPlay selbst startet.

## Bedienung

| Maus oder Taste | Auf dem iPhone |
|---|---|
| Linksklick, Ziehen mit der linken Maustaste | Tippen, Streichen (ein Finger) |
| Strg + Ziehen mit der linken Maustaste | Auf-/Zusammenziehen (der zweite Finger bewegt sich spiegelbildlich zum ersten um die Bildschirmmitte) |
| Alt + Klicken oder Ziehen | Geht an den Empfänger und nicht an das iPhone (zum Beispiel, um sein Fenster zu verschieben). Funktioniert mit jedem Empfänger (IceScreen Touch 0.2.0 oder neuer) |
| Rechtsklick | Langes Drücken (Sie können danach weiterziehen) |
| Mausrad | Scrollen (mit Umschalt seitwärts) |
| Taste Pos1 | Home (sendet das Signal der Home-Taste) |
| Strg + R | Drücken Sie diese Tasten, wenn Sie das Gerät gedreht haben und Berührungen auf der gegenüberliegenden Seite landen (90° ⇄ 270° im Querformat, 0° ⇄ 180° im Hochformat) |
| Andere Tasten | Eingabe auf dem iPhone (nächster Abschnitt) |

Die Tasten wirken nur, solange das Spiegelungsfenster im Vordergrund ist. Wenn das iPhone quer liegt, kann IceScreen Touch nicht erkennen, in welche der beiden Richtungen es gedreht ist. Wenn Berührungen auf der gegenüberliegenden Seite landen, drücken Sie Strg + R (oder klicken Sie im Tab **Status** auf „Drehung umschalten“). Berührungen landen auch auf der gegenüberliegenden Seite, wenn ein iPad im Hochformat auf dem Kopf steht: Im Hochformat schaltet Strg + R 0° ⇄ 180° um (180° wird nicht gespeichert; beim nächsten Start der Sitzung gilt wieder 0°).

Reflector 4 und 5KPlayer verschieben ihr Fenster, wenn Sie auf dem Bild ziehen. IceScreen Touch behält dieses Ziehen für das iPhone. Um das Fenster dieser Empfänger zu verschieben, halten Sie deshalb Alt gedrückt und ziehen Sie.

## Tastatureingabe

Solange das Spiegelungsfenster im Vordergrund ist, kommen die Tasten, die Sie am PC drücken, auf dem iPhone an (es sieht eine Bluetooth-Tastatur). Klicken Sie zuerst auf ein Eingabefeld auf dem iPhone. Die Bildschirmtastatur bleibt sichtbar, Sie können also weiterhin auch mit dem Finger tippen.

| Taste am PC | Auf dem iPhone |
|---|---|
| Buchstaben, Ziffern, Symbole, Eingabetaste, Rücktaste, Tabulatortaste, Esc, Pfeiltasten, Entf | Dasselbe |
| Strg + Taste | ⌘ + Taste (Strg+A wählt alles aus, Strg+C / Strg+V kopieren und setzen ein, Strg+Z macht den letzten Schritt rückgängig) |
| Strg + Leertaste, Zenkaku/Hankaku | Eingabequelle wechseln (zum Beispiel Englisch ⇄ Japanisch; für Koreanisch siehe unten) |
| AltGr + Taste oder eine Akzenttaste (´, ^ und so weiter) und danach ein Buchstabe | Das Zeichen, das Sie so am PC tippen, zum Beispiel @, € oder é, wenn das unter „Tastaturlayout auf dem Gerät“ gewählte Layout es hat (IceScreen Touch 0.6.0 oder neuer; siehe [Tastaturlayout auf dem Gerät](#keyboard-layout-on-the-device)) |
| Alles andere mit Alt oder der Windows-Taste, F1–F12, Lautstärke- und Medientasten | Wird nicht gesendet: Windows behält sie (Alt+Tab und so weiter) |

- **Japanisch**: Fügen Sie auf dem iPhone unter Einstellungen > Allgemein > Tastatur > Tastaturen die Tastatur „**Japanisch – Romaji**“ hinzu (mit „Japanisch – Kana“ allein erscheinen beim Tippen auf einer Hardwaretastatur lateinische Buchstaben). Wechseln Sie mit Strg+Leertaste zu ihr, tippen Sie in Romaji, drücken Sie die Leertaste zum Umwandeln und die Eingabetaste zum Bestätigen. Das Umwandeln übernimmt das iPhone. Strg+Leertaste geht die hinzugefügten Tastaturen der Reihe nach durch. Drücken Sie Strg+Leertaste noch einmal, wenn Sie nicht bei Japanisch gelandet sind.
- **Koreanisch**: Fügen Sie auf dem iPhone unter Einstellungen > Allgemein > Tastatur > Tastaturen eine koreanische Tastatur hinzu. Halten Sie auf der Bildschirmtastatur die Taste mit dem Globus gedrückt und wählen Sie Koreanisch. Das iPhone setzt das Getippte zu Hangul zusammen (getestet mit einem englischen Tastaturlayout am PC). **Auch zum Wechseln zwischen Hangul und lateinischen Buchstaben verwenden Sie die Taste mit dem Globus** und wählen Koreanisch oder Englisch. Wenn danach noch Zeichen der vorherigen Sprache erscheinen, beenden Sie die App, die Sie verwenden, und öffnen Sie sie wieder (wie das geht, steht in Schritt 3 von [Tastaturlayout auf dem Gerät](#keyboard-layout-on-the-device)). Verwenden Sie dafür nicht Strg+Leertaste: Danach erscheinen die Buchstaben einzeln (ㅇㅏㄴㄴㅕㅇ). Wenn das passiert ist, drücken Sie Strg+Leertaste noch einmal, um es rückgängig zu machen.
- **Symbole**: Es erscheint das Symbol, das Sie am PC tippen, egal ob die Tastatur des PCs ein US- oder ein JIS-Layout hat. Wenn auf dem iPhone Koreanisch ausgewählt ist, wird aus `` ` `` allerdings ₩. Wenn auf dem iPhone die deutsche oder eine spanische Tastatur ausgewählt ist, wählen Sie zuerst in IceScreen Touch dieses Layout (0.6.0 oder neuer; siehe [Tastaturlayout auf dem Gerät](#keyboard-layout-on-the-device)).
- **Tastatursteuerung auf einem iPad**: Solange sie eingeschaltet ist, bewirken die Leertaste und die Pfeiltasten nichts (das iPad verwendet sie selbst). Schalten Sie sie unter Einstellungen > Bedienungshilfen > Tastaturen & Texteingabe (in iPadOS 18: „Tastatur“) aus.
- **Tippen in anderen Programmen**: Tasten werden nur gesendet, solange das Spiegelungsfenster im Vordergrund ist. Wenn sie auf dem PC bleiben sollen, schalten Sie im Tab **Einstellungen** „Im Spiegelungsfenster gedrückte Tasten an das Gerät senden“ aus (Pos1 und Strg+R funktionieren weiterhin).

<a id="keyboard-layout-on-the-device"></a>
### Tastaturlayout auf dem Gerät

Diese Einstellung gibt es in IceScreen Touch 0.6.0 oder neuer. Wenn Sie auf dem iPhone nur englische, japanische oder koreanische Tastaturen verwenden und die Symbole richtig erscheinen, lassen Sie sie auf US, der Standardeinstellung.

Das iPhone liest die Tasten des PCs mit dem Layout der Tastatursprache, die auf dem iPhone ausgewählt ist. IceScreen Touch muss dieses Layout deshalb kennen. Wenn beide nicht übereinstimmen, erscheinen Symbole und einige Buchstaben als andere Zeichen. Zum Beispiel sind y und z vertauscht, wenn die Einstellung auf US steht und auf dem iPhone die deutsche Tastatur ausgewählt ist. Bei einem iPad ist es genauso.

| Tastatursprache auf dem iPhone | „Tastaturlayout auf dem Gerät“ |
|---|---|
| Englisch, Japanisch, Koreanisch | US (Englisch, Japanisch, Koreanisch) |
| Deutsch | Deutsch |
| Spanisch (Spanien) | Spanisch (Spanien) |
| Spanisch (Mexiko) | Spanisch (Mexiko). `<` und `>` können Sie nicht tippen: Dieses Layout hat keine Taste dafür |

Andere Tastaturen, zum Beispiel Englisch (Großbritannien) oder das Spanisch anderer Länder Lateinamerikas, wurden nicht getestet.

1. Halten Sie auf dem iPhone auf der Bildschirmtastatur die Taste mit dem Globus gedrückt und wählen Sie die Sprache. Wenn sie nicht in der Liste steht, fügen Sie sie zuerst unter Einstellungen > Allgemein > Tastatur > Tastaturen hinzu.
2. Wählen Sie im Tab **Einstellungen** von IceScreen Touch unter „Tastaturlayout auf dem Gerät“ das Layout und klicken Sie auf „Speichern und übernehmen“.
3. Wenn noch Zeichen der vorherigen Sprache erscheinen, beenden Sie die App, die Sie auf dem iPhone verwenden, und öffnen Sie sie wieder: Öffnen Sie den App-Umschalter, streichen Sie die App nach oben und starten Sie sie neu. In Safari war das manchmal nötig. In der App „Notizen“ auf einem iPhone klappte der Wechsel von Englisch zu Koreanisch ohne diesen Schritt. Andere Apps wurden nicht getestet.

Die Einstellung ändert sich nicht von selbst. Wählen Sie das Layout neu, wenn Sie auf dem iPhone eine andere Tastatursprache auswählen oder ein anderes Gerät mit einer anderen Sprache steuern. Ein Zeichen, das das gewählte Layout nicht hat, können Sie nicht tippen. Bei US bewirkt zum Beispiel die Taste ä auf dem iPhone nichts, und wenn Sie nach ´ ein e tippen, erscheint nur e. Ob beide übereinstimmen, prüfen Sie mit **Tastatureingabe testen** im [Tab „Test“](#the-test-tab).

<a id="the-test-tab"></a>
## Der Tab „Test“

Mit einer Testseite, die in Safari auf dem iPhone geöffnet ist, kann IceScreen Touch Folgendes messen. **Klicken Sie zuerst auf die Schaltfläche**: Die Seite lässt sich nur von diesem Moment an bis zum Ende der Messung öffnen. Bis die Seite geöffnet ist, wird ein **QR-Code** mit ihrer Adresse angezeigt: Richten Sie die Kamera des iPhone darauf und tippen Sie auf den Link, der erscheint, um die Seite in Safari zu öffnen (ganz ohne Tippen der Adresse). Damit das iPhone die Seite erreicht, muss der Port der Seite (TCP 8000) zugelassen sein. Die Store-Version erledigt das bei der Installation. Bei einem selbst erstellten Programm klicken Sie einmal auf „Firewall einrichten (Administrator)“: Das lässt den Zugriff auf den Port nur aus demselben Netzwerk zu (Windows fragt nach der Erlaubnis).

- **Berührungen testen**: ob Tippen an 9 Stellen, ein Streichen und ein Auf-/Zusammenziehen 1:1 auf dem Bildschirm des iPhone landen.
- **Scrollen messen**: wie weit und wie gleichmäßig das Mausrad scrollt.
- **Verzögerung messen**: die Zeit vom Drücken bis zur Reaktion auf dem PC-Bildschirm, aufgeteilt in den Anteil der Berührung und den des Bildes. Verdecken Sie das Spiegelungsfenster während der Messung nicht.
- **Tastatureingabe testen**: ob Buchstaben, Ziffern, Symbole, Eingabetaste, Pfeiltasten, Rücktaste und ⌘A / ⌘C / ⌘V, die in das Feld der Seite getippt werden, richtig ankommen. Wählen Sie zuerst auf dem iPhone die Tastatursprache, in der Sie tippen, und stellen Sie in 0.6.0 oder neuer das [Tastaturlayout auf dem Gerät](#keyboard-layout-on-the-device) passend ein. Bei US wählen Sie für den Test Englisch, nicht Japanisch oder Koreanisch (in 0.5.1 und älter immer Englisch). Wenn Sie zu oder von einer deutschen, spanischen oder koreanischen Tastatur gewechselt haben, beenden Sie Safari und öffnen Sie es wieder. Öffnen Sie dann die Seite und **tippen Sie auf das Feld, damit der Cursor darin steht** (damit beginnt der Test). Wenn die ankommenden Zeichen zu einem anderen wählbaren Layout passen, nennt der Test ab 0.6.0 dieses Layout. Wenn nur die Leertaste und die Pfeiltasten nicht ankommen, bittet er Sie, die Tastatursteuerung auszuschalten. Der Test prüft weder die Umwandlung bei japanischer Eingabe noch Hangul.

## Einstellungen und Protokolle

- Einstellungen: `settings.json` im Datenordner (ändern Sie sie im Tab **Einstellungen**). Der Datenordner ist `%LOCALAPPDATA%\IceScreenTouch`. Bei der Store-Version kann er stattdessen in ihrem Paketordner liegen (unter `%LOCALAPPDATA%\Packages\`), weil Windows ihn umleitet, wenn es den Ordner vorher noch nicht gab; dann haben die Store-Version und ein selbst erstelltes Programm getrennte Einstellungen. Der Tab **Info** zeigt den Ordner und öffnet ihn.
- Sprache: IceScreen Touch gibt es auf Englisch und Japanisch, ab 0.6.0 auch auf Deutsch, Spanisch und Koreanisch. Es richtet sich nach der Windows-Anzeigesprache; bei jeder anderen Sprache verwendet es Englisch. Sie können die Sprache auch selbst im Tab **Einstellungen** unter „Sprache (Language)“ wählen; eine neue Auswahl gilt ab dem nächsten Start von IceScreen Touch.
  - Die deutschen, spanischen und koreanischen Texte, sowohl in IceScreen Touch als auch in der Anleitung, wurden von einer KI übersetzt und können Fehler enthalten. Wenn Sie einen finden, melden Sie ihn bitte in einem [GitHub-Issue](https://github.com/shinplaster/IceScreenTouch/issues). Issues sind öffentlich; geben Sie dort deshalb keine persönlichen Daten an. Wenn IceScreen Touch in einer dieser Sprachen angezeigt wird, gibt es im Tab **Einstellungen** auch eine Schaltfläche, um Fehler zu melden.
- Hell oder dunkel: IceScreen Touch richtet sich nach dem App-Modus von Windows. Sie können auch selbst im Tab **Einstellungen** unter „Darstellung (hell / dunkel)“ „Hell“ oder „Dunkel“ wählen; die Darstellung ändert sich, sobald Sie auf „Speichern und übernehmen“ klicken.
- Protokolle: `logs\` im Datenordner („Protokollordner öffnen“ im Tab **Protokoll**)
- Automatisierungs-API: Der Tab **Einstellungen** hat einen aufklappbaren Bereich „Automatisierungs-API“, der **standardmäßig ausgeschaltet** ist. Wenn Sie die API einschalten, können Skripte und KI-Agenten auf diesem PC das verbundene iPhone oder iPad so bedienen, wie Sie es mit Maus und Tastatur tun (tippen, streichen, Text eingeben, Screenshots des Spiegelungsfensters machen und den Text auf dem Bildschirm lesen). Nur Programme auf diesem PC können sie erreichen, und sie brauchen das Token, das in diesem Bereich angezeigt wird. Ein Skript kann auf dem Gerät alles tun, was Sie tun können. Schalten Sie die API deshalb nur für Skripte ein, denen Sie vertrauen. In der gekauften Store-Version und in einem selbst erstellten Programm ist sie ohne Begrenzung verfügbar. In der Testversion gilt eine Grenze für den gesamten Testzeitraum: 300 Aktionen (Tippen, Streichen, Tasten, Home und so weiter) und 300 Screenshots oder Texterkennungen, und eine WebSocket-Verbindung bleibt höchstens 5 Minuten offen; Verbrauchtes wird nicht wieder aufgefüllt. Solange die API eingeschaltet ist, steht im Tab **Status** und unter dem Schalter in diesem Bereich, was noch übrig ist. Wenn Sie IceScreen Touch kaufen, entfällt die Grenze. Nach Ablauf der Testversion oder solange die Lizenz aus dem Microsoft Store nicht überprüft werden kann, funktioniert die API nicht. Wie Sie sie einrichten und verwenden: [Anleitung zur Automatisierungs-API](https://github.com/shinplaster/IceScreenTouch/blob/main/docs/API.md) (Englisch).
  - Tastatureingabe: Ab IceScreen Touch 0.6.0 richtet sich auch Text, den Skripte eingeben, nach „Tastaturlayout auf dem Gerät“.
  - Text auf dem Bildschirm (OCR): Ein Skript kann den Text auf dem Bildschirm des Geräts lesen, einen Text suchen (oder warten, bis er erscheint) und einen Text über seinen Wortlaut antippen, zum Beispiel „WLAN“, ohne seine Position aus einem Screenshot zu ermitteln. Auch der mitgelieferte Python-Client und der MCP-Server können das.
  - Der Text wird auf diesem PC mit der in Windows eingebauten OCR (Windows.Media.Ocr) erkannt; IceScreen Touch stellt dafür keine Netzwerkverbindung her. Der Text geht nur an das Programm, das ihn angefordert hat, und IceScreen Touch speichert ihn nicht. Wie bei einem Screenshot zeigt Windows nach jeder Texterkennung etwa 2 Sekunden lang einen farbigen Rahmen um das Fenster des Empfängers. Wenn Sie den mitgelieferten MCP-Server mit einem KI-Agenten verwenden, geht der gelesene Text an den KI-Dienst, den Sie verwenden, genau wie Screenshots.
  - Verfügbar sind die OCR-Sprachen, die in Windows installiert sind; die Status-API (`ocr.languages` in `GET /v1/status`) listet sie auf.
  - Tipp: Auf dem Home-Bildschirm öffnet ein Tippen auf den Namen einer App die App nicht (iOS öffnet sie über ihr Symbol). Verschieben Sie das Tippen mit `offset` auf das Symbol; das ist in der Anleitung zur Automatisierungs-API beschrieben.
- Version und Lizenzen: der Tab **Info** (Version, die Zeile „Lizenz:“, die zeigt, ob diese Kopie eine Testversion, gekauft oder selbst erstellt ist, die Open-Source-Lizenzen, Software von Drittanbietern, Datenordner). Wenn Sie ein Problem melden, fügen Sie den Text ein, den „Versionsinfo kopieren“ kopiert.
- Diese Anleitung: **Anleitung** im Tab **Info** öffnet sie auf GitHub, in der Sprache, in der IceScreen Touch angezeigt wird.
- Die Umgebungsvariable `ICESCREENTOUCH_DATA_DIR` legt für Einstellungen und Protokolle einen anderen Ordner fest.

<a id="troubleshooting"></a>
## Fehlerbehebung

| Problem | Was Sie prüfen können |
|---|---|
| „Bluetooth-Adapter“ ist rot | Wenn in Klammern „kein Bluetooth-Adapter“ steht, wurde kein Adapter gefunden: Sehen Sie im Geräte-Manager nach, ob er deaktiviert ist, und klicken Sie nach dem Aktivieren auf **Neu starten**. Wenn stattdessen „kann nicht als BLE-Peripheriegerät (in der Rolle des Zubehörs) arbeiten“ steht, funktioniert IceScreen Touch mit Ihrem jetzigen Bluetooth nicht. In beiden Fällen hilft ein zusätzlicher USB-Adapter nicht unbedingt: Lesen Sie vor dem Kauf [Bluetooth Ihres PCs prüfen](#checking-your-pcs-bluetooth). Wenn „Der HID-Dienst konnte nicht bereitgestellt werden“ steht, beenden Sie jedes andere laufende IceScreen Touch und klicken Sie dann auf **Neu starten** |
| Der PC erscheint nicht in der Bluetooth-Liste des iPhone | Läuft IceScreen Touch? Läuft ein anderes Programm, das einen BLE-HID-Dienst bereitstellt (zum Beispiel ein älteres IceScreen Touch)? |
| Das iPhone reagiert nicht auf Klicks | Ist auf dem iPhone Einstellungen > Bedienungshilfen > Zoom eingeschaltet? Hat Schritt 2 „iPhone verbinden (Bluetooth)“ im Tab **Status** einen grünen Punkt? |
| Berührungen landen an der falschen Stelle | Wenn der Empfänger Ränder um das Bild setzt, schalten Sie im Tab **Einstellungen** „Das Bild im Fenster suchen“ ein. Prüfen Sie dort auch „Bildschirm des gespiegelten Geräts“ |
| Das falsche Gerät reagiert | Prüfen Sie „Eingabe an“ im Tab **Status** und wählen Sie dort bei Bedarf das Gerät |
| Symbole oder einige Buchstaben erscheinen als andere Zeichen (zum Beispiel y und z vertauscht) | In IceScreen Touch 0.6.0 oder neuer müssen die auf dem iPhone ausgewählte Tastatursprache und „Tastaturlayout auf dem Gerät“ im Tab **Einstellungen** übereinstimmen. Wenn sie übereinstimmen und trotzdem noch Zeichen der vorherigen Sprache erscheinen, beenden Sie die App, die Sie auf dem iPhone verwenden, und öffnen Sie sie wieder (siehe [Tastaturlayout auf dem Gerät](#keyboard-layout-on-the-device)) |
| Leertaste und Pfeiltasten bewirken nichts (iPad) | Schalten Sie unter Einstellungen > Bedienungshilfen > Tastaturen & Texteingabe („Tastatur“ in iPadOS 18) die „Tastatursteuerung“ aus |
| Berührungen landen auf einem iPad, das auf dem Kopf steht, auf der gegenüberliegenden Seite | Drücken Sie Strg + R (oder klicken Sie auf „Drehung umschalten“), während es im Hochformat ist |
| Das gespiegelte Bild flackert | IceScreen Touch sieht sich das Fenster des Empfängers ab und zu an. Solange ein anderes Fenster einen Teil davon verdeckt, flackern einige Empfänger (LonelyScreen); verdecken Sie das Spiegelungsfenster nicht |
| LonelyScreen meldet, dass es von der Firewall blockiert wird | Wenn die Spiegelung funktioniert, stimmt das nicht: LonelyScreen meldet es auch, nachdem seine Firewallregel auf das lokale Netzwerk eingeschränkt wurde |
| Früher hat es funktioniert, jetzt kommt keine Verbindung mehr zustande | Öffnen Sie auf dem iPhone Einstellungen > Bluetooth, entfernen Sie diesen PC mit „Dieses Gerät ignorieren“ und koppeln Sie erneut |
| Nach einem Update funktionieren weder Berührungen noch Home | Verschiedene Versionen von IceScreen Touch können sich dem iPhone als unterschiedliche Eingabegeräte zeigen (im Laufe der Version 0.1.0 kamen eine Home-Taste und eine Tastatur hinzu). Entfernen Sie auf dem iPhone diesen PC mit „Dieses Gerät ignorieren“ und koppeln Sie erneut. Wenn das nicht hilft, entfernen Sie auch das iPhone in Windows unter Einstellungen > Bluetooth & Geräte und koppeln Sie dann erneut |
| Der Empfänger erscheint nicht in der Liste „Bildschirmsynchronisierung“ des iPhone | Läuft der Empfänger, und ist er der einzige? Wenn mehrere Empfänger laufen, kann ein Eintrag fehlen (in einem Test fehlte der Name von UxPlay, solange LonelyScreen und Reflector 4 liefen, und erschien, nachdem sie geschlossen waren). Sind iPhone und PC im selben Netzwerk? Falls Windows gefragt hat, ob der Empfänger durch die Firewall darf: Haben Sie es zugelassen? (Bei UxPlay erstellt Windows sonst eine Regel, die ihn blockiert, und das iPhone kann sich nicht verbinden: siehe [Building UxPlay on Windows](BUILD-UXPLAY.md) (Englisch).) |
| Berührungen landen neben der Stelle, auf die ich klicke (Reflector 4) | Reflector 4 zeichnet standardmäßig einen Geräterahmen um das Bild, und damit können Berührungen neben der Stelle landen, auf die Sie klicken. Schalten Sie in seinen Einstellungen „Show Frame“ aus (siehe [Reflector 4](#reflector-4)) |
| Ich kann das Fenster des Empfängers nicht durch Ziehen auf dem Bild verschieben (Reflector 4, 5KPlayer) | Halten Sie **Alt** gedrückt und ziehen Sie. Ziehen ohne Alt geht an das iPhone |
| Der Tab „Status“ meldet „Ein Gerät ist verbunden, aber sein Fenster wurde nicht gefunden“ | Vielleicht ist das Spiegelungsfenster minimiert. Stellen Sie es wieder her. Diese Meldung gibt es ab IceScreen Touch 0.2.0 |
| Der Tab „Status“ meldet „Die Testversion ist abgelaufen“ | Klicken Sie auf **Kaufen** und kaufen Sie IceScreen Touch im Fenster des Microsoft Store. Danach funktioniert es sofort wieder, ohne Neustart |
| Ein Skript erhält `403` `purchase_required` mit `reason` `trial_limit` | Die Grenze der Automatisierungs-API in der Testversion ist erreicht (Verbrauchtes wird nicht wieder aufgefüllt). Kaufen Sie IceScreen Touch, um die API weiter zu verwenden; die Grenze entfällt sofort, ohne Neustart |
| **Kaufen** zeigt „Das Kauffenster des Microsoft Store konnte nicht geöffnet werden. Versuchen Sie es später noch einmal.“ | Warten Sie eine Weile und klicken Sie noch einmal auf **Kaufen** |

## Lizenz und Hinweise

- IceScreen Touch steht unter der MIT License (`LICENSE.txt`) und wird **ohne Gewährleistung** bereitgestellt. Es ist darauf angewiesen, wie die iPhone-Funktion „Zoom“ Berührungen annimmt; nach einem Update von iOS funktioniert es deshalb möglicherweise nicht mehr.
- Die Lizenzen der mitgelieferten Komponenten stehen in `THIRD-PARTY-NOTICES.txt`. IceScreen Touch enthält keinen AirPlay-Empfänger (kein UxPlay, keinen FairPlay-Code).
- Name und Symbol fallen nicht unter die MIT License (siehe [TRADEMARKS.md](../TRADEMARKS.md) (Englisch)).
- IceScreen Touch steht in keiner Verbindung zu Apple Inc. iPhone, iPad und AirPlay sind Marken der Apple Inc.
- Was IceScreen Touch speichert und welche Verbindungen es herstellt (auch die Lizenzprüfung der Store-Version), steht in [PRIVACY.md](PRIVACY.md) (Englisch).
