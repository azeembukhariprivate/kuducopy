// What can be done when a job ends: a sound, sleep, or shutting down (which can be called off).
using System.Diagnostics;
using System.Media;
using System.Runtime.InteropServices;

namespace Kuducopy.Core
{
    /// <summary>"When finished": sound, sleep or shut down.</summary>
    public static class Power
    {
        /// <summary>Plays Windows' sound for a job done (quietly nothing when there's no sound device).</summary>
        public static void Sound()
        {
            try { SystemSounds.Asterisk.Play(); }
            catch { /* no sound device */ }
        }

        /// <summary>Puts the PC to sleep.</summary>
        public static void Sleep()
        {
            try { SetSuspendState(false, false, false); }
            catch { /* not allowed */ }
        }

        /// <summary>Shuts down in 60 seconds, with Windows' own warning. CancelShutdown() stops it.</summary>
        public static void Shutdown()
        {
            Run("/s /t 60 /c \"KUDUCOPY finished copying. Windows will shut down in 60 seconds.\"");
        }

        /// <summary>Calls off a shutdown.</summary>
        public static void CancelShutdown() => Run("/a");

        /// <summary>Runs Windows' shutdown with these arguments.</summary>
        private static void Run(string args)
        {
            try { Process.Start(new ProcessStartInfo("shutdown.exe", args) { UseShellExecute = false, CreateNoWindow = true }); }
            catch { /* ignore */ }
        }

        /// <summary>Windows' call that puts the PC to sleep.</summary>
        [DllImport("powrprof.dll", SetLastError = true)]
        private static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);
    }
}
