; JohaLAB o'rnatgichi. Yig'ish: tools/build.sh
Target amd64-unicode
!include MUI2.nsh
!include LogicLib.nsh
!include nsDialogs.nsh
!include FileFunc.nsh
!include x64.nsh
!include WinVer.nsh
!include Sections.nsh
!ifndef VER
  !define VER 1.2.0
!endif
!ifndef SRC
  !define SRC ..\dist\app
!endif
!ifndef OUT
  !define OUT ..\dist\JohaLAB-Setup-${VER}.exe
!endif
!define SVC "JohaLAB Server"
!define ASVC "JohaLAB Agent"
!define UK "Software\Microsoft\Windows\CurrentVersion\Uninstall\JohaLAB"

Name "JohaLAB ${VER}"
OutFile "${OUT}"
InstallDir "$PROGRAMFILES64\JohaLAB"
RequestExecutionLevel admin
ManifestDPIAware true
!ifdef TEZ
  SetCompressor zlib
!else
  SetCompressor /SOLID lzma
!endif
!ifndef TEZ
  SetCompressorDictSize 64
!endif
BrandingText "JohaLAB ${VER}   Jahonbek Murodullayev"
VIProductVersion "${VER}.0"
VIAddVersionKey "ProductName" "JohaLAB"
VIAddVersionKey "CompanyName" "Jahonbek Murodullayev"
VIAddVersionKey "LegalCopyright" "© 2026 Jahonbek Murodullayev"
VIAddVersionKey "FileDescription" "JohaLAB o'rnatgichi"
VIAddVersionKey "FileVersion" "${VER}"
VIAddVersionKey "ProductVersion" "${VER}"

!define MUI_ICON ..\assets\johalab.ico
!define MUI_UNICON ..\assets\johalab.ico
!define MUI_WELCOMEFINISHPAGE_BITMAP rasm\chap.bmp
!define MUI_UNWELCOMEFINISHPAGE_BITMAP rasm\chap.bmp
!define MUI_HEADERIMAGE
!define MUI_HEADERIMAGE_RIGHT
!define MUI_HEADERIMAGE_BITMAP rasm\tepa.bmp
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "JohaLAB ${VER}"
!define MUI_WELCOMEPAGE_TEXT "Laboratoriya boshqaruv tizimi shu kompyuterga o'rnatiladi.$\r$\n$\r$\nBitta o'rnatgich hamma kompyuterga yetadi. Avval server kompyuteriga o'rnating, keyin xodimlar kompyuterlariga. Keyingi oynada shu kompyuter qaysi biri ekanini tanlaysiz.$\r$\n$\r$\nEski versiya o'rnatilgan bo'lsa, u yangilanadi. Baza saqlanib qoladi."
!define MUI_FINISHPAGE_TITLE "JohaLAB o'rnatildi"
!define MUI_FINISHPAGE_TEXT "$XULOSA"
!define MUI_FINISHPAGE_RUN
!define MUI_FINISHPAGE_RUN_FUNCTION Ochish
!define MUI_FINISHPAGE_RUN_TEXT "JohaLAB ishga tushirilsin"

Var XULOSA
Var DATA
Var SRVADDR
Var ANAME
Var AKEY
Var H1
Var H2
Var H3
Var WASSRV
Var WASAGT
Var TUR
Var R1W
Var R2W
Var CHW
Var FNT
Var MANZIL

!insertmacro MUI_PAGE_WELCOME
Page custom TurBet TurChiq
Page custom UlanishBet UlanishChiq
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_PAGE_CUSTOMFUNCTION_PRE YakunMatni
!define MUI_PAGE_CUSTOMFUNCTION_SHOW FinishShow
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGEEX "til" "Uzbek"

!macro Kut NOM
  ; xizmat to'xtashini 40 soniyagacha kutadi
  Push $0
  Push $1
  StrCpy $1 0
  ${Do}
    nsExec::ExecToStack 'cmd /c sc query "${NOM}" | find "STOPPED"'
    Pop $0
    Exch $2
    Pop $2
    ${If} $0 == 0
      ${ExitDo}
    ${EndIf}
    Sleep 1000
    IntOp $1 $1 + 1
  ${LoopUntil} $1 > 40
  Pop $1
  Pop $0
!macroend

Section "-Umumiy fayllar" S0
  SetShellVarContext all
  SetRegView 64
  ReadRegStr $0 HKLM "System\CurrentControlSet\Services\${SVC}" "ImagePath"
  StrCpy $WASSRV 0
  ${If} $0 != ""
    StrCpy $WASSRV 1
    DetailPrint "Server to'xtatilmoqda"
    nsExec::Exec 'sc stop "${SVC}"'
    Pop $1
    !insertmacro Kut "${SVC}"
  ${EndIf}
  ReadRegStr $0 HKLM "System\CurrentControlSet\Services\${ASVC}" "ImagePath"
  StrCpy $WASAGT 0
  ${If} $0 != ""
    StrCpy $WASAGT 1
    nsExec::Exec 'sc stop "${ASVC}"'
    Pop $1
    !insertmacro Kut "${ASVC}"
  ${EndIf}
  nsExec::Exec 'taskkill /IM JohaLAB.exe'
  Pop $0
  Sleep 700
  nsExec::Exec 'taskkill /F /IM JohaLAB.exe'
  Pop $0
  SetOutPath "$INSTDIR"
  SetOverwrite on
  File /r "${SRC}\*.*"
  WriteUninstaller "$INSTDIR\Ochirish.exe"
  WriteRegStr HKLM "${UK}" "DisplayName" "JohaLAB"
  WriteRegStr HKLM "${UK}" "DisplayVersion" "${VER}"
  WriteRegStr HKLM "${UK}" "Publisher" "Jahonbek Murodullayev"
  WriteRegStr HKLM "${UK}" "DisplayIcon" "$INSTDIR\JohaLAB.exe"
  WriteRegStr HKLM "${UK}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${UK}" "UninstallString" '"$INSTDIR\Ochirish.exe"'
  WriteRegStr HKLM "${UK}" "QuietUninstallString" '"$INSTDIR\Ochirish.exe" /S'
  WriteRegDWORD HKLM "${UK}" "NoModify" 1
  WriteRegDWORD HKLM "${UK}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  WriteRegDWORD HKLM "${UK}" "EstimatedSize" $0
SectionEnd

Section "Server" S1
  DetailPrint "Baza papkasi himoyalanmoqda"
  CreateDirectory "$DATA"
  ; bemor ma'lumotlari: faqat tizim va administratorlar o'qiy oladi
  nsExec::Exec 'icacls "$DATA" /inheritance:r /grant:r *S-1-5-18:(OI)(CI)F *S-1-5-32-544:(OI)(CI)F'
  Pop $0
  DetailPrint "Server xizmati sozlanmoqda"
  ${If} $WASSRV == 0
    nsExec::ExecToLog 'sc create "${SVC}" binPath= "\"$INSTDIR\JohaLAB.Server.exe\"" start= auto DisplayName= "JohaLAB Server"'
    Pop $0
  ${Else}
    nsExec::Exec 'sc config "${SVC}" binPath= "\"$INSTDIR\JohaLAB.Server.exe\"" start= auto'
    Pop $0
  ${EndIf}
  nsExec::Exec 'sc description "${SVC}" "JohaLAB ma$\'lumotlar bazasi, ishchi o$\'rinlar va analizatorlar bilan aloqa"'
  Pop $0
  nsExec::Exec 'sc failure "${SVC}" reset= 86400 actions= restart/5000/restart/15000/restart/60000'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall delete rule name="JohaLAB Server"'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall add rule name="JohaLAB Server" dir=in action=allow program="$INSTDIR\JohaLAB.Server.exe" protocol=TCP enable=yes profile=any'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall add rule name="JohaLAB Server" dir=in action=allow program="$INSTDIR\JohaLAB.Server.exe" protocol=UDP localport=47101 enable=yes profile=any'
  Pop $0
  DetailPrint "Server ishga tushirilmoqda"
  nsExec::ExecToLog 'sc start "${SVC}"'
  Pop $0
  nsExec::ExecToStack '"$INSTDIR\JohaLAB.Server.exe" --manzil'
  Pop $0
  Pop $MANZIL
SectionEnd

Section "Ishlash kompyuteri" S2
  SetShellVarContext all
  CreateDirectory "$SMPROGRAMS\JohaLAB"
  CreateShortcut "$SMPROGRAMS\JohaLAB\JohaLAB.lnk" "$INSTDIR\JohaLAB.exe"
  CreateShortcut "$SMPROGRAMS\JohaLAB\Qo'llanma.lnk" "$INSTDIR\QOLLANMA.txt"
  CreateShortcut "$DESKTOP\JohaLAB.lnk" "$INSTDIR\JohaLAB.exe"
  ${If} $SRVADDR != ""
    FileOpen $0 "$INSTDIR\server.txt" w
    FileWrite $0 $SRVADDR
    FileClose $0
  ${EndIf}
SectionEnd

Section /o "Analizator agenti" S3
  CreateDirectory "$DATA"
  nsExec::Exec 'icacls "$DATA" /inheritance:r /grant:r *S-1-5-18:(OI)(CI)F *S-1-5-32-544:(OI)(CI)F'
  Pop $0
  ${If} $AKEY != ""
    nsExec::Exec '"$INSTDIR\JohaLAB.Server.exe" "--agent-setup=$SRVADDR" "--name=$ANAME" "--key=$AKEY"'
    Pop $0
  ${EndIf}
  ${If} $WASAGT == 0
    nsExec::ExecToLog 'sc create "${ASVC}" binPath= "\"$INSTDIR\JohaLAB.Server.exe\" --agent" start= auto DisplayName= "JohaLAB Agent"'
    Pop $0
  ${EndIf}
  nsExec::Exec 'sc failure "${ASVC}" reset= 86400 actions= restart/5000/restart/15000/restart/60000'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall delete rule name="JohaLAB Agent"'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall add rule name="JohaLAB Agent" dir=in action=allow program="$INSTDIR\JohaLAB.Server.exe" protocol=TCP enable=yes profile=any'
  Pop $0
  nsExec::ExecToLog 'sc start "${ASVC}"'
  Pop $0
SectionEnd

; faqat ishchi o'rin tanlangan bo'lsa ham, avval o'rnatilgan server o'chib qolmasin
Section "-Yakun" S4
  ${IfNot} ${SectionIsSelected} ${S1}
    ${If} $WASSRV == 1
      nsExec::Exec 'sc start "${SVC}"'
      Pop $0
    ${EndIf}
  ${EndIf}
  ${IfNot} ${SectionIsSelected} ${S3}
    ${If} $WASAGT == 1
      nsExec::Exec 'sc start "${ASVC}"'
      Pop $0
    ${EndIf}
  ${EndIf}
SectionEnd

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "JohaLAB uchun 64 bitli Windows kerak." /SD IDOK
    Abort
  ${EndIf}
  ${IfNot} ${AtLeastWin10}
    MessageBox MB_ICONSTOP "JohaLAB uchun Windows 10, Windows 11 yoki Windows Server 2016 va undan yangisi kerak." /SD IDOK
    Abort
  ${EndIf}
  SetShellVarContext all
  SetRegView 64
  ReadRegStr $0 HKLM "${UK}" "InstallLocation"
  ${If} $0 != ""
    StrCpy $INSTDIR $0
  ${EndIf}
  StrCpy $DATA "$APPDATA\JohaLAB"
  StrCpy $SRVADDR ""
  StrCpy $ANAME "PUNKT1"
  StrCpy $AKEY ""
  ; yangilashda avvalgi tarkib saqlanadi
  ReadRegStr $0 HKLM "System\CurrentControlSet\Services\${SVC}" "ImagePath"
  ReadRegStr $1 HKLM "${UK}" "DisplayVersion"
  ${If} $1 != ""
  ${AndIf} $0 == ""
    !insertmacro UnselectSection ${S1}
  ${EndIf}
  ReadRegStr $0 HKLM "System\CurrentControlSet\Services\${ASVC}" "ImagePath"
  ${If} $0 != ""
    !insertmacro SelectSection ${S3}
  ${EndIf}
  ; oldin o'rnatilgan bo'lsa, turi eslab qolinadi; birinchi marta foydalanuvchi tanlaydi
  StrCpy $TUR ""
  ReadRegStr $1 HKLM "${UK}" "DisplayVersion"
  ${If} $1 != ""
    StrCpy $TUR "ish"
    ReadRegStr $0 HKLM "System\CurrentControlSet\Services\${SVC}" "ImagePath"
    ${If} $0 != ""
      StrCpy $TUR "server"
    ${EndIf}
  ${EndIf}
  ; jim o'rnatish: JohaLAB-Setup.exe /S /TUR=mijoz /SERVER=192.168.1.10
  ${GetParameters} $R0
  ${GetOptions} $R0 "/SERVER=" $SRVADDR
  ${GetOptions} $R0 "/KALIT=" $AKEY
  ClearErrors
  ${GetOptions} $R0 "/NOM=" $R1
  ${IfNot} ${Errors}
    StrCpy $ANAME $R1
  ${EndIf}
  ClearErrors
  ${GetOptions} $R0 "/TUR=" $R1
  ${IfNot} ${Errors}
    !insertmacro UnselectSection ${S1}
    !insertmacro UnselectSection ${S2}
    !insertmacro UnselectSection ${S3}
    ${If} $R1 == "server"
      !insertmacro SelectSection ${S1}
      !insertmacro SelectSection ${S2}
    ${ElseIf} $R1 == "agent"
      !insertmacro SelectSection ${S3}
    ${Else}
      !insertmacro SelectSection ${S2}
    ${EndIf}
  ${EndIf}
  ClearErrors
FunctionEnd

; ---- bu kompyuter nima uchun: server yoki ishlash kompyuteri ----
Function TurBet
  !insertmacro MUI_HEADER_TEXT "Bu qaysi kompyuter?" "Laboratoriyada bitta server bo'ladi, qolganlari ishlash kompyuterlari."
  nsDialogs::Create 1018
  Pop $0
  CreateFont $FNT "Segoe UI" 11 700
  ${NSD_CreateFirstRadioButton} 0 2u 100% 14u "Server kompyuteri"
  Pop $R1W
  SendMessage $R1W ${WM_SETFONT} $FNT 1
  ${NSD_CreateLabel} 14u 18u 95% 28u "Baza shu yerda turadi. Faqat bitta kompyuterga o'rnatiladi, u ish vaqtida doim yoqiq turishi kerak. Shu kompyuterning o'zida ishlash ham mumkin."
  Pop $0
  ${NSD_CreateAdditionalRadioButton} 0 54u 100% 14u "Ishlash kompyuteri"
  Pop $R2W
  SendMessage $R2W ${WM_SETFONT} $FNT 1
  ${NSD_CreateLabel} 14u 70u 95% 28u "Registrator, kassir, laborant, shifokor va boshqa xodimlarning kompyuteri. Dastur ochilganda serverni tarmoqdan o'zi topadi."
  Pop $0
  ${NSD_CreateCheckBox} 14u 104u 95% 12u "Shu kompyuterga COM-port orqali analizator ulangan"
  Pop $CHW
  ${If} ${SectionIsSelected} ${S3}
    ${NSD_Check} $CHW
  ${EndIf}
  ${NSD_OnClick} $R1W TurBosildi
  ${NSD_OnClick} $R2W TurBosildi
  GetDlgItem $0 $HWNDPARENT 1
  ${If} $TUR == "server"
    ${NSD_Check} $R1W
    ShowWindow $CHW ${SW_HIDE}
  ${ElseIf} $TUR == "ish"
    ${NSD_Check} $R2W
  ${Else}
    ShowWindow $CHW ${SW_HIDE}
    EnableWindow $0 0
  ${EndIf}
  nsDialogs::Show
FunctionEnd

Function TurBosildi
  Pop $0
  GetDlgItem $1 $HWNDPARENT 1
  EnableWindow $1 1
  ${If} $0 == $R2W
    ShowWindow $CHW ${SW_SHOW}
  ${Else}
    ShowWindow $CHW ${SW_HIDE}
  ${EndIf}
FunctionEnd

Function TurChiq
  ${NSD_GetState} $R1W $0
  ${NSD_GetState} $R2W $1
  ${If} $0 != ${BST_CHECKED}
  ${AndIf} $1 != ${BST_CHECKED}
    Abort
  ${EndIf}
  !insertmacro SelectSection ${S2}
  ${If} $0 == ${BST_CHECKED}
    StrCpy $TUR "server"
    !insertmacro SelectSection ${S1}
    !insertmacro UnselectSection ${S3}
  ${Else}
    StrCpy $TUR "ish"
    ReadRegStr $2 HKLM "System\CurrentControlSet\Services\${SVC}" "ImagePath"
    ${If} $2 != ""
      MessageBox MB_YESNO|MB_ICONQUESTION "Bu kompyuterda server ham o'rnatilgan. U o'chirilmaydi va ishlashda davom etadi. Davom etilsinmi?" IDYES davom
      Abort
      davom:
    ${EndIf}
    !insertmacro UnselectSection ${S1}
    ${NSD_GetState} $CHW $2
    ${If} $2 == ${BST_CHECKED}
      !insertmacro SelectSection ${S3}
    ${Else}
      !insertmacro UnselectSection ${S3}
    ${EndIf}
  ${EndIf}
FunctionEnd

Function UlanishBet
  ${If} ${SectionIsSelected} ${S1}
    StrCpy $SRVADDR "127.0.0.1"
    Abort
  ${EndIf}
  ${If} $SRVADDR == "127.0.0.1"
    StrCpy $SRVADDR ""
  ${EndIf}
  ; ishlash kompyuteri serverni o'zi topadi; faqat analizator agenti uchun manzil va kalit kerak
  ${IfNot} ${SectionIsSelected} ${S3}
    Abort
  ${EndIf}
  !insertmacro MUI_HEADER_TEXT "Analizator uchun ulanish" "Analizator agenti serverga doimiy manzil bilan ulanadi."
  nsDialogs::Create 1018
  Pop $0
  ${NSD_CreateLabel} 0 0 100% 12u "Server kompyuterining IP manzili yoki nomi"
  Pop $0
  ${NSD_CreateText} 0 14u 60% 13u "$SRVADDR"
  Pop $H1
  ${NSD_CreateLabel} 0 31u 100% 20u "Manzil server kompyuterida, JohaLAB kirish oynasining chap pastida ko'rinib turadi."
  Pop $0
  ${NSD_CreateLabel} 0 58u 60% 12u "Agent nomi (analizator sozlamasidagi bilan bir xil)"
  Pop $0
  ${NSD_CreateText} 0 72u 60% 13u "$ANAME"
  Pop $H2
  ${NSD_CreateLabel} 0 90u 100% 12u "Agent kaliti (JohaLAB: Analizatorlar > Boshqa kompyuterdagi analizator)"
  Pop $0
  ${NSD_CreateText} 0 104u 100% 13u "$AKEY"
  Pop $H3
  nsDialogs::Show
FunctionEnd

Function UlanishChiq
  ${NSD_GetText} $H1 $SRVADDR
  ${If} ${SectionIsSelected} ${S3}
    ${NSD_GetText} $H2 $ANAME
    ${NSD_GetText} $H3 $AKEY
    ${If} $AKEY == ""
    ${OrIf} $SRVADDR == ""
      IfFileExists "$DATA\agent.json" ok
      MessageBox MB_ICONEXCLAMATION "Agent uchun server manzili va kalitini yozing."
      Abort
      ok:
    ${EndIf}
  ${EndIf}
FunctionEnd

Function FinishShow
  ${IfNot} ${SectionIsSelected} ${S2}
    SendMessage $mui.FinishPage.Run ${BM_SETCHECK} ${BST_UNCHECKED} 0
    ShowWindow $mui.FinishPage.Run ${SW_HIDE}
  ${EndIf}
FunctionEnd

Function YakunMatni
  ${If} ${SectionIsSelected} ${S1}
    ${If} $MANZIL == ""
      StrCpy $MANZIL "JohaLAB kirish oynasining chap pastida ko'rinadi"
    ${EndIf}
    StrCpy $XULOSA "Server ishga tushdi. Boshqa kompyuterlar uni o'zi topadi. Topmasa, ularga shu manzilni yozing:$\r$\n$MANZIL$\r$\n$\r$\nBirinchi kirish: login admin, parol admin. Dastur darhol yangi parol so'raydi. Boshqa lavozimlarning tayyor hisoblari qo'llanmaning 3-bo'limida."
  ${Else}
    StrCpy $XULOSA "Dastur ochilganda serverni tarmoqdan o'zi qidirib topadi: simli, Wi-Fi va VPN tarmoqlardan.$\r$\n$\r$\nTopilmasa, server kompyuterida JohaLAB'ni oching. Kirish oynasining chap pastida turgan manzilni shu kompyuterga yozing."
  ${EndIf}
FunctionEnd

; administrator huquqisiz, oddiy foydalanuvchi nomidan ochiladi
Function Ochish
  Exec '"$WINDIR\explorer.exe" "$INSTDIR\JohaLAB.exe"'
FunctionEnd

Function un.onInit
  SetRegView 64
  SetShellVarContext all
FunctionEnd

Section "Uninstall"
  StrCpy $DATA "$APPDATA\JohaLAB"
  nsExec::Exec 'sc stop "${SVC}"'
  Pop $0
  nsExec::Exec 'sc stop "${ASVC}"'
  Pop $0
  nsExec::Exec 'taskkill /F /IM JohaLAB.exe'
  Pop $0
  ReadRegStr $0 HKLM "System\CurrentControlSet\Services\${SVC}" "ImagePath"
  ${If} $0 != ""
    !insertmacro Kut "${SVC}"
  ${EndIf}
  nsExec::Exec 'sc delete "${SVC}"'
  Pop $0
  nsExec::Exec 'sc delete "${ASVC}"'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall delete rule name="JohaLAB Server"'
  Pop $0
  nsExec::Exec 'netsh advfirewall firewall delete rule name="JohaLAB Agent"'
  Pop $0
  Delete "$DESKTOP\JohaLAB.lnk"
  RMDir /r "$SMPROGRAMS\JohaLAB"
  !include ochirish.nsh
  Delete "$INSTDIR\server.txt"
  Delete "$INSTDIR\Ochirish.exe"
  RMDir "$INSTDIR"
  DeleteRegKey HKLM "${UK}"
  IfFileExists "$DATA\baza\johalab.db" 0 tamom
  MessageBox MB_ICONINFORMATION "Dastur o'chirildi. Ma'lumotlar bazasi va zaxiralar joyida qoldi:$\r$\n$DATA$\r$\n$\r$\nUlar kerak bo'lmasa, papkani qo'lda o'chiring." /SD IDOK
  tamom:
SectionEnd
