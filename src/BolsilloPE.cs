using System; using System.Diagnostics; using System.Drawing; using System.IO; using System.Runtime.InteropServices; using System.Windows.Forms;
public class AeroOptimizer : Form {
[DllImport("user32.dll")] static extern int GetSystemMetrics(int nIndex);
private Label lblStatus, lblGuide, lblClock;
private Button[] btns = new Button[60];
private int guideStep = 0;
private string[] guideMsgs = {
"MODO GUIADO [1/5]: Ejecuta [01. SystemInfo] o [02. Drivers PCI] para auditar hardware nativo.",
"MODO GUIADO [2/5]: Revisa particiones y NVMe con [11. DiskPart] o [12. Listar Discos].",
"MODO GUIADO [3/5]: Repara arranque con [21. Bootrec Scan] o [22. Rebuild BCD].",
"MODO GUIADO [4/5]: Levanta red con [31. WpeInit Red] o inicia el [MODO BOLSILLO-USB LIGERO].",
"MODO GUIADO [5/5]: Sistema verificado. Usa cualquiera de los 60 modulos o [60. Reiniciar PC]."
};
private int[] guideTargets = { 0, 10, 20, 30, 59 };
public AeroOptimizer() {
this.Text = "BolsilloPE Live ? 60 Modulos + Modo Guiado (MBR/UEFI)";
this.WindowState = FormWindowState.Maximized; this.Size = new Size(Math.Min(1180, Screen.PrimaryScreen.WorkingArea.Width), Math.Min(700, Screen.PrimaryScreen.WorkingArea.Height)); this.StartPosition = FormStartPosition.CenterScreen; this.Font = new Font("Consolas", 8.5f);
this.BackColor = Color.FromArgb(30, 33, 39);
this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
int w = GetSystemMetrics(0), h = GetSystemMetrics(1);
Panel topBar = new Panel { Location = new Point(0, 0), Size = new Size(1180, 36), BackColor = Color.FromArgb(20, 22, 26) };
Label title = new Label { Text = "[*] BolsilloPE Live  |  " + w + "x" + h + " Nativo (" + Environment.ProcessorCount + " CPU)", ForeColor = Color.FromArgb(46, 204, 113), Font = new Font("Consolas", 10f, FontStyle.Bold), Location = new Point(14, 9), AutoSize = true };
Button btnLightWin = new Button { Text = ">_ MODO BOLSILLO-USB LIGERO", Location = new Point(660, 4), Size = new Size(230, 28), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.8f, FontStyle.Bold), Cursor = Cursors.Hand };
btnLightWin.FlatAppearance.BorderSize = 0; btnLightWin.Click += (s, e) => LaunchLightWindows();
lblClock = new Label { Text = DateTime.Now.ToString("HH:mm:ss"), ForeColor = Color.FromArgb(220, 225, 230), Font = new Font("Consolas", 9.5f, FontStyle.Bold), Location = new Point(1085, 9), AutoSize = true };
Timer clk = new Timer { Interval = 1000 }; clk.Tick += (s, e) => lblClock.Text = DateTime.Now.ToString("HH:mm:ss"); clk.Start();
topBar.Controls.AddRange(new Control[] { title, btnLightWin, lblClock });
Panel guideBar = new Panel { Location = new Point(16, 46), Size = new Size(1132, 36), BackColor = Color.FromArgb(40, 44, 52) };
lblGuide = new Label { Text = guideMsgs[0], ForeColor = Color.FromArgb(241, 196, 15), Font = new Font("Consolas", 9f, FontStyle.Bold), Location = new Point(12, 9), Size = new Size(920, 20) };
Button btnNextStep = new Button { Text = "Siguiente Paso >>", Location = new Point(950, 5), Size = new Size(170, 26), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8.5f, FontStyle.Bold) };
btnNextStep.FlatAppearance.BorderSize = 0; btnNextStep.Click += (s, e) => AdvanceGuide();
guideBar.Controls.AddRange(new Control[] { lblGuide, btnNextStep });
lblStatus = new Label { Text = "[OK] Entorno BolsilloPE Live cargado en RAM. Sin restricciones.", ForeColor = Color.FromArgb(46, 204, 113), BackColor = Color.FromArgb(20, 22, 26), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10,0,0,0), Location = new Point(16, 616), Size = new Size(1132, 30) };
this.Controls.AddRange(new Control[] { topBar, guideBar, lblStatus });
string[,] tools = new string[60, 2] {
{"01. SystemInfo", "systeminfo | more"}, {"02. Drivers PCI", "pnputil /enum-drivers | more"}, {"03. Dispositivos", "pnputil /enum-devices /connected | more"}, {"04. CPU Info", "wmic cpu get name,numberofcores,numberoflogicalprocessors"}, {"05. RAM Info", "wmic memorychip get capacity,speed"},
{"06. GPU Info", "wmic path win32_VideoController get name,driverversion"}, {"07. BIOS / UEFI", "wmic bios get smbiosbiosversion,manufacturer"}, {"08. Placa Base", "wmic baseboard get product,manufacturer"}, {"09. Variables Env", "set | more"}, {"10. Tasklist", "tasklist | more"},
{"11. DiskPart", "diskpart.exe"}, {"12. Listar Discos", "wmic diskdrive get model,size,interfacetype"}, {"13. Volumenes", "wmic logicaldisk get name,freespace,size,filesystem"}, {"14. CHKDSK C:", "chkdsk C: /f"}, {"15. CHKDSK D:", "chkdsk D: /f"},
{"16. SMART Estado", "wmic diskdrive get model,status"}, {"17. MountVol", "mountvol | more"}, {"18. Defrag / Trim", "defrag C: /O"}, {"19. DISM Health", "dism /Online /Cleanup-Image /CheckHealth"}, {"20. Explorador", "notepad.exe"},
{"21. Bootrec Scan", "bootrec /scanos"}, {"22. Rebuild BCD", "bootrec /rebuildbcd"}, {"23. FixMBR", "bootrec /fixmbr"}, {"24. FixBoot", "bootrec /fixboot"}, {"25. BCDEdit Enum", "bcdedit /enum all | more"},
{"26. Regedit", "regedit.exe"}, {"27. SFC Scannow", "sfc /scannow"}, {"28. Servicios", "sc query | more"}, {"29. Arranque UEFI", "bcdedit /set {default} bootmenupolicy standard"}, {"30. Modo Seguro", "bcdedit /set {default} safeboot minimal"},
{"31. WpeInit Red", "wpeinit.exe"}, {"32. IPConfig All", "ipconfig /all | more"}, {"33. Flush DNS", "ipconfig /flushdns"}, {"34. Ping Google", "ping 8.8.8.8 -n 4"}, {"35. Netstat", "netstat -ano | more"},
{"36. Rutas Red", "route print | more"}, {"37. ARP Tabla", "arp -a"}, {"38. Netsh WLAN", "netsh wlan show interfaces"}, {"39. Reset Winsock", "netsh winsock reset"}, {"40. Firewall Off", "netsh advfirewall set allprofiles state off"},
{"41. Plan Alto Rend.", "powercfg /setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c"}, {"42. Sin Hibernar", "powercfg /h off"}, {"43. Bateria Report", "powercfg /batteryreport"}, {"44. Limpiar Temp", "del /q /f /s %TEMP%\\*"}, {"45. Ver Procesos", "wmic process get name,processid,workingsetsize | more"},
{"46. Matar Explorer", "taskkill /f /im explorer.exe"}, {"47. Iniciar Explorer", "start explorer.exe"}, {"48. Hora Sistema", "time /t & date /t"}, {"49. Calculadora", "calc.exe"}, {"50. Mapa Caracteres", "charmap.exe"},
{"51. CMD Admin", "cmd.exe"}, {"52. PowerShell", "powershell.exe"}, {"53. WMI Consola", "wbemtest.exe"}, {"54. PerfMon", "perfmon.exe"}, {"55. ResMon", "resmon.exe"},
{"56. MSInfo32", "msinfo32.exe"}, {"57. DirectX Diag", "dxdiag.exe"}, {"58. Apagar PC", "wpeutil shutdown"}, {"59. UEFI Firmware", "shutdown /r /fw /t 0"}, {"60. Reiniciar PC", "wpeutil reboot"}
};
for (int i = 0; i < 60; i++) {
int col = i % 10, row = i / 10, idx = i;
Button b = new Button { Text = tools[i, 0], Location = new Point(12 + col * ((Screen.PrimaryScreen.WorkingArea.Width - 24) / 10), 92 + row * ((Screen.PrimaryScreen.WorkingArea.Height - 140) / 6)), Size = new Size(((Screen.PrimaryScreen.WorkingArea.Width - 24) / 10) - 4, ((Screen.PrimaryScreen.WorkingArea.Height - 140) / 6) - 6), BackColor = Color.FromArgb(40, 44, 52), ForeColor = Color.FromArgb(220, 225, 232), FlatStyle = FlatStyle.Flat, Font = new Font("Consolas", 8f, FontStyle.Bold), Cursor = Cursors.Hand };
b.FlatAppearance.BorderColor = Color.FromArgb(62, 68, 81); b.FlatAppearance.BorderSize = 1;
string cmd = tools[i, 1], label = tools[i, 0];
b.Click += (s, e) => { try { if (cmd.EndsWith(".exe")) Process.Start(cmd); else Process.Start("cmd.exe", "/k " + cmd); lblStatus.Text = "[EXEC] " + label + " -> " + cmd; } catch (Exception ex) { lblStatus.Text = "[ERR] " + label + ": " + ex.Message; } if (idx == guideTargets[guideStep]) AdvanceGuide(); };
btns[i] = b; this.Controls.Add(b);
}
HighlightGuide();
}
private void LaunchLightWindows() {
try {
if (File.Exists(@"X:\Windows\System32\wpeinit.exe")) Process.Start(@"X:\Windows\System32\wpeinit.exe");
string wf = File.Exists(@"X:\Windows\System32\Winfile.exe") ? @"X:\Windows\System32\Winfile.exe" : @"C:\Windows\Win95Shutdown\Winfile.exe";
Form desk = new Form { Text = "Windows 95 LivePE", FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual, Bounds = Screen.PrimaryScreen.Bounds, BackColor = Color.FromArgb(0, 128, 128) };
Action<string, int, EventHandler> addIcon = (txt, yPos, act) => {
    Button ic = new Button { Text = txt, Location = new Point(22, yPos), Size = new Size(110, 66), BackColor = Color.FromArgb(0, 128, 128), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Tahoma", 8.2f, FontStyle.Bold), Cursor = Cursors.Hand };
    ic.FlatAppearance.BorderSize = 0; ic.Click += act; desk.Controls.Add(ic);
};
addIcon("[DIR]\nMi PC / WinFile", 24, (s, e) => { if (File.Exists(wf)) Process.Start(wf); else Process.Start("explorer.exe"); });
addIcon("[WEB]\nNavegador Web", 104, (s, e) => OpenMiniBrowser());
addIcon("[>_]\nMS-DOS Prompt", 184, (s, e) => Process.Start("cmd.exe"));
addIcon("[USB]\nUSB_Apps", 264, (s, e) => { foreach (DriveInfo d in DriveInfo.GetDrives()) { string p = Path.Combine(d.Name, "USB_Apps"); if (Directory.Exists(p)) { Process.Start("cmd.exe", "/k cd /d \"" + p + "\" & dir"); return; } } Process.Start("cmd.exe", "/k echo Carpeta USB_Apps lista"); });
Panel dock = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.FromArgb(192, 192, 192) };
Button bStart = new Button { Text = "Inicio (60 Modulos)", Location = new Point(4, 3), Size = new Size(165, 28), BackColor = Color.FromArgb(192, 192, 192), ForeColor = Color.Black, FlatStyle = FlatStyle.Standard, Font = new Font("Tahoma", 8.2f, FontStyle.Bold) };
bStart.Click += (s, e) => { this.WindowState = FormWindowState.Normal; this.TopMost = true; this.Activate(); this.TopMost = false; };
Button bWeb = new Button { Text = "[WEB] Navegador", Location = new Point(176, 3), Size = new Size(125, 28), BackColor = Color.FromArgb(192, 192, 192), ForeColor = Color.Black, FlatStyle = FlatStyle.Standard, Font = new Font("Tahoma", 8.2f, FontStyle.Bold) };
bWeb.Click += (s, e) => OpenMiniBrowser();
Button bExit = new Button { Text = "Salir Escritorio", Location = new Point(desk.Width - 125, 3), Size = new Size(118, 28), BackColor = Color.FromArgb(192, 192, 192), ForeColor = Color.Black, FlatStyle = FlatStyle.Standard, Font = new Font("Tahoma", 8.2f, FontStyle.Bold) };
bExit.Click += (s, e) => { desk.Close(); this.WindowState = FormWindowState.Normal; this.Activate(); };
dock.Controls.AddRange(new Control[] { bStart, bWeb, bExit }); desk.Controls.Add(dock);
desk.Show();
this.WindowState = FormWindowState.Minimized;
lblStatus.Text = "[OK] Escritorio Windows 95 (#008080) + Navegador Web listos.";
} catch (Exception ex) { lblStatus.Text = "[ERR] " + ex.Message; }
}
private void OpenMiniBrowser() {
Form bf = new Form { Text = "BolsilloPE Web (Sin ActiveX - 100% LivePE)", Size = new Size(880, 560), StartPosition = FormStartPosition.CenterScreen, TopMost = true };
Panel nav = new Panel { Dock = DockStyle.Top, Height = 34, BackColor = Color.FromArgb(192, 192, 192) };
TextBox urlBox = new TextBox { Location = new Point(10, 6), Width = 750, Text = "https://example.com", Font = new Font("Consolas", 9f) };
RichTextBox view = new RichTextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 27, 32), ForeColor = Color.FromArgb(230, 235, 240), Font = new Font("Consolas", 9.5f), ReadOnly = true };
Button bGo = new Button { Text = "Cargar", Location = new Point(770, 5), Size = new Size(85, 24) };
Action go = () => {
    string u = urlBox.Text.Trim(); if (!u.StartsWith("http")) u = "https://" + u;
    view.Text = "Conectando a " + u + " ...";
    System.Threading.Tasks.Task.Run(() => {
        try {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (System.Net.WebClient wc = new System.Net.WebClient()) {
                wc.Headers.Add("User-Agent", "BolsilloPE-Live/1.0");
                string html = wc.DownloadString(u);
                string clean = System.Text.RegularExpressions.Regex.Replace(html, "<script[^>]*>[\\s\\S]*?</script>|<style[^>]*>[\\s\\S]*?</style>", "");
                clean = System.Text.RegularExpressions.Regex.Replace(clean, "<[^>]+>", " ");
                clean = System.Net.WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(clean, "\\s{2,}", "\r\n")).Trim();
                bf.Invoke((Action)(() => view.Text = "URL: " + u + "\r\n====================================\r\n\r\n" + clean));
            }
        } catch (Exception ex) { bf.Invoke((Action)(() => view.Text = "Error de red (recuerda ejecutar [31. WpeInit Red] primero):\r\n" + ex.Message)); }
    });
};
bGo.Click += (s, e) => go();
urlBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; go(); } };
nav.Controls.AddRange(new Control[] { urlBox, bGo });
bf.Controls.Add(view); bf.Controls.Add(nav); bf.Show(); go();
}
private void AdvanceGuide() { guideStep = (guideStep + 1) % guideMsgs.Length; lblGuide.Text = guideMsgs[guideStep]; HighlightGuide(); }
private void HighlightGuide() { for (int i = 0; i < 60; i++) { btns[i].FlatAppearance.BorderColor = (i == guideTargets[guideStep]) ? Color.FromArgb(46, 204, 113) : Color.FromArgb(62, 68, 81); btns[i].FlatAppearance.BorderSize = (i == guideTargets[guideStep]) ? 2 : 1; } }
[STAThread] public static void Main() { Application.EnableVisualStyles(); Application.Run(new AeroOptimizer()); }
}



