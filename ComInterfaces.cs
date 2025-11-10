using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Com {

    [ComImport, Guid("DB01A1E3-A42B-11CF-8F20-00805F2CD064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IActiveScriptSite {
        [PreserveSig] int GetLCID(out int lcid);
        [PreserveSig] int GetItemInfo(string name, uint returnMask, [Out, MarshalAs(UnmanagedType.IUnknown)] out object item, [Out, MarshalAs(UnmanagedType.Interface)] out ITypeInfo typeInfo);
        [PreserveSig] int GetDocVersionString(out string version);
        [PreserveSig] int OnScriptTerminate(object result, System.Runtime.InteropServices.ComTypes.EXCEPINFO exceptionInfo);
        [PreserveSig] int OnStateChange(SCRIPTSTATE scriptState);
        [PreserveSig] int OnScriptError(IActiveScriptError scriptError);
        [PreserveSig] int OnEnterScript();
        [PreserveSig] int OnLeaveScript();
    }

    [ComImport, Guid("BB1A2AE1-A42B-11CF-8F20-00805F2CD064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IActiveScript {
        [PreserveSig] int SetScriptSite(IActiveScriptSite site);
        [PreserveSig] int GetScriptSite(ref Guid riid, out IntPtr site);
        [PreserveSig] int SetScriptState(SCRIPTSTATE state);
        [PreserveSig] int GetScriptState(out SCRIPTSTATE state);
        [PreserveSig] int Close();
        [PreserveSig] int AddNamedItem(string name, uint flags);
        [PreserveSig] int AddTypeLib(ref Guid typeLib, uint major, uint minor, uint flags);
        [PreserveSig] int GetScriptDispatch(string itemName, out object dispatch);
        [PreserveSig] int GetCurrentScriptThreadID(out uint uintthread);
        [PreserveSig] int GetScriptThreadID(uint win32ThreadId, out uint thread);
        [PreserveSig] int GetScriptThreadState(uint thread, out SCRIPTTHREADSTATE state);
        [PreserveSig] int InterruptScriptThread(uint thread, System.Runtime.InteropServices.ComTypes.EXCEPINFO exceptionInfo, uint flags);
        [PreserveSig] int Clone(out IActiveScript script);
    }

    [ComImport, Guid("BB1A2AE2-A42B-11CF-8F20-00805F2CD064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IActiveScriptParse {
        [PreserveSig] int InitNew();
        [PreserveSig] int AddScriptlet(string defaultName, string code, string itemName, string subItemName, string eventName, string delimiter, IntPtr sourceContextCookie, uint startingLineNumber, uint flags, out string name, out System.Runtime.InteropServices.ComTypes.EXCEPINFO exceptionInfo);
        [PreserveSig] int ParseScriptText(string code, string itemName, [MarshalAs(UnmanagedType.IUnknown)] object context, string delimiter, IntPtr sourceContextCookie, uint startingLineNumber, uint flags, out object result, out System.Runtime.InteropServices.ComTypes.EXCEPINFO exceptionInfo);
    }

    [ComImport, Guid("EAE1BA61-A4ED-11CF-8F20-00805F2CD064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IActiveScriptError {
        [PreserveSig] int GetExceptionInfo(out System.Runtime.InteropServices.ComTypes.EXCEPINFO exceptionInfo);
        [PreserveSig] int GetSourcePosition(out uint sourceContext, out uint lineNumber, out int characterPosition);
        [PreserveSig] int GetSourceLineText(out string sourceLine);
    }

    internal enum SCRIPTSTATE : int { SCRIPTSTATE_UNINITIALIZED = 0, SCRIPTSTATE_INITIALIZED = 5, SCRIPTSTATE_STARTED = 1, SCRIPTSTATE_CONNECTED = 2, SCRIPTSTATE_DISCONNECTED = 3, SCRIPTSTATE_CLOSED = 4 }
    internal enum SCRIPTTHREADSTATE : int { SCRIPTTHREADSTATE_NOTINSCRIPT = 0, SCRIPTTHREADSTATE_RUNNING = 1 }
    
    [ComImport]
    [Guid("00020400-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IDispatch
    {
        [PreserveSig]
        int GetTypeInfoCount(out int pctinfo);
        [PreserveSig]
        int GetTypeInfo(int iTInfo, int lcid, out ITypeInfo ppTInfo);
        [PreserveSig]
        int GetIDsOfNames(ref Guid riid, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 2)] string[] rgszNames, int cNames, int lcid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] int[] rgDispId);
        [PreserveSig]
        int Invoke(int dispIdMember, ref Guid riid, int lcid, short wFlags, ref System.Runtime.InteropServices.ComTypes.DISPPARAMS pDispParams, out object pVarResult, out System.Runtime.InteropServices.ComTypes.EXCEPINFO pExcepInfo, out uint pArgErr);
    }
}
