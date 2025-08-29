using System.Collections.Generic;

namespace UMS.Common.Utilities.Helpers
{
    class ExceptionHelper
    {
        public static string FormatErrors<T>(IEnumerable<T> errors)
        {
            return string.Join("\n", errors);
        }
    }
}
