using Singo.ATLP.UTMTop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UTMTopCS.Model;

namespace UTMTopCS.Helper
{
    internal class ExceptionHelper
    {
        internal static void exceptionJudge(UTMResult result)
        {
            if (!result.Succeeded)
                throw new UException($"命令执行异常，错误号：{result.Code},错误信息:{result.Message}");
        }

        internal static void exceptionJudge(List<UTMResult> resultList)
        {
            var errResult = resultList.FirstOrDefault(i => i.Succeeded==false);
            if (errResult.Equals(default(UTMResult)))
                throw new UException($"命令执行异常，错误号：{errResult.Code},错误信息:{errResult.Message}");
        }
    }
}
