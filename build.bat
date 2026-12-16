@echo off
setlocal

set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERREUR] Compilateur C# introuvable : %CSC%
    pause
    exit /b 1
)

if not exist "launcher.cs" (
    echo [ERREUR] Fichier launcher.cs introuvable.
    pause
    exit /b 1
)

if not exist "onlyoffice.ico" (
    if exist "App\DesktopEditors.exe" (
        powershell -NoProfile -Command "Add-Type -AssemblyName System.Drawing; $ico = [System.Drawing.Icon]::ExtractAssociatedIcon('App\DesktopEditors.exe'); $fs = New-Object IO.FileStream('onlyoffice.ico', 'Create'); $ico.Save($fs); $fs.Close()"
    )
)

if exist "onlyoffice.ico" (
    "%CSC%" /target:winexe /out:ONLYOFFICE_Portable.exe /win32icon:onlyoffice.ico launcher.cs
) else (
    "%CSC%" /target:winexe /out:ONLYOFFICE_Portable.exe launcher.cs
)

if %errorlevel% equ 0 (
    echo [OK] ONLYOFFICE_Portable.exe genere avec succes !
    if exist "onlyoffice.ico" del "onlyoffice.ico"
) else (
    echo [ERREUR] Echec de la compilation.
)

pause
endlocal
