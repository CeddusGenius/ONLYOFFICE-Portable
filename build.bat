@echo off
setlocal

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERREUR] csc.exe introuvable.
    pause
    exit /b 1
)

if exist "App\DesktopEditors.exe" (
    if exist "extract.cs" (
        "%CSC%" /nologo /out:extract.exe extract.cs
        extract.exe "App\DesktopEditors.exe" "onlyoffice.ico"
        del extract.exe
    )
)

if exist "onlyoffice.ico" (
    echo [OK] Icone extraite. Compilation avec icone...
    "%CSC%" /nologo /target:winexe /out:ONLYOFFICE_Portable.exe /win32icon:onlyoffice.ico launcher.cs
    del "onlyoffice.ico"
) else (
    echo [INFO] Icone non extraite. Compilation standard...
    "%CSC%" /nologo /target:winexe /out:ONLYOFFICE_Portable.exe launcher.cs
)

if %errorlevel% equ 0 (
    echo [SUCCES] ONLYOFFICE_Portable.exe cree !
) else (
    echo [ERREUR] Echec de compilation.
)

pause
endlocal
