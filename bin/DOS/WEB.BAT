@echo off
cls
echo === BOLSILLO-PE: NAVEGADOR WEB MS-DOS ===
cd \WEB
if exist PCNTPK.COM PCNTPK.COM int=0x60
set WATTCP.CFG=C:\WEB
set LYNX_CFG=C:\WEB\LYNX.CFG
if exist LYNX.EXE (
    LYNX.EXE http://frogfind.com
    pause
    goto end
)
dir /w
echo [!] Ejecuta LYNX.EXE http://frogfind.com
pause
:end
cd \
