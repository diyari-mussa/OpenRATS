using System;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;

namespace Mono.Cecil.Rocks;

internal static class SecurityDeclarationRocks
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PermissionSet ToPermissionSet(this SecurityDeclaration self)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool TryProcessPermissionSetAttribute(SecurityDeclaration declaration, out PermissionSet set)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static PermissionSet CreatePermissionSet(SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IPermission CreatePermission(SecurityDeclaration declaration, SecurityAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CompleteSecurityAttribute(System.Security.Permissions.SecurityAttribute security_attribute, SecurityAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CompleteSecurityAttributeFields(System.Security.Permissions.SecurityAttribute security_attribute, SecurityAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CompleteSecurityAttributeProperties(System.Security.Permissions.SecurityAttribute security_attribute, SecurityAttribute attribute)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static System.Security.Permissions.SecurityAttribute CreateSecurityAttribute(Type attribute_type, SecurityDeclaration declaration)
	{
		throw new Exception("禁");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static SecurityDeclaration ToSecurityDeclaration(this PermissionSet self, SecurityAction action, ModuleDefinition module)
	{
		throw new Exception("禁");
	}

	static SecurityDeclarationRocks()
	{
		NETShieldRT.Execute();
	}
}
