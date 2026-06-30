
using System;
public enum DateType
    {
        ABCD = 0,
        BADC = 1,
        CDAB = 2,
        DCBA = 3
    }
class OmronDateType
{
    
    public static DateType Type;
    /// <summary>
    /// 数据类型
    /// </summary>
    /// <returns></returns>
    public static int[] GetType()
    {
        switch ((int)Type)
        {
            case 0: return new int[] { 0, 1, 2, 3 };//ABCD
            case 1: return new int[] { 1, 0, 3, 2 };//BADC
            case 2: return new int[] { 2, 3, 0, 1 };//CDAB
            case 3: return new int[] { 3, 2, 1, 0 };//DCBA
            default: throw new AccessViolationException(nameof(Type));
        }
    }
}