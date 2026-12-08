@echo off
cls
echo === BOLSILLO-PE: NAVEGADOR WEB PARA MS-DOS ===
if exist WEB\ARACHNE.BAT ( call WEB\ARACHNE.BAT & goto end )
if exist WEB\LYNX.EXE ( WEB\LYNX.EXE http://frogfind.com & goto end )
if exist WEB\HTGET.EXE ( WEB\HTGET.EXE -o PAGE.HTM http://example.com & type PAGE.HTM | more & goto end )
echo [!] Coloca Arachne (arachne.bat), Lynx (lynx.exe) o mTCP (htget.exe) en \USB_Apps\DOS\WEB\
echo Tip: Usa http://frogfind.com o http://68k.news para navegar ultra rapido en MS-DOS!
pause
:end
