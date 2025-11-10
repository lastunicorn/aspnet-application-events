using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

internal static class TraceHelper
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void TraceMethod()
    {
        StackTrace stackTrace = new StackTrace();
        StackFrame stackFrame = stackTrace.GetFrame(1);

        MethodBase method = stackFrame.GetMethod();
        
        string methodName = method.Name;
        string className = method.DeclaringType?.FullName ?? "Unknown Type";

        Trace.TraceInformation($"{className}.{methodName}");
    }
}