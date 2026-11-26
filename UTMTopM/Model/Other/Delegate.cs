using System;
using System.Collections.Generic;
using System.Text;
using UTMTopCS.Model.Config;

namespace UTMTopCS.Model.Other
{
    public delegate void UStepEvent(UStepEnum stepEnum,int index);

    public delegate void ULoopEvent(ULoopEnum loopEnum);

    public delegate void USampleEvent(UValueObj uValueOb);

}
