using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Web.Script.Serialization;
using Com;

namespace JavaScript {

    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDispatch)]
    [Guid("C6D7E8F9-A0B1-C2D3-E4F5-A6B7C8D9E0F1")]
    [ProgId("JavaScript.Serializer")]
    public class Serializer {

        public string Serialize(object obj) {
            var serializer = new JavaScriptSerializer();
            var convertibleObject = ConvertObject(obj);
            return serializer.Serialize(convertibleObject);
        }

        private object ConvertObject(object obj) {
            if (obj == null || !Marshal.IsComObject(obj)) {
                return obj;
            }

            var dict = new Dictionary<string, object>();
            bool hasLength = false;
            bool hasPush = false;
            ITypeInfo typeInfo = null;
            IntPtr pUnk = IntPtr.Zero;
            IDispatch dispatch = null;

            try {
                pUnk = Marshal.GetIUnknownForObject(obj);
                Guid iid_idispatch = new Guid("00020400-0000-0000-C000-000000000046");
                if (Marshal.QueryInterface(pUnk, ref iid_idispatch, out IntPtr pDisp) != 0) return dict;

                try {
                    dispatch = Marshal.GetObjectForIUnknown(pDisp) as IDispatch;
                    if (dispatch == null) return dict;

                    try {
                        if (dispatch.GetTypeInfo(0, 0, out typeInfo) != 0) return dict;
                        InspectTypeInfo(obj, typeInfo, dict, ref hasLength, ref hasPush);
                    } finally {
                        if (dispatch != null) Marshal.ReleaseComObject(dispatch);
                    }
                } finally {
                    if (pDisp != IntPtr.Zero) Marshal.Release(pDisp);
                }
            }
            catch {}
            finally {
                if (typeInfo != null) Marshal.ReleaseComObject(typeInfo);
                if (pUnk != IntPtr.Zero) Marshal.Release(pUnk);
            }

            if (!hasLength) {
                try {
                    object lengthValue = obj.GetType().InvokeMember("length", BindingFlags.GetProperty, null, obj, null);
                    if (lengthValue != null) {
                        hasLength = true;
                        dict["length"] = ConvertObject(lengthValue); // Add to dict if found
                    }
                } catch {}
            }

            if (!hasPush && dispatch != null) { // Need dispatch object for GetIDsOfNames
                try {
                    Guid iidNull = Guid.Empty;
                    int[] dispIds = new int[1];
                    string[] names = new string[] { "push" };
                    int hr = dispatch.GetIDsOfNames(ref iidNull, names, 1, 0, dispIds);
                    if (hr == 0 && dispIds[0] != -1) { // S_OK and not DISPID_UNKNOWN
                        hasPush = true;
                    }
                } catch {}
            }

            if (hasLength && hasPush) {
                bool allOtherKeysNumeric = true;
                foreach (var key in dict.Keys) {
                    if (key == "length") continue;
                    if (!int.TryParse(key, out _)) {
                        allOtherKeysNumeric = false;
                        break;
                    }
                }

                if (allOtherKeysNumeric) {
                    int len = 0;
                    try { len = Convert.ToInt32(dict["length"]); } catch { }
                    
                    var list = new List<object>(new object[len]);
                    for (int i = 0; i < len; i++) {
                        if (dict.TryGetValue(i.ToString(), out var item)) {
                            list[i] = item;
                        }
                    }
                    return list;
                }
            }

            return dict;
        }

        private void InspectTypeInfo(object originalObj, ITypeInfo typeInfo, Dictionary<string, object> dict, ref bool hasLength, ref bool hasPush) {
            IntPtr pTypeAttr = IntPtr.Zero;
            try {
                typeInfo.GetTypeAttr(out pTypeAttr);
                var typeAttr = (System.Runtime.InteropServices.ComTypes.TYPEATTR)Marshal.PtrToStructure(pTypeAttr, typeof(System.Runtime.InteropServices.ComTypes.TYPEATTR));
                
                for (int i = 0; i < typeAttr.cVars; i++) {
                    IntPtr pVarDesc = IntPtr.Zero;
                    try {
                        typeInfo.GetVarDesc(i, out pVarDesc);
                        var varDesc = (System.Runtime.InteropServices.ComTypes.VARDESC)Marshal.PtrToStructure(pVarDesc, typeof(System.Runtime.InteropServices.ComTypes.VARDESC));
                        
                        string name;
                        typeInfo.GetDocumentation(varDesc.memid, out name, out _, out _, out _);

                        if (string.IsNullOrEmpty(name)) continue;
                        if (name == "length") {
                            hasLength = true;
                        }
                        if (dict.ContainsKey(name)) continue;

                        if (varDesc.varkind == VARKIND.VAR_DISPATCH) {
                            try {
                                object value = originalObj.GetType().InvokeMember("[DispID=" + varDesc.memid + "]", BindingFlags.GetProperty, null, originalObj, null);
                                dict[name] = ConvertObject(value);
                            } catch {}
                        }
                    } finally {
                        if (pVarDesc != IntPtr.Zero) typeInfo.ReleaseVarDesc(pVarDesc);
                    }
                }

                for (int i = 0; i < typeAttr.cFuncs; i++) {
                    IntPtr pFuncDesc = IntPtr.Zero;
                    try {
                        typeInfo.GetFuncDesc(i, out pFuncDesc);
                        var funcDesc = (System.Runtime.InteropServices.ComTypes.FUNCDESC)Marshal.PtrToStructure(pFuncDesc, typeof(System.Runtime.InteropServices.ComTypes.FUNCDESC));
                        
                        string name;
                        typeInfo.GetDocumentation(funcDesc.memid, out name, out _, out _, out _);

                        if (string.IsNullOrEmpty(name)) continue;

                        if (funcDesc.invkind == System.Runtime.InteropServices.ComTypes.INVOKEKIND.INVOKE_FUNC && name == "push") {
                            hasPush = true;
                        }

                        if (funcDesc.invkind == System.Runtime.InteropServices.ComTypes.INVOKEKIND.INVOKE_PROPERTYGET) {
                            if (dict.ContainsKey(name)) continue;
                            try {
                                object value = originalObj.GetType().InvokeMember("[DispID=" + funcDesc.memid + "]", BindingFlags.GetProperty, null, originalObj, null);
                                dict[name] = ConvertObject(value);
                            } catch {}
                        }
                    } finally {
                        if (pFuncDesc != IntPtr.Zero) typeInfo.ReleaseFuncDesc(pFuncDesc);
                    }
                }

                for (int i = 0; i < typeAttr.cImplTypes; i++) {
                    typeInfo.GetRefTypeOfImplType(i, out int hRefType);
                    ITypeInfo implTypeInfo = null;
                    try {
                        typeInfo.GetRefTypeInfo(hRefType, out implTypeInfo);
                        InspectTypeInfo(originalObj, implTypeInfo, dict, ref hasLength, ref hasPush);
                    } finally {
                        if (implTypeInfo != null) Marshal.ReleaseComObject(implTypeInfo);
                    }
                }
            } finally {
                if (pTypeAttr != IntPtr.Zero) typeInfo.ReleaseTypeAttr(pTypeAttr);
            }
        }
    }
}