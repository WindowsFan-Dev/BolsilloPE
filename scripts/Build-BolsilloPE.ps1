# Constructor Automatizado BolsilloPE (Base MS-DOS + Windows NT MBR/UEFI)
$ErrorActionPreference = "Stop"
$base = "C:\BolsilloPE_Build"
$adkRoot = "C:\Program Files (x86)\Windows Kits\10\Assessment and Deployment Kit"
$peArch = "$adkRoot\Windows Preinstallation Environment\amd64"
$oscdimg = "$adkRoot\Deployment Tools\amd64\Oscdimg\oscdimg.exe"
$etfs = "$adkRoot\Deployment Tools\amd64\Oscdimg\etfsboot.com"
$efisys = "$adkRoot\Deployment Tools\amd64\Oscdimg\efisys.bin"

if (!(Test-Path $oscdimg)) { Write-Host "Instala primero Windows ADK + WinPE Add-on: winget install Microsoft.WindowsADK Microsoft.WindowsADK.WinPEAddon" -ForegroundColor Yellow; exit }
New-Item -ItemType Directory -Force -Path "$base\Mount","$base\ISO\sources","$base\ISO\USB_Apps","$base\ISO\Drivers_User" | Out-Null
Copy-Item "$peArch\Media\*" "$base\ISO\" -Recurse -Force
Copy-Item "$peArch\en-us\winpe.wim" "$base\TempRaw.wim" -Force
Set-ItemProperty "$base\TempRaw.wim" -Name IsReadOnly -Value $false

dism /Mount-Image /ImageFile:"$base\TempRaw.wim" /index:1 /MountDir:"$base\Mount"
dism /Image:"$base\Mount" /Set-ScratchSpace:256
$ocs = "$peArch\WinPE_OCs"
foreach ($pkg in @("WinPE-WMI.cab","WinPE-NetFx.cab","WinPE-Scripting.cab","WinPE-StorageWMI.cab")) {
    if (Test-Path "$ocs\$pkg") { dism /Image:"$base\Mount" /Add-Package /PackagePath:"$ocs\$pkg" }
}
Copy-Item "$PSScriptRoot\..\bin\*.exe" "$base\Mount\Windows\System32\" -Force
"[LaunchApps]`r`n%SYSTEMROOT%\System32\wpeinit.exe`r`n%SYSTEMROOT%\System32\AutoRes.exe`r`n%SYSTEMROOT%\System32\BolsilloPE.exe" | Set-Content "$base\Mount\Windows\System32\winpeshl.ini" -Encoding ASCII
dism /Unmount-Image /MountDir:"$base\Mount" /Commit
dism /Export-Image /SourceImageFile:"$base\TempRaw.wim" /SourceIndex:1 /DestinationImageFile:"$base\ISO\sources\boot.wim" /Compress:max
Remove-Item "$base\TempRaw.wim" -Force
& $oscdimg -m -o -u2 -udfver102 -bootdata:"2#p0,e,b$etfs#pEF,e,b$efisys" "$base\ISO" "$base\BolsilloPE_MBR_UEFI.iso"
Write-Host "ISO BolsilloPE (MS-DOS + NT) generado en $base\BolsilloPE_MBR_UEFI.iso" -ForegroundColor Green
