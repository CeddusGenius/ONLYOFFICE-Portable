using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

class Program
{
    static void Main(string[] args)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string appExe = Path.Combine(baseDir, @"App\DesktopEditors.exe");
        string dataDir = Path.Combine(baseDir, "Data");

        string localDir = Path.Combine(dataDir, "Local");
        string roamingDir = Path.Combine(dataDir, "Roaming");
        string profileDir = Path.Combine(dataDir, "Profile");
        string tempDir = Path.Combine(dataDir, "Temp");
        string regFile = Path.Combine(dataDir, "settings.reg");

        Directory.CreateDirectory(localDir);
        Directory.CreateDirectory(roamingDir);
        Directory.CreateDirectory(profileDir);
        Directory.CreateDirectory(tempDir);

        if (!File.Exists(appExe))
        {
            MessageBox.Show("Introuvable : " + appExe, "ONLYOFFICE Portable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // 1. Importe les réglages registre précédents s'ils existent
        if (File.Exists(regFile))
        {
            RunRegCommand("import \"" + regFile + "\"");
        }

        // 2. Prépare les arguments (glisser-déposer de documents .docx, .xlsx, .pptx...)
        string passedArgs = "";
        foreach (string arg in args)
        {
            passedArgs += string.Format("\"{0}\" ", arg);
        }

        ProcessStartInfo psi = new ProcessStartInfo(appExe, passedArgs.Trim());
        psi.WorkingDirectory = Path.GetDirectoryName(appExe);
        psi.UseShellExecute = false;

        psi.EnvironmentVariables["LOCALAPPDATA"] = localDir;
        psi.EnvironmentVariables["APPDATA"] = roamingDir;
        psi.EnvironmentVariables["USERPROFILE"] = profileDir;
        psi.EnvironmentVariables["TEMP"] = tempDir;
        psi.EnvironmentVariables["TMP"] = tempDir;

        // 3. Lance ONLYOFFICE et attend sa fermeture en arrière-plan (sans fenêtre CMD)
        using (Process proc = Process.Start(psi))
        {
            if (proc != null)
            {
                proc.WaitForExit();
            }
        }

        // 4. Sauvegarde les nouveaux réglages dans Data\settings.reg et nettoie le Registre hôte
        RunRegCommand("export \"HKCU\\Software\\ONLYOFFICE\" \"" + regFile + "\" /y");
        RunRegCommand("delete \"HKCU\\Software\\ONLYOFFICE\" /f");
    }

    static void RunRegCommand(string arguments)
    {
        ProcessStartInfo regPsi = new ProcessStartInfo("reg.exe", arguments);
        regPsi.CreateNoWindow = true;
        regPsi.UseShellExecute = false;
        using (Process regProc = Process.Start(regPsi))
        {
            if (regProc != null)
            {
                regProc.WaitForExit();
            }
        }
    }
}
