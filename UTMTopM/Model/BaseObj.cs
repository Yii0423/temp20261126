using Singo.ATLP.UTMTop;
using System;
using System.Collections.Generic;
using System.Text;

namespace UTMTopCS.Model
{
    public class BaseObj
    {
        
        internal UTMTop utmTop = new UTMTop();

        public BaseObj(long id, string name)
        {
            Id=id;
            Name=name;
        }
        public BaseObj(UTMTop utmTop, long id, string name)
        {
            this.utmTop=utmTop;
            Id=id;
            Name=name;
        }

        public long Id { get;private set; }
        public string Name { get;private set; }

        public void ResultJudge(UTMResult result)
        {
            if(!result.Succeeded)
            {                
                throw new UException(result.Message);
            }                
        }
    }
}
