using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinsDemo
{
    class ConvertType:OmronDateType
    {
        /// <summary>
        /// 按照数据类型转换
        /// </summary>
        /// <param name="buffer">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public static byte[] Sort(byte[] buffer)
        {
            byte[] values =new byte[buffer.Length];
            Array.Copy(buffer,values,buffer.Length);
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < buffer.Length / 4; j++)
                {
                    values[(buffer.Length / 4) * i + j] = buffer[(buffer.Length / 4) * GetType()[i] + j];
                }
            }

            return values;
        }
        /// <summary>
        /// 归并排序字节数组
        /// </summary>
        /// <param name="buffer">源字节数组</param>
        /// <param name="left">左索引</param>
        /// <param name="right">右索引</param>
        /// <returns></returns>
        public static byte[] ByteSort(byte[] buffer, int left, int right)
        {
            int mid = left + (right - left) / 2;
            if (left + 1 >= right)
            {
                byte[] values = new byte[(right - left) * 2];
                Array.Copy(buffer, left, values, 0, (right - left) * 2);
                return values;
            }


            byte[] leftValues = new byte[mid + 1];
            leftValues = ByteSort(buffer, left, mid);
            byte[] rightValues = new byte[mid + 1];
            rightValues = ByteSort(buffer, mid + 1, right);

            byte[] margeValues = new byte[(right - left) + 1];
            Array.Copy(leftValues, 0, margeValues, 0, leftValues.Length);
            Array.Copy(rightValues, 0, margeValues, leftValues.Length, rightValues.Length);
            return Sort(margeValues);
        }
        /// <summary>
        /// 转换类型（2个字节时不转换）
        /// </summary>
        /// <param name="buffer">输入字节数组</param>
        /// <returns>输出转换后字节数组</returns>
        public static byte[] Convert(byte[] buffer)
        {

            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (buffer.Length / 4 < 0) return buffer;


            return ByteSort(buffer, 0, buffer.Length - 1);
        }
    }
}
