namespace SGOS_G3
{
    internal static class OSTypeAndExtensions
    {
        internal static string ToFullString(this OSType t)
        {
            if (t is OSType.DOS) return "DOS";
            else return "GUI";
        }
    }

    /// <summary>
    /// The operating system types for the installer.
    /// </summary>
    internal enum OSType
    {
        /// <summary>
        /// The DOS mode set on installation.
        /// </summary>
        DOS,

        /// <summary>
        /// The GUI mode set on installation. Contains graphical elements. (Not implemented yet)
        /// </summary>
        GUI
    }
}
