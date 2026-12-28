# IceScreen Touch 사용하기

[English](USER-GUIDE.md) | [日本語](USER-GUIDE.ja.md) | [Deutsch](USER-GUIDE.de.md) | [Español](USER-GUIDE.es.md)

*이 가이드는 AI가 영어에서 번역한 것이어서 오류가 있을 수 있습니다. 내용이 분명하지 않으면 [영어 가이드](USER-GUIDE.md)를 확인하세요. 오류를 발견하면 [GitHub 이슈](https://github.com/shinplaster/IceScreenTouch/issues)로 알려 주세요. 이슈는 누구나 볼 수 있으므로 개인 정보는 적지 마세요.*

IceScreen Touch를 사용하면 Windows PC에 미러링된 화면에서 마우스와 키보드로 iPhone을 조작할 수 있습니다. PC가 Bluetooth 터치 입력 장치와 키보드로 동작합니다. 미러링된 화면에서 클릭하고 드래그하면 iPhone에 터치로 전달되고, PC에서 누른 키는 iPhone에 키보드 입력으로 전달됩니다.

**IceScreen Touch는 영상을 직접 수신하지 않습니다.** iPhone 화면을 PC에 표시하려면 별도의 AirPlay 수신 앱이 필요합니다([AirPlay 수신 앱 설치하기](#installing-an-airplay-receiver) 참조). IceScreen Touch는 그 프로그램의 창을 따라갑니다.

## 필요한 것

| 항목 | 조건 |
|---|---|
| PC | Windows 10(버전 2004 이상) 또는 Windows 11, 64비트 |
| Bluetooth | BLE 주변 기기(액세서리 역할)로 작동할 수 있는 어댑터. 지금 PC에 있는 어댑터는 앱을 구매하기 전에 확인할 수 있습니다([PC의 Bluetooth 확인하기](#checking-your-pcs-bluetooth) 참조) |
| iPhone / iPad | iPhone(iOS 26)과 iPad Air(iPadOS 18)에서 테스트했습니다. PC와 같은 네트워크(Wi-Fi)에 연결하세요 |
| AirPlay 수신 앱 | AirPlay를 수신해서 PC에 표시하는 프로그램. 테스트한 앱: 5KPlayer, AirServer, LonelyScreen, Reflector 4, UxPlay(각각 구하는 방법: [AirPlay 수신 앱 설치하기](#installing-an-airplay-receiver)). 다른 수신 앱도 프로세스 이름을 입력하면 따라갈 수 있지만, 아직 테스트하지 않았고 지원하지 않습니다. 수신 앱은 한 번에 하나만 실행하세요. 여러 개가 실행 중이면 iPhone의 목록에 일부 항목이 나타나지 않거나 iPhone이 다른 수신 앱에 연결될 수 있습니다 |

그 밖에 설치할 것은 없습니다. .NET도 필요하지 않습니다.

<a id="checking-your-pcs-bluetooth"></a>
### PC의 Bluetooth 확인하기

IceScreen Touch나 다른 Bluetooth 어댑터를 구매하기 전에, 지금 PC에 있는 Bluetooth를 사용할 수 있는지 다음 두 곳에서 확인하세요.

- **IceScreen Touch의 상태 탭**(무료 체험 중에도 똑같이 표시됩니다): 준비 단계의 1번 “Bluetooth 어댑터”에 초록색 점이 있고 “사용 가능(BLE 주변 기기로 작동할 수 있음)”이라고 표시되면 이 어댑터를 사용할 수 있습니다. 빨간색 점이 있고 “이 PC의 Bluetooth는 BLE 주변 기기(액세서리 역할)로 작동할 수 없습니다”라고 표시되면 지금 있는 Bluetooth로는 IceScreen Touch가 작동하지 않습니다. 초록색이더라도 구매하기 전에 무료 체험에서 iPhone을 페어링하고 터치를 시험해 보세요.
- **Windows의 장치 관리자**(IceScreen Touch를 설치하기 전에도 볼 수 있습니다): “Bluetooth”에서 PC의 Bluetooth 어댑터 속성을 여세요. “세부 정보”(Details) 탭의 “속성” 목록에서 Bluetooth 저전력 주변 기기 역할의 지원 여부를 나타내는 항목(영어 이름은 “Bluetooth radio supports Low Energy Peripheral Role”)을 선택하세요. 이 어댑터를 사용할 수 있으면 값이 `<true>`로 표시됩니다(Windows 11에서 확인). 이 속성을 찾을 수 없으면 IceScreen Touch의 **상태** 탭에서 확인하세요.

페어링과 터치는 Windows 11 PC에 내장된 Intel Bluetooth로만 테스트했습니다. **시중의 USB 어댑터 중에서 작동이 확인된 것은 없습니다.** “Bluetooth 5.0”과 같은 버전만으로는 어댑터가 주변 기기로 작동할 수 있는지 알 수 없습니다.

IceScreen Touch는 Windows의 기본 Bluetooth 어댑터를 사용하며, 다른 어댑터를 선택하는 설정은 없습니다. USB 어댑터를 시험하려면 장치 관리자에서 내장 Bluetooth를 사용 안 함으로 바꾸고 USB 어댑터를 꽂은 다음, **상태** 탭에서 **다시 시작**을 클릭해 1번 단계를 다시 확인하세요. 내장 Bluetooth로 연결한 마우스나 키보드는 작동하지 않게 되므로, 먼저 다른 것(유선 제품 등)을 준비하세요. USB 어댑터가 작동하지 않으면 뽑고 내장 Bluetooth를 다시 사용으로 바꾸세요.

## 설치하기

Microsoft Store에서 IceScreen Touch를 설치하세요. Microsoft Store 버전은 서명되어 있고 자동으로 업데이트됩니다.

Microsoft Store 버전은 7일 동안 무료로 체험할 수 있으므로, 구매하기 전에 PC의 Bluetooth로 작동하는지 확인할 수 있습니다. 무료 체험 중에 AirPlay 수신 앱도 시험해 보고 함께 사용할 앱을 고를 수 있습니다([AirPlay 수신 앱 설치하기](#installing-an-airplay-receiver) 참조). IceScreen Touch는 Microsoft Store의 유료 앱입니다(가격은 Store 페이지에 표시됩니다).

- **무료 체험 중**: **상태** 탭 맨 위에 “무료 체험: 6일 남음(11월 16일 오후 9:24까지)”처럼 남은 기간이 **구매** 버튼과 함께 표시됩니다. **정보** 탭에는 “라이선스: 무료 체험(…까지)”이라고 표시됩니다.
- **무료 체험이 끝나면**: IceScreen Touch가 연결을 중지하고, **상태** 탭에 “무료 체험이 끝났습니다”라는 문구가 **구매** 버튼과 함께 표시됩니다.
- **구매하기**: **구매**를 클릭하세요. 구매는 Microsoft Store 창에서 진행됩니다. 구매하면 IceScreen Touch를 다시 시작하지 않아도 바로 다시 작동하고, **정보** 탭에 “라이선스: 구매함”이라고 표시됩니다.

소스 코드로 직접 빌드할 수도 있습니다(GitHub 저장소의 README 참조). 직접 빌드한 프로그램은 `IceScreenTouch.exe` 파일 하나이며 코드 서명이 없습니다.

- 처음 열 때 Windows가 “Windows의 PC 보호”(Windows protected your PC)라는 창을 표시할 수 있습니다. “추가 정보”를 클릭한 다음 “실행”을 클릭하세요.
- **스마트 앱 컨트롤이 켜진** Windows 11 PC에서는 서명되지 않은 프로그램을 시작할 수 없습니다(Windows 보안 > 앱 및 브라우저 컨트롤 > 스마트 앱 컨트롤 참조).
- 회사 PC에서는 관리자의 정책으로 차단될 수 있습니다.

직접 빌드한 프로그램에는 라이선스 확인과 무료 체험이 없습니다(**정보** 탭에 “라이선스: 직접 빌드(라이선스 확인 없음)”이라고 표시됩니다).

<a id="installing-an-airplay-receiver"></a>
## AirPlay 수신 앱 설치하기

IceScreen Touch는 영상을 수신하지 않습니다. 별도의 프로그램인 AirPlay 수신 앱이 iPhone 화면을 PC에 표시하고, IceScreen Touch는 그 창을 따라갑니다. 아래의 처음 설정을 시작하기 전에 수신 앱을 하나 설치하세요.

**이 목록에 대하여**

- IceScreen Touch는 이 프로그램들의 개발사와 아무런 관계가 없습니다. 개발사로부터 추천 수수료나 그 밖의 어떤 대가도 받지 않습니다.
- 프로그램은 이름순으로 나와 있습니다. 순서는 순위를 뜻하지 않습니다.
- 링크는 모두 개발사의 공식 사이트로 연결됩니다. 가격과 조건은 2026년 11월에 공식 사이트에 표시된 내용입니다. 바뀔 수 있으므로 다운로드하거나 구매하기 전에 공식 사이트를 확인하세요.
- 각 프로그램은 별개의 제품이며 라이선스, 약관, 지원도 각각 다릅니다. 이름은 각 소유자의 상표입니다.
- Windows 11과 iPhone 15 Pro에서 테스트했습니다. 다른 환경에서는 테스트하지 않았습니다.

**모든 수신 앱에 해당하는 내용**

- 수신 앱은 한 번에 **하나만** 실행하세요. 여러 개를 함께 실행하면 서로 방해할 수 있고, 작동을 보장할 수 없습니다. 한 테스트에서 UxPlay를 LonelyScreen, Reflector 4와 함께 실행했더니 iPhone의 화면 미러링 목록에 “LonelyScreen”과 PC 이름만 나타났습니다. UxPlay의 이름은 다른 두 앱을 닫을 때까지 나타나지 않았습니다.
- iPhone과 PC는 같은 네트워크에 있어야 합니다.
- 수신 앱마다 iPhone의 목록(제어 센터 > 화면 미러링)에 각각의 항목이 표시됩니다. 그 이름은 아래의 각 앱 설명에 있습니다.
- IceScreen Touch의 **상태** 탭에 있는 “이 PC의 AirPlay 수신 앱”에 이 PC의 수신 앱이 표시됩니다. 기본 설치 폴더에 설치된 앱과 실행 중인 앱이 표시됩니다. **시작**을 클릭해 앱을 시작한 다음 **사용**을 클릭하면 IceScreen Touch가 그 앱을 따라갑니다(IceScreen Touch가 세션을 다시 시작합니다). 목록은 자동으로 업데이트되며, **다시 찾기**를 클릭해도 됩니다. 다른 폴더에 설치한 수신 앱은 실행 중일 때만 나타납니다. 목록 아래의 **수신 앱 설치 방법**을 클릭하면 GitHub에 있는 이 장이 IceScreen Touch의 표시 언어로 열립니다.
- Microsoft Store에서 설치한 AirServer는 IceScreen Touch **0.2.0 이상**에서만 따라갈 수 있습니다. 0.2.0부터는 5KPlayer와 Reflector 4도 수신 앱 목록에 있고, 화면 위에서 드래그해도 두 앱의 창이 움직이지 않습니다.

**한눈에 보기**

수신 앱 이름을 누르면 개발사의 공식 사이트로 연결됩니다.

| 수신 앱 | 개발사 | 비용(공식 사이트, 2026년 11월) | 체험판 | 테스트한 버전 | 설치 방법 | 참고 |
|---|---|---|---|---|---|---|
| [5KPlayer](https://www.5kplayer.com/) | DearMob / Digiarty | 무료 | 해당 없음(무료) | 6.11 | 공식 사이트의 설치 프로그램 | 시작할 때 무료 등록 창이 표시됩니다. 등록하지 않고 창을 닫아도 미러링이 작동했습니다 |
| [AirServer](https://www.airserver.com/) | App Dynamic | PC 한 대에 미화 19.99달러([개인용 라이선스](https://airserver.com/Buy/Consumer)) | Microsoft Store 에디션은 처음 시작할 때 “Your AirServer trial will expire in 31 days”라는 문구와 “Continue Trial” 버튼을 표시합니다 | Microsoft Store 에디션: 2025.2.20<br>설치 프로그램 에디션(AirServer Universal): 5.7.2 | Microsoft Store 에디션, 또는 winget으로 설치하는 설치 프로그램 에디션 | 두 가지 에디션(Microsoft Store와 설치 프로그램)이 있으며, IceScreen Touch에는 “AirServer” 하나로 표시됩니다 |
| [LonelyScreen](https://www.lonelyscreen.com/) | IMTIGER Technologies | 1년에 미화 19.95달러(Personal Use, 연간 구독) | [다운로드 페이지](https://www.lonelyscreen.com/download.html)에서 무료 체험판을 다운로드할 수 있습니다 | 1.2.16 | 공식 사이트의 작은 다운로드 프로그램 | 처음 시작할 때 방화벽 알림이 표시됩니다 |
| [Reflector 4](https://www.airsquirrels.com/reflector) | Squirrels | 공식 제품 페이지에 표시되어 있지 않음 | 7일. 구매할 때까지 화면에 겹쳐서 “TRIAL MODE” 워터마크가 표시됩니다([체험판 페이지](https://www.airsquirrels.com/reflector/try)) | 4.1.3 | 공식 사이트의 설치 프로그램 또는 winget | “Show Frame”을 한 번 꺼야 합니다(아래 참조) |
| [UxPlay](https://github.com/FDH2/UxPlay) | UxPlay 프로젝트 | 무료(오픈 소스, GPLv3) | 해당 없음 | 커밋 `b1be2bd`의 소스(UxPlay 1.74) | 소스 코드로 직접 빌드 | 직접 빌드할 수 있는 분을 위한 앱입니다 |

### 5KPlayer

1. Windows용 다운로드 페이지 <https://www.5kplayer.com/5kplayer-download-windows.htm>를 열고 설치 프로그램(`5kplayer-64bit.exe`, Digiarty Software, Inc. 서명)을 다운로드해 실행하세요.
2. 처음 시작하면 5KPlayer가 국가, 이름, 이메일 주소를 묻는 무료 등록 창을 표시합니다. 등록하지 않고 창을 닫아도 미러링이 작동했습니다.
3. iPhone의 화면 미러링에 나타나는 항목은 “5KPlayer-” 뒤에 PC 이름이 붙은 것입니다.
4. IceScreen Touch의 **상태** 탭 목록에 “5KPlayer”가 나타납니다. **시작**을 클릭하면 5KPlayer가 시작됩니다. 화면은 5KPlayer가 시작하는 별도의 프로그램 `Airplay.exe`가 표시합니다(5KPlayer를 닫으면 함께 종료됩니다). 미러링 창은 미러링을 시작하면 열리고 미러링이 끝나면 닫힙니다. **사용**을 클릭하세요.
5. 미러링 창에는 제목 표시줄이 없습니다. IceScreen Touch로 iPhone을 조작하는 동안에는 화면을 드래그해도 창이 움직이지 않습니다. 드래그는 iPhone으로 전달되므로 쓸어넘기기가 작동합니다. 창을 옮기려면 **Alt**를 누른 채 드래그하세요.

### AirServer

1. 두 가지 에디션 중 하나를 설치하세요. 둘 다 테스트했습니다.
   - **Microsoft Store 에디션**: “AirServer Windows Desktop Edition”을 검색하세요(Store 제품 ID 9NBLGGH52639). 공식 다운로드 페이지 <https://www.airserver.com/download>는 Windows 10 사용자를 Microsoft Store로 안내합니다. 이 에디션에는 IceScreen Touch 0.2.0 이상이 필요합니다.
   - **설치 프로그램 에디션**(AirServer Universal): `winget install --id AppDynamic.AirServer -e`로 설치하세요.
2. Microsoft Store 에디션은 처음 시작할 때 “Continue Trial” 버튼이 있는 체험판 화면을 표시합니다. AirServer를 시험해 보려면 이 버튼을 선택하세요.
3. iPhone의 화면 미러링에 나타나는 항목은 PC 이름입니다.
4. IceScreen Touch에는 두 에디션이 “AirServer” 한 줄로 표시됩니다. **사용**을 클릭하세요.

### LonelyScreen

1. [다운로드 페이지](https://www.lonelyscreen.com/download.html)에서 `lonelyscreen-win-installer.exe`(작은 다운로드 프로그램)를 다운로드해 실행하세요. LonelyScreen은 `C:\Program Files (x86)\LonelyScreen`에 설치됩니다.
2. 처음 시작할 때 Windows가 액세스를 허용할지 묻는 방화벽 알림을 표시합니다. 허용하세요.
3. iPhone의 화면 미러링에 나타나는 항목은 “LonelyScreen”입니다.
4. IceScreen Touch의 **상태** 탭 목록에 “LonelyScreen”이 나타납니다. **시작**을 클릭한 다음 **사용**을 클릭하세요.
5. LonelyScreen과 관련된 두 가지 내용(화면 깜박임, 방화벽에 의해 차단되었다는 메시지)은 [문제 해결](#troubleshooting)에 있습니다.

<a id="reflector-4"></a>
### Reflector 4

1. [체험판 페이지](https://www.airsquirrels.com/reflector/try)에서 체험판을 다운로드하고 설치 프로그램을 실행하세요. `winget install --id Squirrels.Reflector.4 -e`로 설치할 수도 있습니다.
2. 설치 프로그램이 방화벽 규칙을 직접 만듭니다. 처음 시작할 때 알림은 표시되지 않았습니다.
3. iPhone의 화면 미러링에 나타나는 항목은 PC 이름입니다.
4. IceScreen Touch의 **상태** 탭 목록에 “Reflector 4”가 나타납니다. **시작**을 클릭한 다음 **사용**을 클릭하세요. 미러링 창은 따로 열리고(제목은 “Reflector 4 - ” 뒤에 기기 이름이 붙은 것입니다) 미러링이 끝나면 닫힙니다.
5. **기기 프레임을 한 번 끄세요.** Reflector 4는 기본적으로 화면 둘레에 기기 모양의 프레임을 그립니다. 프레임이 표시되어 있으면 IceScreen Touch가 프레임도 화면의 일부로 보기 때문에, 클릭한 곳에서 벗어난 위치에 탭이 닿을 수 있습니다. 미러링하는 동안 미러링 창 아래 막대의 톱니바퀴 아이콘(또는 작은 Reflector 창에서 기기 이름이 있는 줄의 드롭다운 메뉴)에서 설정을 열고 “Frame”을 선택한 다음 “Show Frame”의 선택을 해제하세요. 이 설정은 저장됩니다.
6. Reflector 4는 미러링 창을 드래그하면 창이 움직입니다. IceScreen Touch(0.2.0 이상)는 화면 위의 드래그를 Reflector 4에 전달하지 않고 iPhone으로 보내므로, 창은 그대로 있고 쓸어넘기기가 작동합니다. 창을 옮기려면 **Alt**를 누른 채 드래그하세요.

### UxPlay(직접 빌드할 수 있는 분)

1. UxPlay는 소스 코드로 직접 빌드합니다. 방법은 [Building UxPlay on Windows](BUILD-UXPLAY.md)(영어)에 있습니다.
2. 처음 시작할 때 Windows가 `uxplay.exe`에 대한 방화벽 알림을 표시합니다. 허용하세요. 허용하지 않으면 Windows가 차단 규칙을 만들어서 iPhone이 연결할 수 없습니다.
3. iPhone의 화면 미러링에 나타나는 항목은 IceScreen Touch의 **설정** 탭에서 정한 **AirPlay 이름**입니다(기본값은 “IceScreen Touch”).
4. IceScreen Touch가 UxPlay를 직접 시작할 수 있습니다. **설정** 탭에서 “UxPlay 시작”을 선택하고 `uxplay.exe`의 위치를 지정하세요(자세한 내용은 빌드 안내에 있습니다). 그러면 지연 시간을 줄이는 디코더 옵션을 IceScreen Touch가 자동으로 추가합니다.

## 처음 설정

1. AirPlay 수신 앱을 설치하고 시작하세요([AirPlay 수신 앱 설치하기](#installing-an-airplay-receiver) 참조). 하나만 실행하세요.
2. IceScreen Touch를 시작하세요. **상태** 탭 맨 위에 현재 상태(예: “준비되었습니다”, “iPhone 연결을 기다리는 중”)와 다음에 할 일이 표시되고, 그 아래에 번호가 붙은 **준비** 단계가 표시됩니다. 모든 단계에 초록색 점이 표시될 때까지 위에서부터 차례로 진행하세요. 이 PC에서 찾은 AirPlay 수신 앱은 “이 PC의 AirPlay 수신 앱”에 표시됩니다(수신 앱과 관련해 할 일이 있으면 자동으로 펼쳐집니다). 설치한 수신 앱에서 **사용**을 클릭하세요.
3. **Bluetooth**: iPhone에서 설정 > Bluetooth를 열고 이 PC의 이름을 선택하세요. 처음에는 페어링을 확인해 주세요. 그다음부터는 자동으로 연결됩니다. 목록에 이 PC의 이름이 두 번 표시될 수 있습니다. 하나만 페어링하면 터치가 전달되지 않으므로 둘 다 선택해서 페어링하세요.
4. **확대/축소**: iPhone에서 설정 > 손쉬운 사용 > 확대/축소를 켜세요(화면을 확대할 필요는 없습니다). **확대/축소가 꺼져 있으면 터치가 전달되지 않습니다.**
5. **화면 미러링**: iPhone에서 제어 센터를 열고 화면 미러링을 탭한 다음 수신 앱의 항목을 선택하세요(수신 앱마다 표시되는 이름은 위의 각 앱 설명에 있습니다).
6. 미러링된 화면을 클릭하세요. iPhone이 반응하면 완료된 것입니다.

터치가 전달되지 않으면 **테스트** 탭의 **터치 테스트**로 확인하세요(확대/축소 단계에 이 탭으로 이동하는 버튼이 있습니다). 먼저 버튼을 클릭한 다음, 표시되는 URL을 iPhone의 Safari에서 여세요.

**화면의 모양**(iPhone, 홈 버튼이 있는 iPhone, iPad)은 기기가 Bluetooth로 알려 줍니다. **설정** 탭의 “미러링하는 기기의 화면”은 기본적으로 “자동”입니다. AirServer와 LonelyScreen처럼 화면 크기를 알려 주지 않는 수신 앱에서는 IceScreen Touch가 창 안에서 그 모양의 화면을 찾습니다. IceScreen Touch가 모르는 모델에서 터치가 다른 위치에 닿으면 여기에서 모양을 직접 선택하세요.

**여러 기기가 연결되어 있으면**(예: iPhone과 iPad) 터치와 키는 그중 한 대에만 전달됩니다. 미러링 창에 표시된 기기로 전달되고, IceScreen Touch가 어느 기기인지 알 수 없으면 마지막에 연결된 기기로 전달됩니다. **상태** 탭의 “입력 대상”에 어느 기기인지와 그 이유가 표시되며, 기기를 직접 선택할 수도 있습니다(되돌리려면 “자동”을 선택하세요). 미러링 창에 표시된 기기는 이름으로 알아봅니다. 로마자나 숫자가 하나도 없는 이름(예: 모두 한글이나 일본어인 이름)은 IceScreen Touch가 UxPlay를 직접 시작한 경우에만 알아볼 수 있습니다.

## 조작 방법

| 마우스 또는 키 | iPhone에서 |
|---|---|
| 왼쪽 클릭, 왼쪽 드래그 | 탭, 쓸어넘기기(한 손가락) |
| Ctrl + 왼쪽 드래그 | 핀치(두 번째 손가락이 화면 가운데를 기준으로 첫 번째 손가락과 대칭으로 움직입니다) |
| Alt + 클릭 또는 드래그 | iPhone으로 보내지 않고 수신 앱에 전달합니다(창을 옮길 때 등). 모든 수신 앱에서 작동합니다(IceScreen Touch 0.2.0 이상) |
| 오른쪽 클릭 | 길게 누르기(누른 채 드래그할 수도 있습니다) |
| 휠 | 스크롤(Shift를 누르면 가로 방향) |
| Home 키 | 홈 화면으로 이동(홈 버튼에 해당하는 키를 보냅니다) |
| Ctrl + R | 기기를 돌렸는데 터치가 반대쪽에 닿을 때 누르세요(가로에서는 90° ⇄ 270°, 세로에서는 0° ⇄ 180°) |
| 그 밖의 키 | iPhone에 입력됩니다(다음 절) |

키는 미러링 창이 앞에 있을 때만 작동합니다. iPhone을 가로로 돌리면 IceScreen Touch는 두 가지 가로 방향 중 어느 쪽인지 알 수 없습니다. 터치가 반대쪽에 닿으면 Ctrl + R을 누르세요(또는 **상태** 탭에서 “회전 전환”을 클릭하세요). iPad를 세로로 거꾸로 들었을 때도 터치가 반대로 됩니다. 세로 방향에서 Ctrl + R을 누르면 0° ⇄ 180°로 전환됩니다(180°는 저장되지 않으며, 세션이 다시 시작되면 0°로 돌아갑니다).

Reflector 4와 5KPlayer는 원래 화면을 드래그하면 창이 움직입니다. IceScreen Touch는 이 드래그를 iPhone으로 보내므로, 이 수신 앱들의 창을 옮기려면 Alt를 누른 채 드래그하세요.

## 문자 입력

미러링 창이 앞에 있는 동안 PC에서 누른 키가 iPhone에 전달됩니다(iPhone에는 Bluetooth 키보드로 보입니다). 먼저 미러링 창에서 iPhone의 입력란을 클릭하세요. 화면 키보드는 사라지지 않으므로 손가락으로도 계속 입력할 수 있습니다.

| PC의 키 | iPhone에서 |
|---|---|
| 글자, 숫자, 기호, Enter, Backspace, Tab, Esc, 화살표, Delete | 그대로 |
| Ctrl + 키 | ⌘ + 키(Ctrl+A는 전체 선택, Ctrl+C / Ctrl+V는 복사와 붙여넣기, Ctrl+Z는 실행 취소) |
| Ctrl + Space, Zenkaku/Hankaku(일본어 키보드의 전각/반각 키) | 입력 언어 전환(예: 영어 ⇄ 일본어. 한국어는 아래를 참조하세요) |
| AltGr + 키, 또는 악센트 키(´, ^ 등)를 누른 다음 글자 키 | PC에서 입력되는 문자(예: @, €, é). “기기의 키보드 배열”에서 선택한 배열에 그 문자가 있을 때 입력됩니다(IceScreen Touch 0.6.0 이상, [기기의 키보드 배열](#keyboard-layout-on-the-device) 참조) |
| 그 밖에 Alt 또는 Windows 키와 함께 누르는 키, F1–F12, 볼륨 키와 미디어 키 | 보내지 않습니다. Windows에서 사용합니다(Alt+Tab 등) |

- **일본어**: iPhone의 설정 > 일반 > 키보드 > 키보드에서 “**일본어 - 로마자**”(영어로는 “Japanese – Romaji”) 키보드를 추가하세요. “일본어 - 가나”(“Japanese – Kana”) 키보드만 있으면 하드웨어 키보드에서 로마자가 그대로 입력됩니다. Ctrl+Space로 “일본어 - 로마자” 키보드로 전환하고 로마자로 입력한 다음, 스페이스 바를 눌러 변환하고 Enter로 확정하세요. 변환은 iPhone이 합니다. 추가한 키보드가 차례로 바뀌므로, 일본어로 바뀌지 않았으면 Ctrl+Space를 다시 누르세요.
- **한국어**: iPhone의 설정 > 일반 > 키보드 > 키보드에서 한국어 키보드를 추가하세요. 화면 키보드의 지구본 키를 길게 누르고 한국어를 선택하세요. 입력한 글자는 iPhone이 한글로 조합합니다(PC는 영어 키보드 배열로 테스트했습니다). **한글과 영문을 전환할 때도 같은 지구본 키를 사용**해서 한국어 또는 영어를 선택하세요. 그래도 이전 언어의 글자가 입력되면 사용 중인 앱을 종료했다가 다시 여세요(방법은 [기기의 키보드 배열](#keyboard-layout-on-the-device)의 3번에 있습니다). 한글과 영문을 전환할 때 Ctrl+Space를 사용하지 마세요. 누르면 글자가 조합되지 않고 하나씩 입력됩니다(ㅇㅏㄴㄴㅕㅇ). 다시 누르면 원래대로 돌아갑니다.
- **기호**: PC의 키보드가 US 배열이든 일본어(JIS) 배열이든, PC에서 입력한 기호가 그대로 입력됩니다. 다만 iPhone에서 한국어를 선택했을 때는 `` ` `` 키를 누르면 ₩이 입력됩니다. iPhone에서 독일어 또는 스페인어 키보드를 선택했다면, 먼저 IceScreen Touch에서 그 배열을 선택하세요(0.6.0 이상, [기기의 키보드 배열](#keyboard-layout-on-the-device) 참조).
- **iPad의 전체 키보드 접근**: 이 기능이 켜져 있으면 스페이스 바와 화살표 키가 작동하지 않습니다(iPad가 이 키들을 직접 사용합니다). 설정 > 손쉬운 사용 > 키보드 및 입력(iPadOS 18에서는 “키보드”)에서 끄세요.
- **다른 프로그램에서 입력할 때**: 키는 미러링 창이 앞에 있을 때만 전달됩니다. 미러링 창이 앞에 있어도 키를 PC에서 사용하려면 **설정** 탭에서 “미러링 창에서 누른 키를 기기로 보내기”를 끄세요(Home 키와 Ctrl+R은 계속 작동합니다).

<a id="keyboard-layout-on-the-device"></a>
### 기기의 키보드 배열

이 설정은 IceScreen Touch 0.6.0 이상에 있습니다. iPhone에서 영어, 일본어, 한국어 키보드만 사용하고 기호가 올바르게 입력된다면 기본값인 US로 두세요.

iPhone은 iPhone에서 선택한 키보드 언어의 배열에 따라 PC의 키를 읽습니다. 그래서 IceScreen Touch가 그 배열을 알아야 합니다. 서로 맞지 않으면 기호와 일부 글자가 다른 문자로 입력됩니다. 예를 들어 설정이 US이고 iPhone의 키보드가 독일어이면 y와 z가 서로 바뀝니다. iPad도 마찬가지입니다.

| iPhone의 키보드 언어 | “기기의 키보드 배열” |
|---|---|
| 영어, 일본어, 한국어 | US(영어, 일본어, 한국어) |
| 독일어 | 독일어 |
| 스페인어(스페인) | 스페인어(스페인) |
| 스페인어(멕시코) | 스페인어(멕시코). `<`와 `>`는 입력할 수 없습니다. 이 배열에는 해당하는 키가 없습니다 |

영어(영국)나 다른 중남미 국가의 스페인어 등 그 밖의 키보드는 테스트하지 않았습니다.

1. iPhone의 화면 키보드에서 지구본 키를 길게 누르고 언어를 선택하세요. 목록에 없으면 먼저 설정 > 일반 > 키보드 > 키보드에서 추가하세요.
2. IceScreen Touch의 **설정** 탭에 있는 “기기의 키보드 배열”에서 배열을 선택하고 “저장 및 적용”을 클릭하세요.
3. 그래도 이전 언어의 문자가 입력되면 iPhone에서 사용 중인 앱을 종료했다가 다시 여세요. 앱 전환기를 열고 앱을 위로 쓸어 올린 다음 다시 시작하면 됩니다. Safari에서는 이 작업이 필요할 때가 있었습니다. iPhone의 메모 앱에서는 이 작업 없이도 영어에서 한국어로 바뀌었습니다. 다른 앱은 테스트하지 않았습니다.

이 설정은 자동으로 바뀌지 않습니다. iPhone에서 다른 키보드 언어를 선택하거나, 다른 언어를 사용하는 다른 기기를 조작할 때는 다시 선택하세요. 선택한 배열에 없는 문자는 입력할 수 없습니다. 예를 들어 US에서는 ä 키를 눌러도 iPhone에 아무것도 입력되지 않고, ´ 다음에 e를 누르면 e만 입력됩니다. 서로 맞는지 확인하려면 [테스트 탭](#the-test-tab)의 **키 입력 테스트**를 사용하세요.

<a id="the-test-tab"></a>
## 테스트 탭

iPhone의 Safari에서 테스트 페이지를 열면 IceScreen Touch로 다음 항목을 확인하고 측정할 수 있습니다. **먼저 버튼을 클릭하세요.** 페이지는 버튼을 클릭한 때부터 측정이 끝날 때까지만 열 수 있습니다. 페이지가 열릴 때까지 주소가 담긴 **QR 코드**가 표시됩니다. iPhone 카메라로 QR 코드를 비추고 나타나는 링크를 탭하면 Safari에서 페이지가 열립니다(주소를 입력할 필요가 없습니다). iPhone이 페이지에 접속하려면 페이지의 포트(TCP 8000)가 방화벽에서 허용되어 있어야 합니다. Microsoft Store 버전은 설치할 때 자동으로 허용합니다. 직접 빌드한 프로그램에서는 “방화벽 설정(관리자)”을 한 번 클릭하세요. 같은 네트워크에서만 이 포트에 접속할 수 있도록 허용합니다(Windows가 권한을 묻습니다).

- **터치 테스트**: 9곳의 탭, 쓸어넘기기, 핀치가 iPhone 화면에 1:1로 닿는지 확인합니다.
- **스크롤 측정**: 휠로 얼마나 멀리, 얼마나 부드럽게 스크롤되는지 측정합니다.
- **지연 시간 측정**: 누른 때부터 PC 화면에 반응이 나타날 때까지의 시간을 터치 부분과 화면 부분으로 나누어 측정합니다. 측정하는 동안 미러링 창을 가리지 마세요.
- **키 입력 테스트**: 페이지의 입력란에 입력한 글자, 숫자, 기호, Enter, 화살표, Backspace, ⌘A / ⌘C / ⌘V가 올바르게 전달되는지 확인합니다. 먼저 iPhone에서 입력에 사용할 키보드 언어를 선택하고, 0.6.0 이상에서는 [기기의 키보드 배열](#keyboard-layout-on-the-device)도 여기에 맞추세요. US이면 테스트할 때 일본어나 한국어가 아니라 영어를 선택하세요(0.5.1 이하에서는 항상 영어). 키보드 언어를 독일어, 스페인어, 한국어로 바꿨거나 이 중 하나에서 다른 언어로 바꿨다면 Safari를 종료했다가 다시 여세요. 그런 다음 페이지를 열고 **입력란을 탭해서 커서를 넣으세요**(그러면 테스트가 시작됩니다). 0.6.0부터는 전달된 문자가 선택할 수 있는 다른 배열과 맞으면 어느 배열인지 알려 줍니다. 스페이스 바와 화살표만 전달되지 않으면 전체 키보드 접근을 끄라고 안내합니다. 이 테스트는 일본어 변환과 한글 조합은 확인하지 않습니다.

## 설정과 로그

- 설정: 데이터 폴더의 `settings.json`에 저장됩니다(**설정** 탭에서 변경하세요). 데이터 폴더는 `%LOCALAPPDATA%\IceScreenTouch`입니다. Microsoft Store 버전에서는 이 폴더가 앱의 패키지 폴더 안(`%LOCALAPPDATA%\Packages\` 아래)에 있을 수도 있습니다. 데이터 폴더가 아직 없으면 Windows가 저장 위치를 그쪽으로 바꾸기 때문입니다. 이 경우 Microsoft Store 버전과 직접 빌드한 프로그램의 설정은 따로 저장됩니다. **정보** 탭에서 폴더를 확인하고 열 수 있습니다.
- 언어: IceScreen Touch는 영어와 일본어로 사용할 수 있으며, 0.6.0부터는 독일어, 스페인어, 한국어로도 사용할 수 있습니다. Windows 표시 언어를 따르고, 그 밖의 언어일 때는 영어로 표시됩니다. **설정** 탭의 “언어(Language)”에서 직접 선택할 수도 있습니다. 바꾼 언어는 다음에 IceScreen Touch를 시작할 때 적용됩니다.
  - IceScreen Touch와 가이드의 독일어, 스페인어, 한국어 텍스트는 AI가 번역한 것이어서 오류가 있을 수 있습니다. 오류를 발견하면 [GitHub 이슈](https://github.com/shinplaster/IceScreenTouch/issues)로 알려 주세요. 이슈는 누구나 볼 수 있으므로 개인 정보는 적지 마세요. IceScreen Touch가 이 언어 중 하나로 표시될 때는 **설정** 탭에 번역 오류를 알리는 버튼도 있습니다.
- 밝게 또는 어둡게: IceScreen Touch는 Windows 앱 모드를 따릅니다. **설정** 탭의 “화면 색(밝게 / 어둡게)”에서 “밝게” 또는 “어둡게”를 선택할 수도 있습니다. “저장 및 적용”을 클릭하면 바로 바뀝니다.
- 로그: 데이터 폴더의 `logs\`에 있습니다(**로그** 탭의 “로그 폴더 열기”).
- 자동화 API: **설정** 탭에 펼치고 접을 수 있는 “자동화 API” 영역이 있으며, **기본적으로 꺼져 있습니다**. 켜면 이 PC의 스크립트와 AI 에이전트가 연결된 iPhone 또는 iPad를 마우스와 키보드로 조작할 때처럼 조작할 수 있습니다(탭, 쓸어넘기기, 문자 입력, 미러링 창의 화면 캡처, 화면의 텍스트 읽기). 이 PC의 프로그램만 연결할 수 있으며, 이 영역에 표시되는 토큰이 필요합니다. 스크립트는 기기에서 직접 할 수 있는 모든 일을 할 수 있으므로, 신뢰하는 스크립트를 사용할 때만 켜세요. 구매한 Microsoft Store 버전과 직접 빌드한 프로그램에서는 제한 없이 사용할 수 있습니다. 무료 체험에서는 체험 기간 전체에 대해 한도가 있습니다. 조작(탭, 쓸어넘기기, 키, 홈 등) 300회, 화면 캡처 또는 텍스트 읽기 300회까지이며, WebSocket 연결은 최대 5분 동안 유지됩니다. 사용한 횟수는 다시 채워지지 않습니다. API가 켜져 있는 동안 남은 횟수가 **상태** 탭과 이 영역의 스위치 아래에 표시됩니다. IceScreen Touch를 구매하면 한도가 없어집니다. 무료 체험이 끝난 뒤나 Microsoft Store 라이선스를 확인할 수 없는 동안에는 API가 작동하지 않습니다. 설정하고 사용하는 방법: [자동화 API 안내](https://github.com/shinplaster/IceScreenTouch/blob/main/docs/API.md)(영어)
  - 문자 입력: IceScreen Touch 0.6.0부터는 스크립트가 입력하는 텍스트도 “기기의 키보드 배열”을 따릅니다.
  - 화면의 텍스트(OCR): 스크립트가 기기 화면의 텍스트를 읽고, 텍스트를 찾거나 나타날 때까지 기다리고, 화면 캡처에서 위치를 알아내지 않아도 “Wi-Fi”처럼 텍스트를 지정해서 탭할 수 있습니다. 함께 제공되는 Python 클라이언트와 MCP 서버로도 할 수 있습니다.
  - 텍스트는 Windows에 내장된 OCR(Windows.Media.Ocr)로 이 PC에서 인식합니다. IceScreen Touch는 텍스트를 인식하기 위해 네트워크에 연결하지 않습니다. 텍스트는 요청한 프로그램에만 전달되며 IceScreen Touch는 저장하지 않습니다. 화면 캡처와 마찬가지로, 텍스트를 읽고 나면 매번 약 2초 동안 Windows가 수신 앱 창 둘레에 색 테두리를 표시합니다. 함께 제공되는 MCP 서버를 AI 에이전트와 사용하면, 읽은 텍스트는 화면 캡처와 마찬가지로 사용 중인 AI 서비스로 전송됩니다.
  - 읽을 수 있는 언어는 Windows에 설치된 OCR 언어입니다. 상태 API(`GET /v1/status`의 `ocr.languages`)에서 목록을 볼 수 있습니다.
  - 팁: 홈 화면에서 앱 이름을 탭하면 앱이 열리지 않습니다(iOS는 아이콘을 탭해야 앱을 엽니다). 자동화 API 안내에 설명된 `offset`으로 탭 위치를 아이콘으로 옮기세요.
- 버전과 라이선스: **정보** 탭에 있습니다(버전, 지금 사용하는 앱이 무료 체험인지, 구매한 것인지, 직접 빌드한 것인지 알려 주는 “라이선스:” 줄, 오픈 소스 라이선스, 타사 소프트웨어, 데이터 폴더). 문제를 알릴 때는 “버전 정보 복사”로 복사한 텍스트를 붙여넣으세요.
- 이 가이드: **정보** 탭의 **가이드**를 클릭하면 GitHub에서 IceScreen Touch의 표시 언어로 열립니다.
- 환경 변수 `ICESCREENTOUCH_DATA_DIR`로 설정과 로그를 저장할 폴더를 바꿀 수 있습니다.

<a id="troubleshooting"></a>
## 문제 해결

| 문제 | 확인할 내용 |
|---|---|
| “Bluetooth 어댑터”가 빨간색입니다 | 괄호 안에 “Bluetooth 어댑터 없음”이라고 표시되면 어댑터를 찾지 못한 것입니다. 장치 관리자에서 어댑터가 사용 안 함으로 되어 있지 않은지 확인하고, 사용으로 바꾼 뒤 **다시 시작**을 클릭하세요. 그렇지 않고 “BLE 주변 기기(액세서리 역할)로 작동할 수 없습니다”라고 표시되면 지금 있는 Bluetooth로는 IceScreen Touch가 작동하지 않습니다. 두 경우 모두 USB 어댑터를 추가한다고 반드시 작동하는 것은 아닙니다. 구매하기 전에 [PC의 Bluetooth 확인하기](#checking-your-pcs-bluetooth)를 읽어 보세요. “HID 서비스를 게시하지 못했습니다”라고 표시되면 실행 중인 다른 IceScreen Touch를 종료한 다음 **다시 시작**을 클릭하세요 |
| iPhone의 Bluetooth 목록에 PC가 나타나지 않습니다 | IceScreen Touch가 실행 중인가요? BLE HID 서비스를 게시하는 다른 프로그램(예: 이전 버전의 IceScreen Touch)이 실행 중인가요? |
| 클릭해도 iPhone이 반응하지 않습니다 | iPhone에서 설정 > 손쉬운 사용 > 확대/축소가 켜져 있나요? **상태** 탭의 2번 “iPhone 연결(Bluetooth)”에 초록색 점이 있나요? |
| 터치가 다른 위치에 닿습니다 | 수신 앱이 화면 둘레에 여백을 넣는다면 **설정** 탭에서 “창 안에서 화면 위치 찾기”를 켜세요. 같은 탭의 “미러링하는 기기의 화면”도 확인하세요 |
| 다른 기기가 반응합니다 | **상태** 탭의 “입력 대상”을 확인하고, 필요하면 여기에서 기기를 선택하세요 |
| 기호나 일부 글자가 다른 문자로 입력됩니다(예: y와 z가 서로 바뀜) | IceScreen Touch 0.6.0 이상에서는 iPhone에서 선택한 키보드 언어와 **설정** 탭의 “기기의 키보드 배열”이 맞아야 합니다. 맞는데도 이전 언어의 문자가 입력되면 iPhone에서 사용 중인 앱을 종료했다가 다시 여세요([기기의 키보드 배열](#keyboard-layout-on-the-device) 참조) |
| 스페이스 바와 화살표 키가 작동하지 않습니다(iPad) | 설정 > 손쉬운 사용 > 키보드 및 입력(iPadOS 18에서는 “키보드”)에서 “전체 키보드 접근”을 끄세요 |
| 거꾸로 든 iPad에서 터치가 반대로 됩니다 | 세로 방향일 때 Ctrl + R을 누르세요(또는 “회전 전환”을 클릭하세요) |
| 미러링된 화면이 깜박입니다 | IceScreen Touch는 가끔 수신 앱의 창을 확인합니다. 다른 창이 일부를 가리고 있으면 일부 수신 앱(LonelyScreen)이 깜박입니다. 미러링 창을 가리지 마세요 |
| LonelyScreen에 방화벽에 의해 차단되었다고 표시됩니다 | 미러링이 작동하면 차단된 것이 아닙니다. LonelyScreen은 방화벽 규칙을 로컬 네트워크로 제한한 뒤에도 이렇게 표시합니다 |
| 전에는 작동했는데 이제 연결되지 않습니다 | iPhone에서 설정 > Bluetooth를 열고, 이 PC의 항목에서 “이 기기 지우기”를 탭한 다음 다시 페어링하세요 |
| 업데이트한 뒤 터치도 Home 키도 작동하지 않습니다 | IceScreen Touch는 버전에 따라 iPhone에 다른 입력 장치로 보일 수 있습니다(0.1.0 버전에서는 중간에 Home 키와 키보드가 추가되었습니다). iPhone에서 “이 기기 지우기”로 이 PC를 지우고 다시 페어링하세요. 그래도 작동하지 않으면 Windows의 설정 > Bluetooth 및 장치에서 iPhone도 제거한 다음 다시 페어링하세요 |
| iPhone의 화면 미러링 목록에 수신 앱이 나타나지 않습니다 | 수신 앱이 실행 중이고, 하나만 실행하고 있나요? 여러 수신 앱이 실행 중이면 일부 항목이 나타나지 않을 수 있습니다(한 테스트에서는 LonelyScreen과 Reflector 4가 실행 중일 때 UxPlay의 이름이 나타나지 않았고, 두 앱을 닫자 나타났습니다). iPhone과 PC가 같은 네트워크에 있나요? Windows가 수신 앱을 방화벽에서 허용할지 물었을 때 허용했나요? (UxPlay는 허용하지 않으면 차단 규칙이 만들어져 iPhone이 연결할 수 없습니다. [Building UxPlay on Windows](BUILD-UXPLAY.md)(영어)를 참조하세요.) |
| 클릭한 곳에서 벗어난 위치에 탭이 닿습니다(Reflector 4) | Reflector 4는 기본적으로 화면 둘레에 기기 프레임을 그리며, 프레임이 있으면 클릭한 곳에서 벗어난 위치에 탭이 닿을 수 있습니다. Reflector 4의 설정에서 “Show Frame”을 끄세요([Reflector 4](#reflector-4) 참조) |
| 화면을 드래그해도 수신 앱의 창을 옮길 수 없습니다(Reflector 4, 5KPlayer) | **Alt**를 누른 채 드래그하세요. Alt 없이 드래그하면 iPhone으로 전달됩니다 |
| 상태 탭에 “기기가 연결되어 있지만 창을 찾을 수 없음”이라고 표시됩니다 | 미러링 창이 최소화되어 있을 수 있습니다. 창을 복원하세요. 이 메시지는 IceScreen Touch 0.2.0 이상에서 표시됩니다 |
| 상태 탭에 “무료 체험이 끝났습니다”라고 표시됩니다 | **구매**를 클릭하고 Microsoft Store 창에서 IceScreen Touch를 구매하세요. 다시 시작하지 않아도 바로 다시 작동합니다 |
| 스크립트가 `reason`이 `trial_limit`인 `403` `purchase_required`를 받습니다 | 무료 체험의 자동화 API 한도를 모두 사용했습니다(사용한 횟수는 다시 채워지지 않습니다). API를 계속 사용하려면 IceScreen Touch를 구매하세요. 다시 시작하지 않아도 한도가 바로 없어집니다 |
| **구매**를 클릭하면 “Microsoft Store 구매 창을 열 수 없었습니다. 나중에 다시 시도하세요.”라고 표시됩니다 | 잠시 기다렸다가 **구매**를 다시 클릭하세요 |

## 라이선스와 참고 사항

- IceScreen Touch는 MIT License(`LICENSE.txt`)로 제공되며 **어떠한 보증도 없습니다**. iPhone의 확대/축소가 터치를 받아들이는 방식을 이용하므로, iOS 업데이트로 작동하지 않게 될 수 있습니다.
- 포함된 구성 요소의 라이선스는 `THIRD-PARTY-NOTICES.txt`에 있습니다. IceScreen Touch에는 AirPlay 수신 앱이 포함되어 있지 않습니다(UxPlay도 FairPlay 코드도 없습니다).
- 이름과 아이콘은 MIT License의 적용을 받지 않습니다([TRADEMARKS.md](../TRADEMARKS.md)(영어) 참조).
- IceScreen Touch는 Apple Inc.와 제휴 관계가 없습니다. iPhone, iPad, AirPlay는 Apple Inc.의 상표입니다.
- IceScreen Touch가 무엇을 저장하고 어떤 연결을 하는지(Microsoft Store 버전의 라이선스 확인 포함)는 [PRIVACY.md](PRIVACY.md)(영어)에 설명되어 있습니다.
