using System;
using System.Collections.Generic;
using System.Text;

namespace UTMTopCS.Model
{
    /// <summary>
    /// UTMTopCs异常类
    /// </summary>
    public class UException:Exception
    {
        public UException(string errMsg):base(errMsg)
        {
            
        }


    }
}
