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
!define MUI_WELCOMEPAGE_TEXT "Laboratoriya boshqaruv tizimi shu kompyuterga o'rnatiladi.$\r$\n$\r$\nAvval bitta kompyuterni server qilib tanlang va unga «Server» qismini o'rnating. Keyin shu o'rnatgichni har bir xodim kompyuterida ishga tushirib, faqat «Ishchi o'rin»ni qoldiring.$\r$\n$\r$\nEski versiya o'rnatilgan bo'lsa, u yangilanadi. Baza saqlanib qoladi."
!define MUI_COMPONENTSPAGE_SMALLDESC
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

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
Page custom UlanishBet UlanishChiq
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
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
SectionEnd

Section "Ishchi o'rin" S2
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

!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${S1} "Ma'lumotlar bazasi. Laboratoriyada bitta kompyuterga o'rnatiladi, Windows bilan birga o'zi ishga tushadi va doim yoqiq turishi kerak."
  !insertmacro MUI_DESCRIPTION_TEXT ${S2} "Xodim ishlaydigan dastur. Registrator, laborant, shifokor, kassir va boshqalarning kompyuteriga."
  !insertmacro MUI_DESCRIPTION_TEXT ${S3} "Faqat analizator COM-port bilan serverdan boshqa kompyuterga ulangan bo'lsa kerak."
!insertmacro MUI_FUNCTION_DESCRIPTION_END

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
  Call XulosaMatni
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

Function UlanishBet
  ${If} ${SectionIsSelected} ${S1}
    StrCpy $SRVADDR "127.0.0.1"
    ${IfNot} ${SectionIsSelected} ${S3}
      Abort
    ${EndIf}
  ${EndIf}
  ${If} $SRVADDR == "127.0.0.1"
  ${AndIfNot} ${SectionIsSelected} ${S1}
    StrCpy $SRVADDR ""
  ${EndIf}
  !insertmacro MUI_HEADER_TEXT "Server qayerda?" "Server o'rnatilgan kompyuterning manzilini yozing."
  nsDialogs::Create 1018
  Pop $0
  ${NSD_CreateLabel} 0 0 100% 12u "Server kompyuterining IP manzili yoki nomi"
  Pop $0
  ${NSD_CreateText} 0 14u 60% 13u "$SRVADDR"
  Pop $H1
  ${NSD_CreateLabel} 0 31u 100% 20u "Bilmasangiz bo'sh qoldiring: dastur birinchi ochilganda serverni tarmoqdan o'zi qidiradi."
  Pop $0
  ${If} ${SectionIsSelected} ${S3}
    ${NSD_CreateLabel} 0 58u 60% 12u "Agent nomi (analizator sozlamasidagi bilan bir xil)"
    Pop $0
    ${NSD_CreateText} 0 72u 60% 13u "$ANAME"
    Pop $H2
    ${NSD_CreateLabel} 0 90u 100% 12u "Agent kaliti (JohaLAB: Analizatorlar > Boshqa kompyuterdagi analizator)"
    Pop $0
    ${NSD_CreateText} 0 104u 100% 13u "$AKEY"
    Pop $H3
  ${EndIf}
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

; administrator huquqisiz, oddiy foydalanuvchi nomidan ochiladi
Function Ochish
  Exec '"$WINDIR\explorer.exe" "$INSTDIR\JohaLAB.exe"'
FunctionEnd

Function XulosaMatni
  StrCpy $XULOSA "Yangi serverda birinchi kirish: login admin, parol admin. Dastur darhol yangi parol so'raydi.$\r$\nBoshqa lavozimlar tayyor: masalan registrator / Registrator2026, laborant / Laborant2026. To'liq ro'yxat qo'llanmaning 3-bo'limida.$\r$\n$\r$\nBoshqa kompyuterlar shu serverga ulanishi uchun ular bitta tarmoqda bo'lishi kerak."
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
