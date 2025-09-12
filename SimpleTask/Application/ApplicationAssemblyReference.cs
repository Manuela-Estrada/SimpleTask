using System.Reflection;

namespace Application;

public class ApplicationAssemblyReference
{
    // This class is used to reference the Application assembly in the project.
    // It can be used to ensure that the Application assembly is included in the build.
    internal static readonly Assembly Assembly = typeof(ApplicationAssemblyReference).Assembly;
}