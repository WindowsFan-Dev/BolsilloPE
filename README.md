# BolsilloPE — Kit Live USB Dual-Base (MS-DOS + Arquitectura Windows NT)
**Creado por [@kojiroXD](https://youtube.com) (`WindowsFan-Dev`)**

Entorno portátil de diagnóstico, rescate y optimización en RAM (~560–600 MB) diseñado bajo las **dos arquitecturas fundamentales del PC**:
1. **Base MS-DOS / FreeDOS (~15–20 MB):** Compatibilidad inmediata con hardware legacy BIOS/MBR antiguo (desde 386/486/Pentium y equipos Windows 95/98).
2. **Base Windows NT (~550 MB — `x86` / `x64`):** Aprovecha la arquitectura unificada de **Windows NT** (`ntoskrnl.exe` + subsistema Win32, compatible desde Windows 8.1 hasta Windows 11) ejecutando **BolsilloPE.exe** directamente como *shell* gráfico mediante `winpeshl.ini`.

## Características Principales
- **60 Herramientas Integradas + Modo Guiado:** Auditoría de hardware y drivers PCI, DiskPart, reparación BCD/MBR/UEFI, red (`wpeinit`), energía y diagnóstico.
- **AutoRes.exe:** Detecta y aplica automáticamente la resolución nativa máxima del monitor (evitando pantallas estiradas).
- **Modo Escritorio Ligero (`#008080`):** Entorno clásico en RAM con explorador de archivos, consola y navegador web sin dependencias COM/ActiveX.
- **Arranque Híbrido MBR + UEFI:** Un solo `.iso` capaz de iniciar tanto en BIOS tradicionales como en placas UEFI modernas.

## Cómo compilar tu ISO en 1 clic
1. Abre **PowerShell como Administrador** (con **Windows ADK + WinPE Add-on** instalados).
2. Ejecuta `.\scripts\Build-BolsilloPE.ps1`.
3. Graba `BolsilloPE_MBR_UEFI.iso` en tu pendrive con **Rufus** o **Ventoy**.
