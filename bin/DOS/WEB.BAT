@echo off
cls
echo === BOLSILLO-PE: NAVEGADOR WEB MS-DOS ===
cd \WEB
if exist PCNTPK.COM PCNTPK.COM int=0x60
set WATTCP.CFG=C:\WEB
set LYNX_CFG=C:\WEB\LYNX.CFG
if exist LYNX.EXE goto runlynx
if exist HTGET.EXE goto runhtget
echo [!] No se encontro LYNX.EXE en C:\WEB. Archivos actuales:
dir /w
pause
goto end
:runlynx
LYNX.EXE http://frogfind.com
goto end
:runhtget
HTGET.EXE -o PAGE.HTM http://example.com
type PAGE.HTM | more
pause
:end
cd \
