using System;

namespace Assets.Scripts.Tools.Base
{
    public static class ObjectAction
    {
        public static Type GetType<T>(this T argument)
        {
            return argument.GetType();
        }
    }
}
