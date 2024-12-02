;--------------------------------
Unicode true

; DEBUG or RELEASE
!define BUILD_MODE			"Release"

!define DEVCPP_VERSION		"4"
!define DISPLAY_NAME		"Neo Dev-C++"
!define NEW_INTERFACE
!define BINARIES_FOLDER		"..\bin\${BUILD_MODE}"
!define INSTALLATION_BASE	".\Base"
!define TDMGCC32_FOLDER		"${INSTALLATION_BASE}\TDM-GCC32-5.1.0"
!define TDMGCC32_VERSION	"TDM-GCC-5.1.0"
!define UNINSTALL_KEY		"Software\Microsoft\Windows\CurrentVersion\Uninstall\${DISPLAY_NAME}"

!define MUI_COMPONENTSPAGE_NODESC ;No value
!define MUI_ICON ../Resources/DevCpp.ico
!define MUI_ABORTWARNING

;Include Modern UI 2
!include MUI2.nsh
!include InstallOptions.nsh 
!include x64.nsh
!include LogicLib.nsh
!include StdUtils.nsh
!include Locate.nsh

!getdllversion "${BINARIES_FOLDER}\DevCpp.exe" version
!define DEVCPP_BUILD "${version1}.${version2}.${version3}.${version4}"

;--------------------------------
# [Installer Attributes]

Name "${DISPLAY_NAME}"
OutFile "Dev-C++${DEVCPP_BUILD}-${TDMGCC32_VERSION}.Setup.exe"

# [Licence Attributes]
LicenseText "${DISPLAY_NAME} is distributed under the GNU General Public License:"
LicenseData "COPYING.txt"

# [Directory Selection]
InstallDir "$PROGRAMFILES\${DISPLAY_NAME}"

# [Additional Installer Settings]
SetCompress force
SetCompressor lzma

;--------------------------------
;Interface Settings

ShowInstDetails show
AutoCloseWindow false
SilentInstall normal
CRCCheck on
SetDatablockOptimize on
RequestExecutionLevel admin
XPStyle on

InstType "Full" ;1

;--------------------------------

# [Pages]

!insertmacro MUI_PAGE_LICENSE "COPYING.txt"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES

!define MUI_FINISHPAGE_NOAUTOCLOSE
!define MUI_FINISHPAGE_RUN
!define MUI_FINISHPAGE_RUN_TEXT "Launch ${DISPLAY_NAME}"
!define MUI_FINISHPAGE_RUN_FUNCTION "StartApplication"
!define MUI_FINISHPAGE_NOREBOOTSUPPORT

!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

;--------------------------------
;Languages

!insertmacro MUI_LANGUAGE "English"

;--------------------------------

# [Files]

Section "${DISPLAY_NAME} program files (required)" SectionMain
  SectionIn 1 RO

  SetOutPath $INSTDIR
  File /oname=DevCpp.exe "${BINARIES_FOLDER}\DevCpp.exe"
  File "${BINARIES_FOLDER}\*.dll"
  File "${BINARIES_FOLDER}\AppRunner.exe"
  File "${BINARIES_FOLDER}\ErrorLookup.exe"
  File "${BINARIES_FOLDER}\GuidGenerator.exe"
  File "COPYING.txt"
  
  SetOutPath $INSTDIR\Templates
  File "${INSTALLATION_BASE}\Templates\*"

  SetShellVarContext current 

  CreateDirectory "$DOCUMENTS\${DISPLAY_NAME}"
  CreateDirectory "$DOCUMENTS\${DISPLAY_NAME}\Projects"
  CreateDirectory "$DOCUMENTS\${DISPLAY_NAME}\Examples"
  CreateDirectory "$DOCUMENTS\${DISPLAY_NAME}\Templates"

  ; Write the installation path into the registry
  WriteRegStr HKLM "SOFTWARE\${DISPLAY_NAME}" "Install_Dir" "$INSTDIR"
  
  ; Write the uninstall keys for Windows
  WriteRegStr	HKLM "${UNINSTALL_KEY}" "DisplayName"		"${DISPLAY_NAME}"
  WriteRegStr	HKLM "${UNINSTALL_KEY}" "DisplayIcon"		"$INSTDIR\DevCpp.exe,0"
  WriteRegStr	HKLM "${UNINSTALL_KEY}" "DisplayVersion"	"${DEVCPP_BUILD}"
  WriteRegStr	HKLM "${UNINSTALL_KEY}" "UninstallString"	"$INSTDIR\Uninstall.exe"
  WriteRegDWORD HKLM "${UNINSTALL_KEY}" "NoModify" 1
  WriteRegDWORD HKLM "${UNINSTALL_KEY}" "NoRepair" 1

  WriteUninstaller "$INSTDIR\Uninstall.exe"
SectionEnd

Section "Example files" SectionExamples
  SectionIn 1 

  SetOutPath "$DOCUMENTS\${DISPLAY_NAME}\Examples"

  SetOutPath "$DOCUMENTS\${DISPLAY_NAME}\Examples\FileEditor"
  File "${INSTALLATION_BASE}\Examples\FileEditor\*"
  
  SetOutPath "$DOCUMENTS\${DISPLAY_NAME}\Examples\Hello"
  File "${INSTALLATION_BASE}\Examples\Hello\*"
  
  SetOutPath "$DOCUMENTS\${DISPLAY_NAME}\Examples\Jackpot"
  File "${INSTALLATION_BASE}\Examples\Jackpot\*"
  
  SetOutPath "$DOCUMENTS\${DISPLAY_NAME}\Examples\MDIApp"
  File "${INSTALLATION_BASE}\Examples\MDIApp\*"
  
  SetOutPath "$DOCUMENTS\${DISPLAY_NAME}\Examples\OpenGL"
  File "${INSTALLATION_BASE}\Examples\OpenGL\*"
  
SectionEnd

Section "TDM-GCC 32bit compiler system" SectionGcc
  SectionIn 1 RO

  SetOutPath $INSTDIR\TDM-GCC
  File /r ${TDMGCC32_FOLDER}\bin
  File /r ${TDMGCC32_FOLDER}\doc
  File /r ${TDMGCC32_FOLDER}\gdb32
  File /r ${TDMGCC32_FOLDER}\include
  File /r ${TDMGCC32_FOLDER}\lib
  File /r ${TDMGCC32_FOLDER}\libexec
  File /r ${TDMGCC32_FOLDER}\mingw32
  File /r ${TDMGCC32_FOLDER}\share
  File ${TDMGCC32_FOLDER}\COPYING*
  File ${TDMGCC32_FOLDER}\README*
  File ${TDMGCC32_FOLDER}\LICENSE*
  File ${TDMGCC32_FOLDER}\mingwvars.bat
SectionEnd

# [File association]
SubSection "Associate C and C++ files to ${DISPLAY_NAME}" SectionAssocs

Section "Associate .ndev files to ${DISPLAY_NAME}"
  SectionIn 1 

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".ndev" "" "Neo.DevC++.ndev"
  WriteRegStr HKCR "Neo.DevC++.ndev" "" "Neo Dev-C++ Project File"
  WriteRegStr HKCR "Neo.DevC++.ndev\DefaultIcon" "" '$0,3'
  WriteRegStr HKCR "Neo.DevC++.ndev\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons

  ; We also associate ".udev" for User Options (project based) files
  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".udev" "" "Neo.DevC++.udev"
  WriteRegStr HKCR "Neo.DevC++.udev" "" "Neo Dev-C++ User Options File"
  WriteRegStr HKCR "Neo.DevC++.udev\DefaultIcon" "" '$0,3'
  Call RefreshShellIcons

SectionEnd

Section "Associate .c files to DevCpp"
  SectionIn 1 

  StrCpy $0 ".c"
  ; Call BackupAssoc

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".c" "" "Neo.DevC++.c"
  WriteRegStr HKCR "Neo.DevC++.c" "" "C Source File"
  WriteRegStr HKCR "Neo.DevC++.c\DefaultIcon" "" '$0,1'
  WriteRegStr HKCR "Neo.DevC++.c\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons
SectionEnd

Section "Associate .cpp files to DevCpp"
  SectionIn 1 

  StrCpy $0 ".cpp"
  ; Call BackupAssoc

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".cpp" "" "Neo.DevC++.cpp"
  WriteRegStr HKCR "Neo.DevC++.cpp" "" "C++ Source File"
  WriteRegStr HKCR "Neo.DevC++.cpp\DefaultIcon" "" '$0,2'
  WriteRegStr HKCR "Neo.DevC++.cpp\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons
SectionEnd

Section "Associate .h files to DevCpp"
  SectionIn 1 

  StrCpy $0 ".h"
  ; Call BackupAssoc

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".h" "" "Neo.DevC++.h"
  WriteRegStr HKCR "Neo.DevC++.h" "" "C Header File"
  WriteRegStr HKCR "Neo.DevC++.h\DefaultIcon" "" '$0,4'
  WriteRegStr HKCR "Neo.DevC++.h\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons
SectionEnd

Section "Associate .hpp files to DevCpp"
  SectionIn 1 

  StrCpy $0 ".hpp"
  ; Call BackupAssoc

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".hpp" "" "Neo.DevC++.hpp"
  WriteRegStr HKCR "Neo.DevC++.hpp" "" "C++ Header File"
  WriteRegStr HKCR "Neo.DevC++.hpp\DefaultIcon" "" '$0,5'
  WriteRegStr HKCR "Neo.DevC++.hpp\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons
SectionEnd

Section "Associate .rc files to DevCpp"
  SectionIn 1 

  StrCpy $0 ".rc"
  ; Call BackupAssoc

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".rc" "" "Neo.DevC++.rc"
  WriteRegStr HKCR "Neo.DevC++.rc" "" "Win32 Resource File"
  WriteRegStr HKCR "Neo.DevC++.rc\DefaultIcon" "" '$0,7'
  WriteRegStr HKCR "Neo.DevC++.rc\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons
SectionEnd

Section "Associate .template files to DevCpp"
  SectionIn 1 

  StrCpy $0 ".template"
  ; Call BackupAssoc

  StrCpy $0 $INSTDIR\DevCpp.exe
  WriteRegStr HKCR ".template" "" "Neo.DevC++.template"
  WriteRegStr HKCR "Neo.DevC++.template" "" "Neo Dev-C++ Template File"
  WriteRegStr HKCR "Neo.DevC++.template\DefaultIcon" "" '$0,8'
  WriteRegStr HKCR "Neo.DevC++.template\Shell\Open\Command" "" '$0 "%1"'
  Call RefreshShellIcons
SectionEnd

SubSectionEnd

# [Shortcuts]
SubSection "Create shortcuts" SectionShortcuts

Section "Start Menu"
  SectionIn 1 RO

  SetShellVarContext all
  
  CreateDirectory "$SMPROGRAMS\${DISPLAY_NAME}"
  SetOutPath $INSTDIR
  CreateShortCut "$SMPROGRAMS\${DISPLAY_NAME}\${DISPLAY_NAME}.lnk" "$INSTDIR\DevCpp.exe"
  CreateShortCut "$SMPROGRAMS\${DISPLAY_NAME}\COPYING.lnk" "$INSTDIR\COPYING.txt"
  CreateShortCut "$SMPROGRAMS\${DISPLAY_NAME}\Uninstall ${DISPLAY_NAME}.lnk" "$INSTDIR\Uninstall.exe"
SectionEnd

Section "Desktop"
  SectionIn 1
  CreateShortCut "$DESKTOP\${DISPLAY_NAME}.lnk" "$INSTDIR\DevCpp.exe"
SectionEnd

SubSectionEnd

;--------------------------------

; Functions

Function .onInit
  MessageBox MB_OK "Welcome to ${DISPLAY_NAME} install program. Please do not install this version over an existing installation."
  !insertmacro MUI_LANGDLL_DISPLAY
  Call IsDotNetInstalled
  Call IsVCRedist
FunctionEnd

Function .onInstSuccess
	SetShellVarContext all
	${locate::GetSize} "$INSTDIR" "/S=Kb" $0 $1 $2
	WriteRegDWORD HKLM "${UNINSTALL_KEY}" "EstimatedSize" "$0"
FunctionEnd

Function StartApplication
	;ExecShell "" "$INSTDIR\DevCpp.exe"
	${StdUtils.ExecShellAsUser} $0 "$INSTDIR\DevCpp.exe" "" ""
FunctionEnd

;http://nsis.sourceforge.net/archive/viewpage.php?pageid=202
;After changing file associations, you can call this macro to refresh the shell immediatly. 
;It calls the shell32 function SHChangeNotify. This will force windows to reload your changes from the registry.
!define SHCNE_ASSOCCHANGED 0x08000000
!define SHCNF_IDLIST 0

Function RefreshShellIcons
  ; By jerome tremblay - april 2003
  System::Call 'shell32.dll::SHChangeNotify(i, i, i, i) v \
  (${SHCNE_ASSOCCHANGED}, ${SHCNF_IDLIST}, 0, 0)'
FunctionEnd

Function un.RefreshShellIcons
  ; By jerome tremblay - april 2003
  System::Call 'shell32.dll::SHChangeNotify(i, i, i, i) v \
  (${SHCNE_ASSOCCHANGED}, ${SHCNF_IDLIST}, 0, 0)'
FunctionEnd

; Call IsDotNetInstalled
; This function will abort the installation if the required version 
; or higher version of the .NET Framework is not installed.  Place it in
; either your .onInit function or your first install section before 
; other code.
Function IsDotNetInstalled
 
  Var /GLOBAL NETFRAMEWORK48_REGKEY

  ${If} ${RunningX64}
    StrCpy $NETFRAMEWORK48_REGKEY "SOFTWARE\Wow6432Node\Microsoft\NET Framework Setup\NDP\v4\Full" ;registry entry to look in for .NET Famework 4.5 and later versions     
  ${Else}
	StrCpy $NETFRAMEWORK48_REGKEY "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" ;registry entry to look in for .NET Famework 4.5 and later versions 
  ${Endif}

  ClearErrors
  ReadRegDWORD $0 HKLM $NETFRAMEWORK48_REGKEY "Release"

  IfErrors not_installed
  ${If} $0 < "528040"
	Goto not_installed
  ${Else}
    Goto installed
  ${Endif}

installed:
  ; MessageBox MB_ICONINFORMATION ".NET Framework 4.8 is already installed on your system."
  Goto done

not_installed:
  MessageBox MB_OK "Neo Dev-C++ requires .NET Framework v4.8 or greater to continue.\n\nPlease, install it from https://dotnet.microsoft.com/en-us/download/dotnet-framework/thank-you/net48-web-installer and try again."
  Quit
 
done:
  ; just exit

FunctionEnd

Function IsVCRedist

  Var /GLOBAL VCREDIST_REGKEY

  ${If} ${RunningX64}
    StrCpy $VCREDIST_REGKEY "SOFTWARE\Wow6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\x86"
  ${Else}
	StrCpy $VCREDIST_REGKEY "SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x86"
  ${Endif}

  ClearErrors
  ; ReadRegDWORD $0 HKLM $VCREDIST_REGKEY "Version"
  ReadRegStr $0 HKLM $VCREDIST_REGKEY "Version"
  
  IfErrors not_installed
  ; Check for 14.16.27027 [sic]
  ${If} $0 >= "v14.16.27024.01"
	Goto installed 
  ${Else}
	Goto not_installed
  ${EndIf}

installed:
  ; MessageBox MB_ICONINFORMATION "Visual C++ redistributable x86 is already installed on your system."
  Goto done

not_installed:
  MessageBox MB_OK "Neo Dev-C++ requires Visual C++ redistributable x86 2015 or greater to continue. Please, install it from https://www.microsoft.com/en-ca/download/details.aspx?id=48145 and try again."
  Quit

done:
  ; just exit

FunctionEnd

;--------------------------------

# [UnInstallation]

ShowUninstDetails show

Section "Uninstall"

  ; Remove files and uninstaller
  Delete "$INSTDIR\DevCpp.exe"
  Delete "$INSTDIR\AppRunner.exe"
  Delete "$INSTDIR\ErrorLookup.exe"
  Delete "$INSTDIR\GuidGenerator.exe"
  Delete "$INSTDIR\*.dll"
  Delete "$INSTDIR\COPYING.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir /r "$INSTDIR\Templates"
  RMDir /r "$INSTDIR\TDM-GCC"

  ; Remove main installation folder, if empty
  RMDir "$INSTDIR"

  SetShellVarContext all

  ; Remove shortcuts, if any
  Delete "$DESKTOP\${DISPLAY_NAME}.lnk"

  ; Remove icons
  Delete "$SMPROGRAMS\${DISPLAY_NAME}\${DISPLAY_NAME}.lnk"
  Delete "$SMPROGRAMS\${DISPLAY_NAME}\COPYING.lnk"
  Delete "$SMPROGRAMS\${DISPLAY_NAME}\Uninstall ${DISPLAY_NAME}.lnk"
  RMDir  "$SMPROGRAMS\${DISPLAY_NAME}"

  DeleteRegKey HKCR "DevCpp.ndev"
  DeleteRegKey HKCR "DevCpp.c"
  DeleteRegKey HKCR "DevCpp.cpp"
  DeleteRegKey HKCR "DevCpp.h"
  DeleteRegKey HKCR "DevCpp.hpp"
  DeleteRegKey HKCR "DevCpp.rc"
  DeleteRegKey HKCR "DevCpp.template" 

  Call un.RefreshShellIcons
  
  ; Remove registry keys
  DeleteRegKey HKLM "${UNINSTALL_KEY}"
  DeleteRegKey HKLM "SOFTWARE\${DISPLAY_NAME}"

  MessageBox MB_YESNO "Do you want to remove all configuration files as well?" IDNO Done

  SetShellVarContext current
  RMDir /r "$APPDATA\${DISPLAY_NAME}"
  
Done:
  MessageBox MB_OK "${DISPLAY_NAME} has been sucessfully uninstalled."

SectionEnd

#eof!
