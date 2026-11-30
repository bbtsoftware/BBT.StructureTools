using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xunit;

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// Required for NSubstitute/Castle DynamicProxy to proxy internal test types.
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("e03aad10-b9e8-401c-9a10-d74d814bf0a6")]

[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly)]
