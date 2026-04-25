using System.Reflection;

namespace JobPortalSystem.Application
{
    public static class AssemblyReference
    {
        public static Assembly Assembly => typeof(AssemblyReference).Assembly;
    }
}
