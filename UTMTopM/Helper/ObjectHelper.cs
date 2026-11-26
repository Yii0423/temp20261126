using Singo.ATLP.UTMTop;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace UTMTopCS.Helper
{
    internal class ObjectHelper
    {
        public static TTarget Convert<TSource, TTarget>(TSource source) where TTarget : new()
        {
            TTarget target = new TTarget();
            foreach (PropertyInfo sourceProp in typeof(TSource).GetProperties())
            {
                PropertyInfo targetProp = typeof(TTarget).GetProperty(sourceProp.Name);
                Debug.WriteLine(sourceProp.Name);
                if (targetProp != null && targetProp.CanWrite)
                {
                    try
                    {

                            targetProp.SetValue(target, sourceProp.GetValue(source));
                                              
                    }                    
                    catch(Exception ex) {
                        Debug.WriteLine(ex.Message);
                    }
                }
            }
            return target;
        }
    }
}
