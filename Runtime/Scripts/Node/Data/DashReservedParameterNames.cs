/*
 *	Created by:  Peter @sHTiF Stefcek
 */

namespace Dash
{
    public class DashReservedParameterNames
    {
        public static string TARGET = "target";
        public static string CONTROLLER = "controller";
        public static string EVENT = "event";
        public static string MOUSE_POSITION = "mouse_position";

        // Unused by Dash itself; kept so project code that mentions it keeps compiling.
        [System.Obsolete("Not used by Dash. Will be removed in a future version.")]
        public static string STOP_MODE = "stop_mode";
    }
}