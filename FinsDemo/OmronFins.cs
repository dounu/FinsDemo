using System;

namespace FinsDemo
{
    abstract class OmronFins
    {
        public abstract bool Connect();
        public abstract void Disconnect();
        public abstract short[] ReadDMShort(ushort address, ushort count = 1);
        public abstract ushort[] ReadDMUshort(ushort address, ushort count = 1);
        public abstract string ReadDMString(ushort address, ushort count = 1);
        public abstract int[] ReadDMInt(ushort address, ushort count = 1);
        public abstract UInt32[] ReadDMUint(ushort address, ushort count = 1);
        public abstract double[] ReadDMDouble(ushort address, ushort count = 1);
        public abstract float[] ReadDMFloat(ushort address, ushort count = 1);
        public abstract bool WriteShort(ushort address, short data);
        public abstract bool WriteUshort(ushort address, ushort data);
        public abstract bool WriteUint(ushort address, uint data);
        public abstract bool WriteInt(ushort address, int data);
        public abstract bool WriteFloat(ushort address, float data);
        public abstract bool WriteDouble(ushort address, double data);
        public abstract bool WriteString(ushort address, string data);


        public short[] AnalysisShort(byte[] response, ushort count = 1)
        {
            short[] values = new short[count];
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 2; // 跳过响应头
                values[i] = (short)((response[index] << 8) | response[index + 1]);// ushort  低8位，前8位左移
            }
            return values;
        }
        /// <summary>
        /// 解析响应（ushort）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public ushort[] AnalysisUshort(byte[] response, ushort count = 1)
        {
            ushort[] values = new ushort[count];
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 2; // 跳过响应头
                values[i] = (ushort)((response[index] << 8) | response[index + 1]);// ushort  低8位，前8位左移
            }
            return values;
        }
        /// <summary>
        /// 解析响应（String）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public string AnalysisString(byte[] response, ushort count = 1)
        {
            string values = string.Empty;
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 2; // 跳过响应头
                byte[] buffer = new byte[1];// 字节互换
                buffer[0] = (byte)response[index + 1];
                if (buffer[0] != 0x00) values += System.Text.Encoding.ASCII.GetString(buffer);
                buffer[0] = (byte)response[index];
                if (buffer[0] != 0x00) values += System.Text.Encoding.ASCII.GetString(buffer);
            }
            return values;
        }
        /// <summary>
        /// 解析响应（Int）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public int[] AnalysisInt(byte[] response, ushort count = 1)
        {

            int[] values = new int[count];
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 4; // 跳过响应头
                byte[] buffer = new byte[4];
                Array.Copy(response, index, buffer, 0, 4);
                buffer = ConvertType.Convert(buffer);// int  
                values[i] = (Int32)(buffer[0] << 24 |
                            buffer[1] << 16 |
                            buffer[2] << 8 |
                            buffer[3]);
            }
            return values;
        }
        /// <summary>
        /// 解析响应（uInt）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public UInt32[] AnalysisUint(byte[] response, ushort count = 1)
        {

            UInt32[] values = new UInt32[count];
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 4; // 跳过响应头
                byte[] buffer = new byte[4];
                Array.Copy(response, index, buffer, 0, 4);
                buffer = ConvertType.Convert(buffer);// uint  
                values[i] = (UInt32)(buffer[0] << 24 |
                                   buffer[1] << 16 |
                                   buffer[2] << 8 |
                                   buffer[3]);
            }
            return values;
        }
        /// <summary>
        /// 解析响应（Float）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public float[] AnalysisFloat(byte[] response, ushort count = 1)
        {
            float[] values = new float[count];
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 4; // 跳过响应头
                byte[] buffer = new byte[4];
                Array.Copy(response, index, buffer, 0, 4);
                buffer = ConvertType.Convert(buffer);// 按照字节编码顺序转换后再反转
                Array.Reverse(buffer);
                values[i] = BitConverter.ToSingle(buffer, 0);
            }
            return values;
        }
        /// <summary>
        /// 解析响应（Double）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public double[] AnalysisDouble(byte[] response, ushort count = 1)
        {
            double[] values = new double[count];
            for (int i = 0; i < count; i++)
            {
                int index = 14 + i * 8; // 跳过响应头
                byte[] buffer = new byte[8];
                Array.Copy(response, index, buffer, 0, 8);
                //5A 1D 3B 64 C7 DF 40 5E  <--
                //3B 64 5A 1D 40 5E C7 DF
                //40 5E C7 DF 3B 64 5A 1D
                //1D 5A 64 3B DF C7 5E 40
                buffer = ConvertType.Convert(buffer);// 按照字节编码顺序转换后再反转
                //5A 1D 3B 64 C7 DF 40 5E
                //3B 64 5A 1D 40 5E C7 DF
                //40 5E C7 DF 3B 64 5A 1D  <--
                //1D 5A 64 3B DF C7 5E 40
                Array.Reverse(buffer);
                //5A 1D 3B 64 C7 DF 40 5E
                //3B 64 5A 1D 40 5E C7 DF
                //40 5E C7 DF 3B 64 5A 1D  
                //1D 5A 64 3B DF C7 5E 40   <--
                values[i] = BitConverter.ToDouble(buffer, 0);
            }
            return values;
        }
        /// <summary>
        /// 解析写入返回命令
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <returns></returns>
        public bool AnalysisWritedResponse(byte[] response)
        {
            switch ((byte)response[13])
            {
                case 0x00: return true;
                case 0x01: return false;
                case 0x02: return false;
                case 0x03: return false;
                case 0x04: return false;
                case 0x05: return false;
                default: throw new AccessViolationException(nameof(response));
            }
        }
    }
}