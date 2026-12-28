# Usar IceScreen Touch

[English](USER-GUIDE.md) | [日本語](USER-GUIDE.ja.md) | [Deutsch](USER-GUIDE.de.md) | [한국어](USER-GUIDE.ko.md)

*Esta guía se tradujo del inglés con IA y puede contener errores. Si algo no queda claro, consulta la [guía en inglés](USER-GUIDE.md). Si encuentras un error, avísanos en un [issue de GitHub](https://github.com/shinplaster/IceScreenTouch/issues). Los issues son públicos: no incluyas datos personales.*

Con IceScreen Touch controlas un iPhone desde su pantalla duplicada en un PC con Windows, con el ratón y el teclado. El PC se presenta como un dispositivo de entrada táctil y un teclado Bluetooth: los clics y arrastres en la pantalla duplicada llegan al iPhone como toques, y lo que escribes le llega como entrada de teclado.

**IceScreen Touch no recibe la imagen por sí mismo.** Para mostrar la pantalla del iPhone en el PC necesitas un receptor AirPlay aparte (consulta [Instalar un receptor AirPlay](#installing-an-airplay-receiver)). IceScreen Touch sigue la ventana de ese programa.

## Qué necesitas

| Elemento | Requisito |
|---|---|
| PC | Windows 10 (versión 2004 o posterior) o Windows 11, de 64 bits |
| Bluetooth | Un adaptador que pueda funcionar como periférico BLE (el papel de accesorio). Puedes comprobar el tuyo antes de comprar (consulta [Comprobar el Bluetooth de tu PC](#checking-your-pcs-bluetooth)) |
| iPhone / iPad | Probado con un iPhone (iOS 26) y un iPad Air (iPadOS 18). Conéctalo a la misma red (Wi-Fi) que el PC |
| Receptor AirPlay | Un programa que recibe AirPlay y lo muestra en el PC. Probados: 5KPlayer, AirServer, LonelyScreen, Reflector 4 y UxPlay (cómo obtener cada uno: [Instalar un receptor AirPlay](#installing-an-airplay-receiver)). IceScreen Touch puede seguir otro receptor por el nombre de su proceso, pero eso todavía no se ha probado ni cuenta con soporte. Ejecuta un solo receptor a la vez: si hay varios en ejecución, puede faltar una entrada en la lista del iPhone o el iPhone puede acabar en otro receptor |

No hace falta instalar nada más, ni siquiera .NET.

<a id="checking-your-pcs-bluetooth"></a>
### Comprobar el Bluetooth de tu PC

Antes de comprar IceScreen Touch u otro adaptador Bluetooth, comprueba en estos dos lugares si sirve el Bluetooth que tiene ahora tu PC:

- **En la pestaña “Estado” de IceScreen Touch** (muestra lo mismo durante la prueba gratuita): si el paso 1 de la configuración inicial, “Adaptador Bluetooth”, tiene un punto verde y dice “Listo (puede funcionar como periférico BLE)”, el adaptador sirve. Si tiene un punto rojo y dice “El Bluetooth de este PC no puede funcionar como periférico BLE (el papel de accesorio)”, IceScreen Touch no funciona con el Bluetooth que tienes ahora. Aunque el punto esté verde, antes de comprar aprovecha la prueba gratuita para emparejar el iPhone y probar los toques.
- **En el Administrador de dispositivos de Windows** (puedes mirarlo antes de instalar IceScreen Touch): en “Bluetooth”, abre las propiedades del adaptador Bluetooth del PC. En la pestaña “Detalles” (Details), elige en la lista “Propiedad” (Property) la propiedad que en inglés se llama “Bluetooth radio supports Low Energy Peripheral Role” (compatibilidad con el papel de periférico de Bluetooth de bajo consumo). Si el adaptador sirve, el valor es `<true>` (así lo muestra Windows 11). Si no encuentras esta propiedad, compruébalo en la pestaña **Estado**.

El emparejamiento y los toques solo se han probado con el Bluetooth Intel integrado de un PC con Windows 11. **No se ha confirmado que funcione ningún adaptador USB del mercado.** Una versión como “Bluetooth 5.0” no indica por sí sola si un adaptador puede funcionar como periférico.

IceScreen Touch usa el adaptador Bluetooth predeterminado de Windows y no tiene ningún ajuste para elegir otro. Para probar un adaptador USB, deshabilita el Bluetooth integrado en el Administrador de dispositivos, conecta el adaptador USB y haz clic en **Reiniciar** en la pestaña **Estado** para volver a comprobar el paso 1. Un ratón o un teclado conectado mediante el Bluetooth integrado dejará de funcionar, así que ten otros preparados antes (con cable, por ejemplo). Si el adaptador USB no sirve, desconéctalo y vuelve a habilitar el Bluetooth integrado.

## Instalación

Instala IceScreen Touch desde Microsoft Store. La versión de Microsoft Store está firmada y se actualiza sola.

La versión de Microsoft Store tiene una prueba gratuita de 7 días, para que puedas comprobar antes de comprar que funciona con el Bluetooth de tu PC. Durante la prueba gratuita también puedes probar receptores AirPlay y elegir el que usarás con IceScreen Touch (consulta [Instalar un receptor AirPlay](#installing-an-airplay-receiver)). IceScreen Touch es una app de pago en Microsoft Store (el precio aparece en su página de la tienda).

- **Durante la prueba gratuita**: la parte superior de la pestaña **Estado** muestra cuánto queda, por ejemplo “Prueba gratuita: quedan 6 días (hasta el 16 nov, 21:24)”, con un botón **Comprar**. La pestaña **Acerca de** muestra “Licencia: prueba gratuita (hasta el …)”.
- **Cuando termina la prueba gratuita**: IceScreen Touch detiene la conexión y la pestaña **Estado** muestra “La prueba gratuita ha terminado” con un botón **Comprar**.
- **Comprar**: haz clic en **Comprar**. La compra se hace en una ventana de Microsoft Store. Después de comprar, IceScreen Touch vuelve a funcionar de inmediato, sin reiniciarlo, y la pestaña **Acerca de** muestra “Licencia: comprada”.

También puedes compilar IceScreen Touch a partir del código fuente (consulta el README del repositorio de GitHub). Una compilación propia es un solo archivo, `IceScreenTouch.exe`, sin firma de código:

- Al abrirlo por primera vez, es posible que Windows muestre “Windows protegió su PC”. Haz clic en “Más información” y después en “Ejecutar de todas formas”.
- En un PC con Windows 11 que tenga **Control Inteligente de Aplicaciones (Smart App Control) activado**, los programas sin firmar no se pueden iniciar (consulta Seguridad de Windows > Control de aplicaciones y explorador > Control Inteligente de Aplicaciones).
- En un PC de empresa, las directivas del administrador pueden bloquearlo.

Una compilación propia no comprueba ninguna licencia ni tiene período de prueba (su pestaña **Acerca de** muestra “Licencia: compilación propia (sin comprobación de licencia)”).

<a id="installing-an-airplay-receiver"></a>
## Instalar un receptor AirPlay

IceScreen Touch no recibe la imagen. Un programa aparte, un receptor AirPlay, muestra la pantalla del iPhone en el PC, y IceScreen Touch sigue su ventana. Instala un receptor antes de empezar con los pasos de la configuración inicial de más abajo.

**Sobre esta lista**

- IceScreen Touch no tiene relación alguna con los desarrolladores de estos programas. No recibe de ellos comisiones por recomendación ni ningún otro pago.
- Los programas aparecen por orden alfabético. El orden no es una clasificación.
- Los enlaces llevan únicamente a los sitios oficiales de los desarrolladores. Los precios y las condiciones son los que aparecían en los sitios oficiales en noviembre de 2026. Pueden cambiar, así que consulta el sitio oficial antes de descargar o comprar.
- Cada programa es un producto independiente, con su propia licencia, sus condiciones y su soporte. Los nombres son marcas comerciales de sus propietarios.
- Se probaron en Windows 11 con un iPhone 15 Pro. No se probaron otras configuraciones.

**Lo que se aplica a todos**

- Ejecuta **un solo** receptor a la vez. Varios receptores en ejecución pueden interferir entre sí, y no se garantiza que funcione. En una prueba, con UxPlay en ejecución junto con LonelyScreen y Reflector 4, la lista “Duplicar pantalla” del iPhone solo mostraba “LonelyScreen” y el nombre del PC; el nombre de UxPlay no apareció hasta que se cerraron los otros dos.
- El iPhone y el PC deben estar en la misma red.
- Cada receptor muestra su propia entrada en la lista del iPhone (Centro de control > Duplicar pantalla). El nombre se indica más abajo, en su sección.
- En IceScreen Touch, la pestaña **Estado** muestra los receptores de este PC en “Receptores AirPlay en este PC”: los instalados en sus carpetas habituales y los que se están ejecutando. Haz clic en **Iniciar** para iniciar uno y después en **Usar** para que IceScreen Touch lo siga (IceScreen Touch reinicia su sesión). La lista se actualiza sola; también puedes hacer clic en **Buscar de nuevo**. Un receptor instalado en otra carpeta solo aparece mientras se está ejecutando. **Cómo instalar un receptor**, debajo de la lista, abre este capítulo en GitHub en el idioma que muestra IceScreen Touch.
- Para seguir AirServer de Microsoft Store se necesita IceScreen Touch **0.2.0 o posterior**. Desde la versión 0.2.0, 5KPlayer y Reflector 4 están en la lista de receptores, y arrastrar sobre la imagen no mueve su ventana.

**De un vistazo**

El nombre de cada receptor enlaza con el sitio oficial de su desarrollador.

| Receptor | Desarrollador | Precio (sitio oficial, noviembre de 2026) | Prueba gratuita | Versión probada | Cómo se instala | Notas |
|---|---|---|---|---|---|---|
| [5KPlayer](https://www.5kplayer.com/) | DearMob / Digiarty | Gratis | No procede (es gratis) | 6.11 | Instalador del sitio oficial | Al iniciarse muestra una ventana de registro gratuito; la duplicación funcionó sin registrarse (se cerró la ventana) |
| [AirServer](https://www.airserver.com/) | App Dynamic | 19,99 dólares estadounidenses por PC ([licencia para particulares](https://airserver.com/Buy/Consumer)) | La edición de Microsoft Store muestra “Your AirServer trial will expire in 31 days” con un botón “Continue Trial” la primera vez que se inicia | Edición de Microsoft Store: 2025.2.20<br>Edición con instalador (AirServer Universal): 5.7.2 | Edición de Microsoft Store, o edición con instalador mediante winget | Dos ediciones (Microsoft Store e instalador); IceScreen Touch las muestra como un solo “AirServer” |
| [LonelyScreen](https://www.lonelyscreen.com/) | IMTIGER Technologies | 19,95 dólares estadounidenses al año (Personal Use, suscripción anual) | Se puede descargar una prueba gratuita en la [página de descarga](https://www.lonelyscreen.com/download.html) | 1.2.16 | Pequeño programa de descarga del sitio oficial | La primera vez que se inicia aparece un aviso del firewall |
| [Reflector 4](https://www.airsquirrels.com/reflector) | Squirrels | No aparece en la página oficial del producto | 7 días, con la marca de agua “TRIAL MODE” sobre la imagen hasta que lo compres ([página de la versión de prueba](https://www.airsquirrels.com/reflector/try)) | 4.1.3 | Instalador del sitio oficial, o winget | Desactiva “Show Frame” una vez (consulta más abajo) |
| [UxPlay](https://github.com/FDH2/UxPlay) | El proyecto UxPlay | Gratis (código abierto, GPLv3) | No procede | El código fuente en el commit `b1be2bd` (UxPlay 1.74) | Compilarlo a partir del código fuente | Para quienes puedan compilarlo por su cuenta |

### 5KPlayer

1. Abre la página de descarga para Windows, <https://www.5kplayer.com/5kplayer-download-windows.htm>, y descarga el instalador (`5kplayer-64bit.exe`, firmado por Digiarty Software, Inc.). Ejecútalo.
2. La primera vez que se inicia, 5KPlayer muestra una ventana de registro gratuito que pide un país, un nombre y una dirección de correo electrónico. La duplicación funcionó sin registrarse: se cerró la ventana.
3. En el iPhone, la entrada en “Duplicar pantalla” es “5KPlayer-” seguido del nombre del PC.
4. En IceScreen Touch, “5KPlayer” aparece en la lista de la pestaña **Estado**. **Iniciar** inicia 5KPlayer. La imagen la muestra otro programa, `Airplay.exe`, que 5KPlayer inicia (al cerrar 5KPlayer, también se cierra). La ventana de duplicación se abre cuando empiezas a duplicar la pantalla y se cierra cuando la duplicación termina. Haz clic en **Usar**.
5. La ventana de duplicación no tiene barra de título. Mientras IceScreen Touch tiene el control, arrastrar la imagen no mueve la ventana: IceScreen Touch envía el arrastre al iPhone, así que los deslizamientos funcionan. Si quieres mover la ventana, mantén pulsada la tecla **Alt** y arrastra.

### AirServer

1. Instala una de las dos ediciones. Se probaron las dos.
   - **Edición de Microsoft Store**: busca “AirServer Windows Desktop Edition” (id. de producto en Microsoft Store: 9NBLGGH52639). La página oficial de descarga, <https://www.airserver.com/download>, envía a los usuarios de Windows 10 a Microsoft Store. Esta edición necesita IceScreen Touch 0.2.0 o posterior.
   - **Edición con instalador** (AirServer Universal): instálala con `winget install --id AppDynamic.AirServer -e`.
2. La primera vez que se inicia, la edición de Microsoft Store muestra una pantalla sobre su período de prueba con un botón “Continue Trial”. Elígelo para probar AirServer.
3. En el iPhone, la entrada en “Duplicar pantalla” es el nombre del PC.
4. En IceScreen Touch, las dos ediciones aparecen en una sola fila, “AirServer”. Haz clic en **Usar**.

### LonelyScreen

1. Descarga `lonelyscreen-win-installer.exe` desde la [página de descarga](https://www.lonelyscreen.com/download.html) (un pequeño programa de descarga) y ejecútalo. LonelyScreen se instala en `C:\Program Files (x86)\LonelyScreen`.
2. La primera vez que se inicia, Windows muestra un aviso del firewall que pregunta si quieres permitir el acceso. Permítelo.
3. En el iPhone, la entrada en “Duplicar pantalla” es “LonelyScreen”.
4. En IceScreen Touch, “LonelyScreen” aparece en la lista de la pestaña **Estado**. Haz clic en **Iniciar** y después en **Usar**.
5. En [Solución de problemas](#troubleshooting) se explican dos cosas que pueden ocurrir con LonelyScreen: el parpadeo y el mensaje de que el firewall lo bloquea.

<a id="reflector-4"></a>
### Reflector 4

1. Descarga la versión de prueba desde la [página de la versión de prueba](https://www.airsquirrels.com/reflector/try) y ejecuta el instalador. También se puede instalar con `winget install --id Squirrels.Reflector.4 -e`.
2. El instalador crea su propia regla de firewall. La primera vez que se inició no apareció ningún aviso.
3. En el iPhone, la entrada en “Duplicar pantalla” es el nombre del PC.
4. En IceScreen Touch, “Reflector 4” aparece en la lista de la pestaña **Estado**. Haz clic en **Iniciar** y después en **Usar**. La ventana de duplicación se abre aparte (su título es “Reflector 4 - ” seguido del nombre del dispositivo) y se cierra cuando la duplicación termina.
5. **Desactiva una vez el marco del dispositivo.** De forma predeterminada, Reflector 4 dibuja un marco alrededor de la imagen. Con el marco visible, IceScreen Touch lo toma como parte de la imagen, y los toques pueden llegar a un punto distinto de donde haces clic. Mientras duplicas la pantalla, abre los ajustes con el icono de engranaje de la barra que hay debajo de la ventana de duplicación (o con el menú desplegable de la fila del dispositivo en la ventana pequeña de Reflector), elige “Frame” y desmarca “Show Frame”. El ajuste se guarda.
6. Reflector 4 mueve su ventana de duplicación cuando arrastras sobre ella. IceScreen Touch (0.2.0 o posterior) no deja que los arrastres sobre la imagen lleguen a Reflector 4 y los envía al iPhone, así que la ventana no se mueve y los deslizamientos funcionan. Si quieres mover la ventana, mantén pulsada la tecla **Alt** y arrastra.

### UxPlay (para quienes puedan compilarlo por su cuenta)

1. UxPlay lo compilas tú a partir del código fuente. Los pasos están en [Building UxPlay on Windows](BUILD-UXPLAY.md) (en inglés).
2. La primera vez que se inicia, Windows muestra un aviso del firewall para `uxplay.exe`. Permítelo. Si no lo haces, Windows crea una regla de bloqueo y el iPhone no puede conectarse.
3. En el iPhone, la entrada en “Duplicar pantalla” es el **Nombre de AirPlay** indicado en la pestaña **Ajustes** de IceScreen Touch (de forma predeterminada, “IceScreen Touch”).
4. IceScreen Touch puede iniciar UxPlay por sí mismo: en la pestaña **Ajustes**, elige “Iniciar UxPlay” e indica la ubicación de `uxplay.exe` (los detalles están en la guía de compilación). Entonces añade por sí mismo las opciones del decodificador para reducir la latencia.

## Configuración inicial

1. Instala un receptor AirPlay e inícialo (consulta [Instalar un receptor AirPlay](#installing-an-airplay-receiver)). Ejecuta solo uno.
2. Inicia IceScreen Touch. La pestaña **Estado** muestra en la parte superior el estado (por ejemplo, “Listo” o “Esperando al iPhone”) y qué hacer a continuación, y más abajo los pasos numerados de **Configuración inicial**. Sigue los pasos desde el primero hasta que todos tengan un punto verde. Los receptores AirPlay encontrados en este PC aparecen en “Receptores AirPlay en este PC” (esta sección se abre sola cuando hay que hacer algo con el receptor). Haz clic en **Usar** en el que instalaste.
3. **Bluetooth**: en el iPhone, abre Ajustes (Configuración) > Bluetooth y elige el nombre de este PC. La primera vez, confirma el emparejamiento; después el iPhone se conecta solo. El nombre de este PC puede aparecer dos veces en la lista. Si emparejas solo uno de los dos, los toques no llegan: elige y empareja los dos.
4. **Zoom**: en el iPhone, activa Ajustes (Configuración) > Accesibilidad > Zoom (no hace falta ampliar la pantalla). **Sin Zoom, los toques no llegan.**
5. **Duplicar pantalla**: abre el Centro de control en el iPhone, toca “Duplicar pantalla” y elige la entrada del receptor (el nombre que muestra cada receptor está más arriba, en su sección).
6. Haz clic en la pantalla duplicada. Si el iPhone responde, ya está todo listo.

Si los toques no llegan, compruébalo con **Probar los toques** en la pestaña **Prueba** (el paso de Zoom tiene un botón que te lleva allí). Primero haz clic en el botón y después abre en Safari en el iPhone la URL que muestra.

**La forma de la pantalla** (iPhone, iPhone con botón de inicio, iPad) la comunica el dispositivo por Bluetooth: “Pantalla del dispositivo que se muestra en el PC”, en la pestaña **Ajustes**, está de forma predeterminada en “Automático”. En los receptores que no informan del tamaño de la imagen, como AirServer y LonelyScreen, IceScreen Touch busca una imagen con esa forma. Si los toques llegan a un lugar equivocado en un modelo que IceScreen Touch no conoce, elige allí la forma tú mismo.

**Si hay varios dispositivos conectados** (por ejemplo, un iPhone y un iPad), los toques y las teclas van solo a uno: el dispositivo que aparece en la ventana de duplicación o, si IceScreen Touch no puede saber cuál es, el último que se conectó. “Enviar a”, en la pestaña **Estado**, indica cuál es y por qué, y te permite elegir un dispositivo (para deshacerlo, vuelve a “Automático”). El dispositivo que aparece en la ventana de duplicación se reconoce por su nombre; un nombre sin ninguna letra latina ni número (por ejemplo, todo en japonés) solo se puede reconocer si es IceScreen Touch quien inicia UxPlay.

## Controles

| Ratón o tecla | En el iPhone |
|---|---|
| Clic izquierdo, arrastrar con el botón izquierdo | Tocar, deslizar (un dedo) |
| Ctrl + arrastrar con el botón izquierdo | Pellizcar (el segundo dedo refleja el movimiento del primero respecto al centro de la pantalla) |
| Alt + clic o arrastrar | Pasa al receptor y no se envía al iPhone (por ejemplo, para mover su ventana). Funciona con cualquier receptor (IceScreen Touch 0.2.0 o posterior) |
| Clic derecho | Pulsación larga (puedes seguir arrastrando) |
| Rueda | Desplazarse (con Mayús (Shift), en horizontal) |
| Tecla Inicio | Pantalla de inicio (envía la tecla del botón de inicio) |
| Ctrl + R | Púlsalo si giraste el dispositivo y los toques llegan al lado opuesto (90° ⇄ 270° en horizontal, 0° ⇄ 180° en vertical) |
| Otras teclas | Se escriben en el iPhone (sección siguiente) |

Las teclas solo funcionan mientras la ventana de duplicación está en primer plano. Cuando el iPhone se gira a horizontal, IceScreen Touch no puede saber cuál de las dos orientaciones horizontales es. Si los toques llegan al lado opuesto, pulsa Ctrl + R (o haz clic en “Cambiar rotación” en la pestaña **Estado**). Los toques también se invierten cuando un iPad está al revés en vertical: en vertical, Ctrl + R cambia entre 0° y 180° (180° no se guarda; vuelve a 0° cuando la sesión se inicia de nuevo).

Reflector 4 y 5KPlayer mueven su ventana cuando arrastras la imagen. IceScreen Touch reserva esos arrastres para el iPhone; por eso, para mover la ventana de esos receptores, mantén pulsada la tecla Alt y arrástrala.

## Escribir

Mientras la ventana de duplicación está en primer plano, las teclas que pulsas en el PC llegan al iPhone (que ve un teclado Bluetooth). Antes, en la ventana de duplicación, haz clic en un campo de texto del iPhone. El teclado en pantalla no desaparece, así que también puedes seguir escribiendo con el dedo.

| Tecla del PC | En el iPhone |
|---|---|
| Letras, números, símbolos, Enter, Retroceso (Backspace), Tab, Esc, flechas, Supr | Lo mismo |
| Ctrl + tecla | ⌘ + tecla (Ctrl+A selecciona todo, Ctrl+C / Ctrl+V copian y pegan, Ctrl+Z deshace) |
| Ctrl + Espacio, Zenkaku/Hankaku | Cambia el idioma del teclado (por ejemplo, inglés ⇄ japonés; para el coreano, consulta más abajo) |
| AltGr + tecla, o una tecla de acento (´, ^, etc.) y después una letra | El carácter que esa combinación escribe en el PC, como @, € o é, si existe en la distribución elegida en “Distribución del teclado en el dispositivo” (IceScreen Touch 0.6.0 o posterior; consulta [Distribución del teclado en el dispositivo](#keyboard-layout-on-the-device)) |
| Cualquier otra combinación con Alt o la tecla Windows, F1–F12, teclas de volumen y multimedia | No se envían: se quedan en Windows (Alt+Tab, etc.) |

- **Japonés**: en el iPhone, añade el teclado “**Japonés: romaji**” (en inglés, “Japanese – Romaji”) en Ajustes (Configuración) > General > Teclado > Teclados. Si solo está “Japonés: kana” (“Japanese – Kana”), un teclado físico escribe letras latinas. Cambia al teclado romaji con Ctrl+Espacio, escribe en romaji, pulsa la barra espaciadora para convertir y Enter para confirmar. La conversión la hace el iPhone. El cambio recorre los teclados que hayas añadido, así que, si no llegaste al japonés, vuelve a pulsar Ctrl+Espacio.
- **Coreano**: en el iPhone, añade un teclado coreano en Ajustes (Configuración) > General > Teclado > Teclados. Mantén pulsada la tecla del globo terráqueo en el teclado en pantalla y elige el coreano. El iPhone combina en hangul lo que escribes (probado con una distribución de teclado inglesa en el PC). **Para cambiar entre hangul y letras latinas, usa la misma tecla del globo terráqueo** y elige coreano o inglés. Si siguen saliendo letras del idioma anterior, cierra la app que estás usando y vuelve a abrirla (el paso 3 de [Distribución del teclado en el dispositivo](#keyboard-layout-on-the-device) explica cómo). No uses Ctrl+Espacio para este cambio: después de pulsarlo, las letras salen una por una, sin combinarse (ㅇㅏㄴㄴㅕㅇ). Si te ocurre, vuelve a pulsarlo para recuperar el estado anterior.
- **Símbolos**: sale el mismo símbolo que escribes en el PC, tanto si el teclado del PC es de EE. UU. como si es japonés (JIS). Eso sí, con el coreano seleccionado en el iPhone, `` ` `` sale como ₩. Si en el iPhone está seleccionado el teclado alemán o español, elige antes esa distribución en IceScreen Touch (0.6.0 o posterior; consulta [Distribución del teclado en el dispositivo](#keyboard-layout-on-the-device)).
- **Acceso total mediante teclado (Acceso total con teclado) en un iPad**: mientras está activado, la barra espaciadora y las flechas no hacen nada (las usa el propio iPad). Desactívalo en Ajustes (Configuración) > Accesibilidad > Teclados y escritura (“Teclados” en iPadOS 18).
- **Escribir en otros programas**: las teclas solo se envían mientras la ventana de duplicación está en primer plano. Para que se queden en el PC, desactiva “Enviar al dispositivo las teclas que se pulsan en la ventana de duplicación” en la pestaña **Ajustes** (la tecla Inicio y Ctrl+R siguen funcionando).

<a id="keyboard-layout-on-the-device"></a>
### Distribución del teclado en el dispositivo

Este ajuste existe en IceScreen Touch 0.6.0 o posterior. Si en el iPhone solo usas teclados en inglés, japonés o coreano y los símbolos salen bien, déjalo en EE. UU., el valor predeterminado.

El iPhone lee las teclas del PC con la distribución del idioma de teclado seleccionado en el iPhone, así que IceScreen Touch necesita saber cuál es. Si no coinciden, los símbolos y algunas letras salen como otros caracteres. Por ejemplo, la y y la z se intercambian si el ajuste es EE. UU. y el teclado del iPhone es el alemán. Con un iPad ocurre lo mismo.

| Idioma de teclado en el iPhone | “Distribución del teclado en el dispositivo” |
|---|---|
| Inglés, japonés, coreano | EE. UU. (inglés, japonés, coreano) |
| Alemán | Alemán |
| Español (España) | Español (España) |
| Español (México) | Español (México). `<` y `>` no se pueden escribir: esta distribución no tiene ninguna tecla para ellos |

No se han probado otros teclados, como el inglés (Reino Unido) o el español de otros países de Latinoamérica.

1. En el iPhone, mantén pulsada la tecla del globo terráqueo en el teclado en pantalla y elige el idioma. Si no aparece en la lista, añádelo antes en Ajustes (Configuración) > General > Teclado > Teclados.
2. En la pestaña **Ajustes** de IceScreen Touch, elige la distribución en “Distribución del teclado en el dispositivo” y haz clic en “Guardar y aplicar”.
3. Si siguen saliendo caracteres del idioma anterior, cierra la app que estás usando en el iPhone y vuelve a abrirla: abre el selector de apps, desliza la app hacia arriba e iníciala de nuevo. En Safari, esto fue necesario algunas veces. En Notas en un iPhone, el cambio de inglés a coreano funcionó sin hacerlo. No se han probado otras apps.

El ajuste no cambia por sí solo. Vuelve a elegirlo cuando selecciones otro idioma de teclado en el iPhone o cuando controles otro dispositivo que use otro idioma. Los caracteres que no existen en la distribución elegida no se pueden escribir. Con EE. UU., por ejemplo, la tecla ä no escribe nada en el iPhone, y ´ seguido de e escribe solo e. Para comprobar que coinciden, usa **Probar el teclado** en [la pestaña “Prueba”](#the-test-tab).

<a id="the-test-tab"></a>
## La pestaña “Prueba”

Con una página de prueba abierta en Safari en el iPhone, IceScreen Touch puede medir lo siguiente. **Primero haz clic en el botón**: la página solo se puede abrir desde ese momento hasta que termina la medición. Hasta que se abre la página, se muestra un **código QR** con su dirección: apunta la cámara del iPhone al código y toca el enlace que aparece para abrir la página en Safari (sin tener que escribir la dirección). Para que el iPhone llegue a la página, el firewall debe permitir el puerto de la página (TCP 8000). La versión de Microsoft Store lo configura al instalarse. Con una compilación propia, haz clic una vez en “Configurar el firewall (administrador)”: permite el acceso al puerto solo desde la misma red (Windows pide permiso).

- **Probar los toques**: si los toques en 9 puntos, un deslizamiento y un pellizco llegan 1:1 a la pantalla del iPhone.
- **Medir el desplazamiento**: cuánto y con qué suavidad desplaza la rueda.
- **Medir la latencia**: el tiempo desde que se pulsa hasta que la respuesta aparece en la pantalla del PC, separado en la parte del toque y la parte de la imagen. No tapes la ventana de duplicación durante la medición.
- **Probar el teclado**: si las letras, los números, los símbolos, Enter, las flechas, Retroceso y ⌘A / ⌘C / ⌘V que se escriben en el cuadro de la página llegan como deben. Primero, selecciona en el iPhone el idioma de teclado con el que escribes y, en 0.6.0 o posterior, ajusta [Distribución del teclado en el dispositivo](#keyboard-layout-on-the-device) para que coincida. Con EE. UU., selecciona para la prueba el inglés, no el japonés ni el coreano (en 0.5.1 y anteriores, siempre el inglés). Si cambiaste el idioma del teclado y el idioma anterior o el nuevo es el alemán, el español o el coreano, cierra Safari y vuelve a abrirlo. Después, abre la página y **toca el cuadro para que el cursor esté en él** (así empieza la prueba). Desde la versión 0.6.0, si los caracteres que llegan corresponden a otra distribución que se puede elegir, la prueba te dice cuál. Si lo único que no llega son la barra espaciadora y las flechas, te pide que desactives Acceso total mediante teclado. La conversión del japonés y el hangul no se prueban.

## Ajustes y registros

- Ajustes: `settings.json` en la carpeta de datos (cámbialos en la pestaña **Ajustes**). La carpeta de datos es `%LOCALAPPDATA%\IceScreenTouch`. En la versión de Microsoft Store, en cambio, puede estar dentro de la carpeta del paquete de la app (en `%LOCALAPPDATA%\Packages\`), porque Windows la redirige si la carpeta de datos todavía no existía; en ese caso, la versión de Microsoft Store y una compilación propia tienen ajustes separados. La pestaña **Acerca de** muestra la carpeta y permite abrirla.
- Idioma: IceScreen Touch está disponible en inglés y japonés, y desde la versión 0.6.0 también en alemán, español y coreano. Sigue el idioma para mostrar de Windows; si ese idioma es cualquier otro, usa el inglés. También puedes elegir el idioma en “Idioma (Language)”, en la pestaña **Ajustes**; el cambio se aplica la próxima vez que se inicia IceScreen Touch.
  - Los textos en alemán, español y coreano, tanto en IceScreen Touch como en la guía, se tradujeron con IA y pueden contener errores. Si encuentras alguno, avísanos en un [issue de GitHub](https://github.com/shinplaster/IceScreenTouch/issues). Los issues son públicos: no incluyas datos personales. Cuando IceScreen Touch se muestra en uno de estos idiomas, la pestaña **Ajustes** también tiene un botón para notificar errores de traducción.
- Claro u oscuro: IceScreen Touch sigue el modo de aplicación de Windows. También puedes elegir “Clara” u “Oscura” en “Apariencia (clara / oscura)”, en la pestaña **Ajustes**; cambia en cuanto haces clic en “Guardar y aplicar”.
- Registros: `logs\` en la carpeta de datos (“Abrir la carpeta de registros” en la pestaña **Registro**)
- API de automatización: la pestaña **Ajustes** tiene una sección desplegable “API de automatización”, **desactivada de forma predeterminada**. Cuando la activas, los scripts y los agentes de IA de este PC pueden controlar el iPhone o el iPad conectado como lo haces tú con el ratón y el teclado (tocar, deslizar, escribir, hacer capturas de pantalla de la ventana de duplicación y leer el texto de la pantalla). Solo los programas de este PC pueden acceder a ella, y necesitan el token que se muestra en esa sección. Un script puede hacer en el dispositivo todo lo que puedes hacer tú, así que actívala solo para scripts en los que confíes. Está disponible sin límites en la versión comprada en Microsoft Store y en una compilación propia. Durante la prueba gratuita funciona con un límite para todo el período: 300 acciones (toques, deslizamientos, teclas, ir a la pantalla de inicio, etc.) y 300 capturas de pantalla o lecturas de texto, y una conexión WebSocket permanece abierta 5 minutos como máximo; lo que ya se ha usado no se recupera. Mientras la API está activada, lo que queda se muestra en la pestaña **Estado** y debajo de la opción en esa sección. Al comprar IceScreen Touch, el límite desaparece. La API no funciona después de que termine la prueba gratuita ni mientras no se pueda comprobar la licencia de Microsoft Store. Cómo configurarla y usarla: [la guía de la API de automatización](https://github.com/shinplaster/IceScreenTouch/blob/main/docs/API.md) (en inglés).
  - Escritura: desde IceScreen Touch 0.6.0, el texto que escriben los scripts también sigue “Distribución del teclado en el dispositivo”.
  - Texto de la pantalla (OCR): un script puede leer el texto de la pantalla del dispositivo, buscar un texto (o esperar a que aparezca) y tocar un texto indicando sus palabras, por ejemplo “Wi-Fi”, sin tener que calcular su posición a partir de una captura de pantalla. El cliente de Python y el servidor MCP incluidos también pueden hacerlo.
  - El texto se reconoce en este PC con el OCR integrado en Windows (Windows.Media.Ocr); IceScreen Touch no establece ninguna conexión de red para reconocerlo. El texto solo se entrega al programa que lo pidió, y IceScreen Touch no lo guarda. Igual que con una captura de pantalla, Windows muestra un borde de color alrededor de la ventana del receptor durante unos 2 segundos después de cada lectura. Cuando usas el servidor MCP incluido con un agente de IA, el texto que lee se envía al servicio de IA que usas, igual que las capturas de pantalla.
  - Los idiomas que se pueden leer son los idiomas de OCR instalados en Windows; la API de estado (`ocr.languages` en `GET /v1/status`) los enumera.
  - Consejo: en la pantalla de inicio, tocar el nombre de una app no la abre (iOS la abre desde su icono); mueve el toque al icono con `offset`, que se describe en la guía de la API de automatización.
- Versión y licencias: la pestaña **Acerca de** (la versión, la línea “Licencia:” que indica si esta copia está en la prueba gratuita, comprada o compilada por ti, las licencias de código abierto, el software de terceros y la carpeta de datos). Cuando notifiques un problema, pega el texto que copia “Copiar datos de la versión”.
- Esta guía: **Guía**, en la pestaña **Acerca de**, la abre en GitHub en el idioma que muestra IceScreen Touch.
- La variable de entorno `ICESCREENTOUCH_DATA_DIR` cambia la carpeta de los ajustes y los registros.

<a id="troubleshooting"></a>
## Solución de problemas

| Problema | Qué comprobar |
|---|---|
| “Adaptador Bluetooth” está en rojo | Si dice “no hay adaptador Bluetooth” entre paréntesis, no se encontró ningún adaptador: comprueba en el Administrador de dispositivos que no esté deshabilitado y, después de habilitarlo, haz clic en **Reiniciar**. Si en cambio dice “no puede funcionar como periférico BLE (el papel de accesorio)”, IceScreen Touch no funciona con el Bluetooth que tienes ahora. En ambos casos, añadir un adaptador USB no garantiza que funcione: antes de comprar uno, consulta [Comprobar el Bluetooth de tu PC](#checking-your-pcs-bluetooth). Si dice “No se pudo publicar el servicio HID”, cierra cualquier otro IceScreen Touch que se esté ejecutando y haz clic en **Reiniciar** |
| El PC no aparece en la lista de Bluetooth del iPhone | ¿Se está ejecutando IceScreen Touch? ¿Se está ejecutando otro programa que publique un servicio HID por BLE (por ejemplo, un IceScreen Touch más antiguo)? |
| El iPhone no responde a los clics | En el iPhone, ¿está activado Ajustes (Configuración) > Accesibilidad > Zoom? ¿Tiene un punto verde el paso 2, “Conectar el iPhone (Bluetooth)”, en la pestaña **Estado**? |
| Los toques llegan a un lugar equivocado | Si el receptor pone márgenes alrededor de la imagen, activa “Buscar la imagen dentro de la ventana” en la pestaña **Ajustes**. Comprueba también allí “Pantalla del dispositivo que se muestra en el PC” |
| Responde otro dispositivo | Comprueba “Enviar a” en la pestaña **Estado** y, si hace falta, elige allí el dispositivo |
| Los símbolos o algunas letras salen como otros caracteres (por ejemplo, la y y la z intercambiadas) | En IceScreen Touch 0.6.0 o posterior, el idioma de teclado seleccionado en el iPhone y “Distribución del teclado en el dispositivo”, en la pestaña **Ajustes**, deben coincidir. Si coinciden y siguen saliendo caracteres del idioma anterior, cierra la app que estás usando en el iPhone y vuelve a abrirla (consulta [Distribución del teclado en el dispositivo](#keyboard-layout-on-the-device)) |
| La barra espaciadora y las flechas no hacen nada (iPad) | Desactiva “Acceso total mediante teclado” (“Acceso total con teclado”) en Ajustes (Configuración) > Accesibilidad > Teclados y escritura (“Teclados” en iPadOS 18) |
| Los toques están invertidos en un iPad que está al revés | Pulsa Ctrl + R (o haz clic en “Cambiar rotación”) mientras está en vertical |
| La imagen duplicada parpadea | IceScreen Touch examina la ventana del receptor de vez en cuando. Mientras otra ventana tapa una parte, algunos receptores (LonelyScreen) parpadean; no tapes la ventana de duplicación |
| LonelyScreen dice que el firewall lo bloquea | Si la duplicación funciona, no está bloqueado: LonelyScreen también lo dice después de que su regla de firewall se haya limitado a la red local |
| Antes funcionaba, pero ya no se conecta | En el iPhone, abre Ajustes (Configuración) > Bluetooth, toca “Omitir (Olvidar) este dispositivo” para este PC y vuelve a emparejarlo |
| Después de una actualización no funcionan ni los toques ni la tecla Inicio | Distintas versiones de IceScreen Touch pueden presentarse al iPhone como dispositivos de entrada diferentes (durante la versión 0.1.0 se añadieron una tecla de inicio y un teclado). En el iPhone, toca “Omitir (Olvidar) este dispositivo” para este PC y vuelve a emparejarlo. Si eso no ayuda, quita también el iPhone en Windows, en Configuración > Bluetooth y dispositivos, y vuelve a emparejar |
| El receptor no aparece en la lista “Duplicar pantalla” del iPhone | ¿Se está ejecutando el receptor, y es el único? Con varios receptores en ejecución puede faltar una entrada (en una prueba, el nombre de UxPlay faltaba mientras se ejecutaban LonelyScreen y Reflector 4, y apareció después de cerrarlos). ¿Están el iPhone y el PC en la misma red? Si Windows preguntó si querías permitir el receptor en el firewall, ¿lo permitiste? (Con UxPlay, si no lo permites se crea una regla de bloqueo y el iPhone no puede conectarse: consulta [Building UxPlay on Windows](BUILD-UXPLAY.md) (en inglés).) |
| Los toques llegan a un punto distinto de donde hago clic (Reflector 4) | De forma predeterminada, Reflector 4 dibuja el marco de un dispositivo alrededor de la imagen, y con él los toques pueden llegar a un punto distinto de donde haces clic. Desactiva “Show Frame” en sus ajustes (consulta [Reflector 4](#reflector-4)) |
| No puedo mover la ventana del receptor arrastrando la imagen (Reflector 4, 5KPlayer) | Mantén pulsada la tecla **Alt** y arrastra. Si arrastras sin Alt, el movimiento va al iPhone |
| La pestaña “Estado” dice “hay un dispositivo conectado, pero no se encontró su ventana” | Es posible que la ventana de duplicación esté minimizada. Restáurala. Este mensaje existe desde IceScreen Touch 0.2.0 |
| La pestaña “Estado” dice “La prueba gratuita ha terminado” | Haz clic en **Comprar** y compra IceScreen Touch en la ventana de Microsoft Store. Vuelve a funcionar de inmediato, sin reiniciarlo |
| Un script recibe `403` `purchase_required` con `reason` `trial_limit` | Se alcanzó el límite de la API de automatización en la prueba gratuita (lo que ya se ha usado no se recupera). Compra IceScreen Touch para seguir usando la API; el límite desaparece de inmediato, sin reiniciar |
| **Comprar** muestra “No se pudo abrir la ventana de compra de Microsoft Store. Vuelve a intentarlo más tarde.” | Espera un rato y vuelve a hacer clic en **Comprar** |

## Licencia y notas

- IceScreen Touch se publica con la MIT License (`LICENSE.txt`) y se ofrece **sin garantía**. Depende de cómo el Zoom del iPhone acepta los toques, así que una actualización de iOS podría hacer que deje de funcionar.
- Las licencias de los componentes incluidos están en `THIRD-PARTY-NOTICES.txt`. IceScreen Touch no contiene ningún receptor AirPlay (ni UxPlay ni código de FairPlay).
- El nombre y el icono no están cubiertos por la MIT License (consulta [TRADEMARKS.md](../TRADEMARKS.md) (en inglés)).
- IceScreen Touch no está afiliado a Apple Inc. iPhone, iPad y AirPlay son marcas comerciales de Apple Inc.
- Lo que IceScreen Touch guarda y las conexiones que establece (incluida la comprobación de licencia de la versión de Microsoft Store) se describen en [PRIVACY.md](PRIVACY.md) (en inglés).
