; JohaLAB o'rnatgichi uchun o'zbekcha matnlar (NSIS Modern UI)
!insertmacro LANGFILE "Uzbek" = "O'zbekcha" =
!ifdef MUI_WELCOMEPAGE
  ${LangFileString} MUI_TEXT_WELCOME_INFO_TITLE "JohaLAB o'rnatish"
  ${LangFileString} MUI_TEXT_WELCOME_INFO_TEXT "$(^NameDA) shu kompyuterga o'rnatiladi."
!endif
!ifdef MUI_COMPONENTSPAGE
  ${LangFileString} MUI_TEXT_COMPONENTS_TITLE "Bu kompyuter nima vazifani bajaradi?"
  ${LangFileString} MUI_TEXT_COMPONENTS_SUBTITLE "Server bitta kompyuterda, ishchi o'rin har bir xodimda bo'ladi."
!endif
!ifdef MUI_COMPONENTSPAGE | MUI_UNCOMPONENTSPAGE
  ${LangFileString} MUI_INNERTEXT_COMPONENTS_DESCRIPTION_TITLE "Izoh"
  ${LangFileString} MUI_INNERTEXT_COMPONENTS_DESCRIPTION_INFO "Qism ustiga sichqonchani olib boring."
!endif
!ifdef MUI_DIRECTORYPAGE
  ${LangFileString} MUI_TEXT_DIRECTORY_TITLE "Dastur papkasi"
  ${LangFileString} MUI_TEXT_DIRECTORY_SUBTITLE "Ma'lumotlar bazasi alohida, C:\ProgramData\JohaLAB papkasida turadi."
!endif
!ifdef MUI_INSTFILESPAGE
  ${LangFileString} MUI_TEXT_INSTALLING_TITLE "O'rnatilmoqda"
  ${LangFileString} MUI_TEXT_INSTALLING_SUBTITLE "Bir necha daqiqa kuting."
  ${LangFileString} MUI_TEXT_FINISH_TITLE "O'rnatildi"
  ${LangFileString} MUI_TEXT_FINISH_SUBTITLE "JohaLAB ishga tayyor."
  ${LangFileString} MUI_TEXT_ABORT_TITLE "O'rnatish to'xtadi"
  ${LangFileString} MUI_TEXT_ABORT_SUBTITLE "Dastur to'liq o'rnatilmadi."
!endif
!ifdef MUI_UNINSTFILESPAGE
  ${LangFileString} MUI_UNTEXT_UNINSTALLING_TITLE "O'chirilmoqda"
  ${LangFileString} MUI_UNTEXT_UNINSTALLING_SUBTITLE "Bir oz kuting."
  ${LangFileString} MUI_UNTEXT_FINISH_TITLE "O'chirildi"
  ${LangFileString} MUI_UNTEXT_FINISH_SUBTITLE "JohaLAB kompyuterdan olib tashlandi."
  ${LangFileString} MUI_UNTEXT_ABORT_TITLE "O'chirish to'xtadi"
  ${LangFileString} MUI_UNTEXT_ABORT_SUBTITLE "Dastur to'liq o'chirilmadi."
!endif
!ifdef MUI_FINISHPAGE
  ${LangFileString} MUI_TEXT_FINISH_INFO_TITLE "JohaLAB o'rnatildi"
  ${LangFileString} MUI_TEXT_FINISH_INFO_TEXT "«Tayyor» tugmasini bosing."
  ${LangFileString} MUI_TEXT_FINISH_INFO_REBOOT "O'rnatishni yakunlash uchun kompyuterni qayta yuklash kerak. Hozir qayta yuklansinmi?"
!endif
!ifdef MUI_FINISHPAGE | MUI_UNFINISHPAGE
  ${LangFileString} MUI_TEXT_FINISH_REBOOTNOW "Hozir qayta yuklansin"
  ${LangFileString} MUI_TEXT_FINISH_REBOOTLATER "Keyinroq o'zim qayta yuklayman"
  ${LangFileString} MUI_TEXT_FINISH_RUN "JohaLAB &ishga tushirilsin"
  ${LangFileString} MUI_TEXT_FINISH_SHOWREADME "&Qo'llanma ochilsin"
  ${LangFileString} MUI_BUTTONTEXT_FINISH "&Tayyor"
!endif
!ifdef MUI_UNCONFIRMPAGE
  ${LangFileString} MUI_UNTEXT_CONFIRM_TITLE "JohaLAB o'chirish"
  ${LangFileString} MUI_UNTEXT_CONFIRM_SUBTITLE "Dastur shu kompyuterdan olib tashlanadi."
!endif
!ifdef MUI_ABORTWARNING
  ${LangFileString} MUI_TEXT_ABORTWARNING "O'rnatish bekor qilinsinmi?"
!endif
!ifdef MUI_UNABORTWARNING
  ${LangFileString} MUI_UNTEXT_ABORTWARNING "O'chirish bekor qilinsinmi?"
!endif
