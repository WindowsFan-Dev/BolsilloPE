@echo off
cls
echo === BOLSILLO-PE: INICIANDO RED Y NAVEGADOR WEB DOS ===
cd \WEB
if exist PCNTPK.COM PCNTPK.COM int=0x60
set WATTCP.CFG=C:\WEB
if exist LYNX.EXE (
    LYNX.EXE http://frogfind.com
    goto end
)
echo [!] Lynx preinstalado listo en \WEB\. Ejecuta LYNX.EXE http://frogfind.com
pause
:end
cd \
