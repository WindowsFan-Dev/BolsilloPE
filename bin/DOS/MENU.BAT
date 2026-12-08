@echo off
PATH=A:\;A:\FREEDOS\BIN;C:\
:menu
cls
echo ========================================================
echo      BOLSILLO-PE DOS MAX EDITION (@kojiroXD)
echo ========================================================
echo  [1] Limpiar archivos basura (*.TMP, *.BAK, *.OLD)
echo  [2] Revisar disco y sistema de archivos (DIR / CHKDSK)
echo  [3] Ver particiones y unidades (FDISK / TRUENAME)
echo  [4] Memoria y variables del sistema (MEM / SET)
echo  [W] Navegador Web DOS (Arachne / Lynx / FrogFind)
echo  [I] Instalar Windows / OS desde CD o USB (SETUP.EXE)
echo  [Q] Salir a consola MS-DOS libre
echo ========================================================
set /p op=Elige una opcion [1-4, W, I, Q]: 
if /i "%op%"=="Q" goto end
if /i "%op%"=="I" goto install
if /i "%op%"=="W" goto web
if "%op%"=="4" goto hw
if "%op%"=="3" goto part
if "%op%"=="2" goto chk
if "%op%"=="1" goto clean
goto menu

:clean
del /s /q C:\*.tmp 2>nul
del /s /q C:\*.bak 2>nul
echo Limpieza completada en C:\!
pause
goto menu

:chk
dir C:\ /w
if exist A:\FREEDOS\BIN\chkdsk.exe chkdsk C:
pause
goto menu

:part
if exist A:\FREEDOS\BIN\fdisk.exe (fdisk) else (echo Unidades activas: C:\ & vol C:)
pause
goto menu

:hw
mem /c
set
pause
goto menu

:web
call WEB.BAT
goto menu

:install
for %%d in (D E F G) do if exist %%d:\SETUP.EXE %%d:\SETUP.EXE
for %%d in (D E F G) do if exist %%d:\I386\WINNT.EXE %%d:\I386\WINNT.EXE
echo Inserta el CD/USB de Windows o Linux y vuelve a intentar.
pause
goto menu

:end
echo Consola MS-DOS lista. Escribe MENU para volver.
