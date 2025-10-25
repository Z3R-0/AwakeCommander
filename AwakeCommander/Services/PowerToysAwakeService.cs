using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;

namespace AwakeCommander.Services;
public class PowerToysAwakeService : IPowerToysAwakeService {
    private const string PowerToysRegPath = @"SOFTWARE\Microsoft\PowerToys";

    /// <inheritdoc/>
    public void ExpireAtEndOfDay() {
        InvokeAwakeCli("--expire-at=17:00:00");
    }

    /// <inheritdoc/>
    public void SetAwakeTime(int seconds) {
        if (seconds <= 0) throw new ArgumentOutOfRangeException(nameof(seconds), "Duration must be positive.");

        InvokeAwakeCli($"--time-limit {seconds}");
    }

    private static void InvokeAwakeCli(string arguments) {
        var exe = GetPowerToysAwakePath();
        var psi = new ProcessStartInfo {
            FileName = exe,
            Arguments = arguments,
            UseShellExecute = true
        };
        _ = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start PowerToys.Awake process.");
    }

    private static string GetPowerToysAwakePath() {
        // 1) Try registry
        var installDir = ReadInstallDirFromRegistry();
        if (!string.IsNullOrEmpty(installDir)) {
            var candidate = Path.Combine(installDir, "modules", "Awake", "PowerToys.Awake.exe");
            if (File.Exists(candidate)) return candidate;

            // sometimes InstallDir might directly contain the exe
            candidate = Path.Combine(installDir, "PowerToys.Awake.exe");
            if (File.Exists(candidate)) return candidate;
        }

        // 2) Common Program Files locations
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var candidates = new[] {
            Path.Combine(programFiles, "PowerToys", "modules", "Awake", "PowerToys.Awake.exe"),
            Path.Combine(programFilesX86, "PowerToys", "modules", "Awake", "PowerToys.Awake.exe")
        };

        foreach (var c in candidates) {
            if (File.Exists(c)) return c;
        }

        // 3) Try PATH
        var paths = Environment.GetEnvironmentVariable("PATH")?.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries) ?? [];
        foreach (var p in paths) {
            try {
                var c = Path.Combine(p, "PowerToys.Awake.exe");
                if (File.Exists(c)) return c;
            } catch {
                // ignore bad path entries
            }
        }

        throw new InvalidOperationException("PowerToys.Awake.exe not found. Ensure PowerToys is installed and accessible.");
    }

    private static string? ReadInstallDirFromRegistry() {
        foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 }) {
            try {
                using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
                using var sub = baseKey.OpenSubKey(PowerToysRegPath);
                var val = sub?.GetValue("InstallDir") as string;
                if (!string.IsNullOrEmpty(val)) return val;
            } catch {
                // ignore and try next view
            }
        }
        return null;
    }
}
