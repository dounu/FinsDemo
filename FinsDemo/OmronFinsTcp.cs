using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

// Omron FINS功能码
//类型              功能码	名称  	功能	                      功能
//I/O区读写	         1	    1	    内存读取	                读取连续I/O内存区域数据
//                   1	    2	    内存写入	                向连续I/O内存区	
//                   1	    3       内存填充	                向特定范围I/O内存区填充相同的数据	
//                   1	    4	    非连续内存读取	            读取指定的非连续I/O内存区域数据	
//                   1	    5	    内存转移	                将非连续内存区的	
//参数区读写	     2	    1	    参数区读取	                读取连续参数区内容
//                   2	    2	    参数区写入	                写入连续参数区内容	
//                   2	    3	    参数区填充	                向特定范围参数区填充相同的内容	
//程序区读写	     3	    6	    程序读取	                读取UM（用户内存）区
//                   3	    7	    程序写入	                写入UM（用户内存）区	
//                   3	    8	    程序清除	                清除UM（用户内存）区	
//操作模式切换	     4	    1	    运行	                    将CPU单元操作模式切换为运行或监视
//                   4	    2	    停止	                    将CPU单元操作模式切换为编程	
//设备配置读取	     5	    1	    CPU单元数据读取	            读取CPU单元数据
//                   5	    2	    连接状态读取	            读取对应地址的模块数量	
//状态读取	         6	    1	    CPU单元状态读取	            读取CPU单元状态
//                   6	    20	    循环时间读取	            读取最大、最小和平均循环时间	
//时间数据读写	     7	    1	    时钟读取	                读取当前年、月、日、分、秒和星期几
//                   7	    2	    时钟写入	                改变当前年、月、日、分、秒和星期几	
//故障信息显示	     9	    20	    信息读取/清除	            读取和清除信息，读取故障和严重故障信息
//访问控制权限	     0C	    1	    获取访问权限	            只要没有其它设备持有访问权限，则获得访问权限
//                   0C  	2	    强制获取访问权限	        即使有其它设备持有访问权限，仍获得访问权限	
//                   0C  	3	    释放访问权限	            即使已经持有访问权限，仍释放访问权限	
//错误日志	         21	    1	    清除错误	                清除错误或报警
//                   21  	2	    读取错误日志	            读取错误日志	
//                   21  	3	    清除若无日志	            清除错误日志指针	
//FINS登入日志	     21	    40	    FINS登入日志读取	        CPU单元自动保存有执行过FINS登入命令的日志。这条命令读取此日志。
//                   21  	41	    FINS登入日志清除	        清除FINS登入列表	
//文件内存	         22	    1	    文件名读取	                读取文件内存区数据
//                   22  	2	    单个文件读取	            从某个文件中的指定位置读取特定长度的文件数据	
//                   22  	3	    单个文件写入	            从某个文件中的指定位置写入特定长度的文件数据	
//                   22  	4	    文件内存格式化	            格式化文件内存	
//                   22  	5	    文件删除	                从文件内存中删除指定文件	
//                   22  	7	    文件复制	                在系统中将某些文件复制到其他位置	
//                   22  	8	    重命名文件	                改变一个文件的名字	
//                   22  	0A	    内存区间数据转移1	        在I/O内存和文件内存间转移或比较数据	
//                   22  	0B	    内存区间数据转移2	        在参数区和文件内存间转移或比较数据	
//                   22  	0C	    内存区间数据转移3	        在用户内存和文件内存间转移或比较数据	
//                   22  	15	    创建/删除文件夹	            创建或删除一个文件夹	
//                   22  	20	    存储盒转移	                在存储盒与CPU单元间转移和修改数据
//                                  （只针对CP1H，CP1LCPU单元）
//调试	             23     1	    强制设置/重置	            强制设置或重置位，或推出强制设置状态
//                   23  	2	    强制设置/重置取消	        取消所有强制设置或重置过的位	
///
// 存储区代码对照表
// 存储区名称        数据类型        CP系列代码      操作方式
//                                   (16进制)
// CIO                  BIT             30
// WR                   BIT             31              1读
// HR                   BIT             32
// AR                   BIT             33              2写
// CIO                  WORD            B0
// WR                   WORD            B1
// HR                   WORD            B2
// DM                   WORD            82
// Tips：FINS指令最大可读取538个字节，一条命令不能超过1114个字符
/// <summary>
/// 
/// </summary>
namespace FinsDemo
{
    class OmronFinsTcp : OmronFins
    {
        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private string _ipAddress;
        private int _port;
        public OmronFinsTcp(string ip, int port = 9600)
        {
            this._ipAddress = ip;
            this._port = port;
        }
        public override bool Connect()
        {
            try
            {
                _tcpClient = new TcpClient();
                _tcpClient.Connect(IPAddress.Parse(_ipAddress), _port);
                _tcpClient.ReceiveTimeout = 3000;
                _tcpClient.SendTimeout = 3000;
                _stream = _tcpClient.GetStream();

                // 发送连接请求（FINS头）
                return SendConnectionRequest();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接失败: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// 读取数据解析响应（short）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override short[] ReadDMShort(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, count);
            return AnalysisShort(response, count);
        }
        /// <summary>
        /// 读取数据解析响应（ushort）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override ushort[] ReadDMUshort(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, count);
            return AnalysisUshort(response, count);
        }
        /// <summary>
        /// 读取数据解析响应（String）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override string ReadDMString(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, count);
            return AnalysisString(response, count);
        }
        /// <summary>
        /// 读取数据解析响应（Int）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override int[] ReadDMInt(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, (ushort)(count * 2));//int类型占2个通道4个字节
            return AnalysisInt(response, count);
        }
        /// <summary>
        /// 读取数据解析响应（uInt）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override UInt32[] ReadDMUint(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, (ushort)(count * 2));//uint类型占2个通道4个字节
            return AnalysisUint(response, count);
        }
        /// <summary>
        /// 读取数据解析响应（Double）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override double[] ReadDMDouble(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, (ushort)(count * 4));//double类型占4个通道8个字节
            return AnalysisDouble(response, count);
        }
        /// <summary>
        /// 读取数据解析响应（Float）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override float[] ReadDMFloat(ushort address, ushort count = 1)
        {
            byte[] response = ReadDM(address, (ushort)(count * 2));//double类型占4个通道8个字节
            return AnalysisFloat(response, count);
        }
        /// <summary>
        /// 写入数据（short）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteShort(ushort address, short data)
        {
            byte[] dataFrame = new byte[2];
            dataFrame[0] = (byte)((data >> 8) & 0xff);
            dataFrame[1] = (byte)(data & 0xff);
            byte[] response = WriteDM(address, dataFrame);
            return AnalysisWritedResponse(response);
        }
        /// <summary>
        /// 写入数据（ushort）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteUshort(ushort address, ushort data)
        {
            byte[] dataFrame = new byte[2];
            dataFrame[0] = (byte)((data >> 8) & 0xff);
            dataFrame[1] = (byte)(data & 0xff);
            byte[] response = WriteDM(address, dataFrame);
            return AnalysisWritedResponse(response);
        }
        /// <summary>
        /// 写入数据（uInt）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteUint(ushort address, uint data)
        {
            byte[] dataFrame = new byte[4];
            dataFrame[0] = (byte)((data >> 24) & 0xff);
            dataFrame[1] = (byte)((data >> 16) & 0xff);
            dataFrame[2] = (byte)((data >> 8) & 0xff);
            dataFrame[3] = (byte)(data & 0xff);
            byte[] response = WriteDM(address, dataFrame,2);
            return AnalysisWritedResponse(response);
        }

        /// <summary>
        /// 写入数据（Int）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteInt(ushort address, int data)
        {
            byte[] dataFrame = new byte[4];
            dataFrame[0] = (byte)((data >> 24) & 0xff);
            dataFrame[1] = (byte)((data >> 16) & 0xff);
            dataFrame[2] = (byte)((data >> 8) & 0xff);
            dataFrame[3] = (byte)(data & 0xff);
            byte[] response = WriteDM(address, dataFrame,2);
            return AnalysisWritedResponse(response);
        }
        /// <summary>
        /// 写入数据（Float）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteFloat(ushort address, float data)
        {
            byte[] dataFrame = BitConverter.GetBytes(data);
            //BitConverter得到的数组是反的，这里用Array.Reverse反转
            Array.Reverse(dataFrame);
            byte[] response = WriteDM(address, dataFrame, 2);
            return AnalysisWritedResponse(response);
        }
        /// <summary>
        /// 写入数据（Double）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteDouble(ushort address, double data)
        {
            byte[] dataFrame = BitConverter.GetBytes(data);
            //BitConverter得到的数组是反的，这里用Array.Reverse反转
            Array.Reverse(dataFrame);
            byte[] response = WriteDM(address, dataFrame, 4);
            return AnalysisWritedResponse(response);
        }
        /// <summary>
        /// 写入数据（String）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>
        public override bool WriteString(ushort address, string data)
        {
            DateType type = OmronDateType.Type;
            OmronDateType.Type = DateType.ABCD;
            byte[] dataFrame = new byte[data.Length%2==0?data.Length:data.Length+1];
            Array.Copy(Encoding.ASCII.GetBytes(data),dataFrame,data.Length) ;
            for (int i = 0; i < data.Length; i += 2)
            {
                //if ((data.Length - i) / 2 == 0) break;
                byte buffer = dataFrame[i];
                dataFrame[i] = dataFrame[i + 1];// 字节互换
                dataFrame[i + 1] = buffer;
            }
            byte[] response = WriteDM(address, dataFrame, (UInt16)dataFrame.Length);
            OmronDateType.Type = type;
            return AnalysisWritedResponse(response);
        }
        
        /// <summary>
        /// 发送FINS连接请求
        /// </summary>
        private bool SendConnectionRequest()
        {
            // FINS TCP连接请求帧
            byte[] connectionRequest = new byte[20];

            // 头部（固定）
            connectionRequest[0] = 0x46; // 'F'
            connectionRequest[1] = 0x49; // 'I'
            connectionRequest[2] = 0x4E; // 'N'
            connectionRequest[3] = 0x53; // 'S'

            // 长度（24字节）
            connectionRequest[4] = 0x00;
            connectionRequest[5] = 0x00;
            connectionRequest[6] = 0x00;
            connectionRequest[7] = 0x0C; // 20

            // 命令代码（连接）
            connectionRequest[8] = 0x00;
            connectionRequest[9] = 0x00;
            connectionRequest[10] = 0x00;
            connectionRequest[11] = 0x00; // 返回01即握手成功

            // 错误代码
            connectionRequest[12] = 0x00;
            connectionRequest[13] = 0x00;
            connectionRequest[14] = 0x00;
            connectionRequest[15] = 0x00;

            connectionRequest[16] = 0x00;
            connectionRequest[17] = 0x00;
            connectionRequest[18] = 0x00;
            // 客户端节点信息
            connectionRequest[19] = 0x03; // 网络号

            // 发送请求
            _stream.Write(connectionRequest, 0, connectionRequest.Length);

            Console.WriteLine("握手请求Ascii码：" + BitConverter.ToString(connectionRequest));
            // 接收响应
            byte[] response = new byte[24];
            int bytesRead = _stream.Read(response, 0, response.Length);

            Console.WriteLine("握手响应Ascii码：" + BitConverter.ToString(response));
            switch (Convert.ToString(response[15], 16))
            {
                case "01":
                    Console.WriteLine("头部不是“FINS”");
                    break;
                case "02":
                    Console.WriteLine("数据长度过长");
                    break;
                case "03":
                    Console.WriteLine("该命令不被支持");
                    break;
                case "20":
                    Console.WriteLine("所有连接正在使用");
                    break;
                case "21":
                    Console.WriteLine("指定的节点已被连接");
                    break;
                case "22":
                    Console.WriteLine("尝试从未指定IP地址访问受保护节点");
                    break;
                case "23":
                    Console.WriteLine("客户端FINS节点地址超出范围");
                    break;
                case "24":
                    Console.WriteLine("客户端和服务端正在使用相同的FINS节点地址");
                    break;
                case "25":
                    Console.WriteLine("所有可用于分配的节点地址均以使用");
                    break;
                default:
                    break;
            }
            return bytesRead == 24 && response[15] == 0x00;
        }
        /// <summary>
        /// 构建FINS指令头
        /// </summary>
        private byte[] BuildFinsHeader(byte[] command)
        {
            byte[] header = new byte[16 + command.Length];

            // FINS头部标识
            header[0] = 0x46; // 'F'
            header[1] = 0x49; // 'I'
            header[2] = 0x4E; // 'N'
            header[3] = 0x53; // 'S'

            // 命令长度
            int length = command.Length + 8; // 命令长度 + 8字节FINS头
            header[4] = (byte)((length >> 24) & 0xFF);
            header[5] = (byte)((length >> 16) & 0xFF);
            header[6] = (byte)((length >> 8) & 0xFF);
            header[7] = (byte)(length & 0xFF);

            // 命令代码（内存区读写）
            header[8] = 0x00;
            header[9] = 0x00;
            header[10] = 0x00;
            header[11] = 0x02; // 固定

            // 错误代码
            header[12] = 0x00;
            header[13] = 0x00;
            header[14] = 0x00;
            header[15] = 0x00;

            // 复制命令数据
            Array.Copy(command, 0, header, 16, command.Length);

            return header;
        }
        /// <summary>
        /// 发送FINS命令并接收响应
        /// </summary>
        private byte[] SendFinsCommand(byte[] command)
        {
            try
            {
                Console.WriteLine("发送Ascii码：" + BitConverter.ToString(command));
                // 发送命令
                _stream.Write(command, 0, command.Length);

                // 接收响应头（前16字节）
                byte[] responseHeader = new byte[16];
                int headerBytes = _stream.Read(responseHeader, 0, 16);



                if (headerBytes != 16)
                    throw new Exception("响应头长度不正确");

                // 获取响应数据长度
                int dataLength = (responseHeader[7] << 0) |
                               (responseHeader[6] << 8) |
                               (responseHeader[5] << 16) |
                               (responseHeader[4] << 24);
                dataLength -= 8; // 减去FINS头长度
                // 接收响应数据
                byte[] responseData = new byte[dataLength];
                int totalBytesRead = 0;

                while (totalBytesRead < dataLength)
                {
                    int bytesRead = _stream.Read(responseData, totalBytesRead, dataLength - totalBytesRead);
                    if (bytesRead == 0) break;
                    totalBytesRead += bytesRead;
                }

                string str_responseHeader = BitConverter.ToString(responseHeader);
                string str_responseData = BitConverter.ToString(responseData);
                Console.WriteLine($"响应Ascii码：{str_responseHeader}-{str_responseData}");

                if (responseData[13] != 0x00)
                {
                    Console.WriteLine("响应错误码：" + Convert.ToString(responseData[13], 16));
                    //return null;
                }
                return responseData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发送命令失败: {ex.Message}");
                return null;
            }
        }

        // 读取时发送的命令
        // Header        4字节          46 49 4E 53                     固定值为46 49 4E 53，即FINS
        // Length        4字节          字节计数                        固定值为00 00 00 1A，即26
        // Command       4字节          命令                            固定值为00 00 00 02，即2
        // Error Cord    4字节          错误码                          固定值为00 00 00 00，即0
        // ICF           1字节                                      读取固定值为0x80
        // RSV           1字节                                          固定值为0
        // GCT           1字节                                          固定值为2  当跨8个网络层与CPU单元通信时在2.0或更高版本中，设置GCT(网关计数:通过的桥的数量)通过)到07十六进制当发送一个鳍命令。否则，设置GCT到02十六进制(见注)时发送。当接收到鳍响应时，GCT为为通过的每个桥(网络)和接收结果值。此值供系统使用。
        // DNA           1字节          目标网络号                      固定值为0
        // DA1           1字节          目标节点号（PLC的IP最后一位）   00-FE（0-255）
        // DA2           1字节          目标单元号                      固定值为0
        // SNA           1字节          源网络号                        固定值为0
        // SA1           1字节          源节点号（PC的IP最后一位）      00-FE（0-255）
        // SA2           1字节          源单元号                        固定值为0
        // SID           1字节                                          固定值为0
        // MRC           1字节          主请求代码                      固定值为1
        // SRC           1字节          子请求代码                      固定值为1
        // Area          1字节          内存区域                        DM区 = 0x82,
        // Address       3字节          起始地址                        起始地址（2字节）+位地址（1字节，0表示字访问）
        // Length        2字节          读取长度
        ///
        // 读取时返回的命令
        // Header        4字节          46 49 4E 53                     固定值为46 49 4E 53，即FINS
        // Length        4字节          字节计数                        
        // Command       4字节          命令                            固定值为00 00 00 02，即2
        // Error Cord    4字节          错误码                          固定值为00 00 00 00，即0
        // ICF           1字节                                      读取固定值为0xC0
        // RSV           1字节                                          固定值为0
        // GCT           1字节                                          固定值为2  当跨8个网络层与CPU单元通信时在2.0或更高版本中，设置GCT(网关计数:通过的桥的数量)通过)到07十六进制当发送一个鳍命令。否则，设置GCT到02十六进制(见注)时发送。当接收到鳍响应时，GCT为为通过的每个桥(网络)和接收结果值。此值供系统使用。
        // DNA           1字节          目标网络号                      固定值为0
        // DA1           1字节          目标节点号（PLC的IP最后一位）   00-FE（0-255）
        // DA2           1字节          目标单元号                      固定值为0
        // SNA           1字节          源网络号                        固定值为0
        // SA1           1字节          源节点号（PC的IP最后一位）      00-FE（0-255）
        // SA2           1字节          源单元号                        固定值为0
        // SID           1字节                                          固定值为0
        // MRC           1字节          主请求代码                      固定值为1
        // SRC           1字节          子请求代码                      固定值为1
        // Error Cord    2字节          错误码                          
        // Value         length*2字节   变量数值
        ///
        //读取时响应的错误码
        //0000    正常结束
        //0001    服务取消
        //0101    本地节点不在网络中
        //0102    令牌超时
        //0103    重试失败（重试次数超过限制）
        //0104    发送帧数量过多
        //0105    节点地址范围错误
        //0106    节点地址重复
        //0201    目标节点不在网络中
        //0202    指定的单元不存在
        //0201    目标节点不在网络中
        //020
        //020
        //020
        //020
        //020
        /// <summary>
        /// 读取DM区数据（16位）
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="count">读取字数</param>
        private byte[] ReadDM(ushort address, ushort count = 1)
        {
            byte[] command = new byte[18];

            // 命令头
            command[0] = 0x80; // ICF                              读取固定值为0x80
            command[1] = 0x00; // RSV                                  固定值为0
            command[2] = 0x02; // GCT                                  固定值为2
            command[3] = 0x00; // DNA  目标网络号                      固定值为0
            command[4] = 0x65; // DA1  目标节点号（PLC的IP最后一位）   00-FE（0-255）
            command[5] = 0x00; // DA2  目标单元号                      固定值为0
            command[6] = 0x00; // SNA  源网络号                        固定值为0
            command[7] = 0x03; // SA1  源节点号（PC的IP最后一位）      00-FE（0-255）
            command[8] = 0x00; // SA2  源单元号                        固定值为0
            command[9] = 0x00; // SID                                  固定值为0

            // 读取命令
            command[10] = 0x01; // MRC  主请求代码                     固定值为1
            command[11] = 0x01; // SRC  子请求代码                     固定值为1

            // 内存区域（Area）1个字节
            command[12] = 0x82; // DM区 = 0x82

            // 起始地址+位地址（Address）3个字节
            command[13] = (byte)((address >> 8) & 0xFF);
            command[14] = (byte)(address & 0xFF);
            command[15] = 0x00; // 位地址（0表示字访问）

            // 读取长度（Length）2个字节
            command[16] = (byte)((count >> 8) & 0xFF);
            command[17] = (byte)(count & 0xFF);

            // 发送命令
            byte[] response = SendFinsCommand(BuildFinsHeader(command));

            if (response == null || response.Length < 2)
                return null;
            return response;
        }
        /// <summary>
        /// 解析响应（short）
        /// </summary>
        /// <param name="response">返回响应的字节数组</param>
        /// <param name="count">读取字数</param>
        /// <returns></returns>

        // 写入时发送的命令
        // Header        4字节          46 49 4E 53                     固定值为46 49 4E 53，即FINS
        // Length        4字节          字节计数                        固定值为00 00 00 1A，即26
        // Command       4字节          命令                            固定值为00 00 00 02，即2
        // Error Cord    4字节          错误码                          固定值为00 00 00 00，即0
        // ICF           1字节                                      读取固定值为0x80
        // RSV           1字节                                          固定值为0
        // GCT           1字节                                          固定值为2  当跨8个网络层与CPU单元通信时在2.0或更高版本中，设置GCT(网关计数:通过的桥的数量)通过)到07十六进制当发送一个鳍命令。否则，设置GCT到02十六进制(见注)时发送。当接收到鳍响应时，GCT为为通过的每个桥(网络)和接收结果值。此值供系统使用。
        // DNA           1字节          目标网络号                      固定值为0
        // DA1           1字节          目标节点号（PLC的IP最后一位）   00-FE（0-255）
        // DA2           1字节          目标单元号                      固定值为0
        // SNA           1字节          源网络号                        固定值为0
        // SA1           1字节          源节点号（PC的IP最后一位）      00-FE（0-255）
        // SA2           1字节          源单元号                        固定值为0
        // SID           1字节                                          固定值为0
        // MRC           1字节          主请求代码                      固定值为1
        // SRC           1字节          子请求代码                      固定值为1
        // Area          1字节          内存区域                        DM区 = 0x82,
        // Address       3字节          起始地址                        起始地址（2字节）+位地址（1字节，0表示字访问）
        // Length        2字节          写入长度
        ///
        // 写入时返回的命令
        // Header        4字节          46 49 4E 53                     固定值为46 49 4E 53，即FINS
        // Length        4字节          字节计数                        
        // Command       4字节          命令                            固定值为00 00 00 02，即2
        // Error Cord    4字节          错误码                          固定值为00 00 00 00，即0
        // ICF           1字节                                      读取固定值为0xC0
        // RSV           1字节                                          固定值为0
        // GCT           1字节                                          固定值为2  当跨8个网络层与CPU单元通信时在2.0或更高版本中，设置GCT(网关计数:通过的桥的数量)通过)到07十六进制当发送一个鳍命令。否则，设置GCT到02十六进制(见注)时发送。当接收到鳍响应时，GCT为为通过的每个桥(网络)和接收结果值。此值供系统使用。
        // DNA           1字节          目标网络号                      固定值为0
        // DA1           1字节          目标节点号（PLC的IP最后一位）   00-FE（0-255）
        // DA2           1字节          目标单元号                      固定值为0
        // SNA           1字节          源网络号                        固定值为0
        // SA1           1字节          源节点号（PC的IP最后一位）      00-FE（0-255）
        // SA2           1字节          源单元号                        固定值为0
        // SID           1字节                                          固定值为0
        // MRC           1字节          主请求代码                      固定值为1
        // SRC           1字节          子请求代码                      固定值为1
        // Error Cord    2字节          错误码
        ///
        // 写入时响应的错误码
        // 0000    正常结束
        // 0001    服务取消
        // 0101    本地节点不在网络中
        // 0102    令牌超时
        // 0103    重试失败（重试次数超过限制）
        // 0104    发送帧数量过多
        // 0105    节点地址范围错误
        // 0106    节点地址重复
        // 0201    目标节点不在网络中
        // 0202    指定的单元不存在
        // 0201    目标节点不在网络中
        // 020
        // 020
        // 020
        // 020
        // 020
        /// <summary>
        /// 构建写入DM区数据帧命令
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="dataFrame">写入数据的字节数组</param>
        /// <param name="count">写入字数</param>
        /// <returns>响应报文</returns>
        private byte[] BuildWriteDMFrame(ushort address, byte[] dataFrame, ushort count = 1)
        {
            byte[] command = new byte[18 + count * 2];

            // 命令头
            command[0] = 0x80; // ICF                              写入固定值为0x80
            command[1] = 0x00; // RSV                                  固定值为0
            command[2] = 0x02; // GCT                                  固定值为2（网关计数：通过的桥的数量  02/07）
            command[3] = 0x00; // DNA  目标网络号                      固定值为0
            command[4] = 0x65; // DA1  目标节点号（PLC的IP最后一位）   00-FE（0-255）
            command[5] = 0x00; // DA2  目标单元号                      固定值为0
            command[6] = 0x00; // SNA  源网络号                        固定值为0
            command[7] = 0x03; // SA1  源节点号（PC的IP最后一位）      00-FE（0-255）
            command[8] = 0x00; // SA2  源单元号                        固定值为0
            command[9] = 0x00; // SID                                  固定值为0

            // 读取命令
            command[10] = 0x01; // MRC  主请求代码                     固定值为1
            command[11] = 0x02; // SRC  子请求代码                     固定值为2

            // 内存区域（Area）1个字节
            command[12] = 0x82; // DM区 = 0x82

            // 起始地址+位地址（Address）3个字节
            command[13] = (byte)((address >> 8) & 0xFF);
            command[14] = (byte)(address & 0xFF);
            // 读取长度（Length）2个字节(默认长度为1)
            command[15] = (byte)((count >> 16) & 0xFF);
            command[16] = (byte)((count >> 8) & 0xFF);
            command[17] = (byte)(count & 0xFF);

            Array.Copy(dataFrame, 0, command, 18, dataFrame.Length);
            command = BuildFinsHeader(command);
            return command;
        }
        /// <summary>
        /// 构建写入DM区数据帧命令
        /// </summary>
        /// <param name="address">DM地址（如100表示D100）</param>
        /// <param name="dataFrame">写入数据的字节数组</param>
        /// <param name="count">写入字数</param>
        /// <returns>响应报文</returns>
        private byte[] WriteDM(ushort address, byte[] dataFrame, ushort count = 1)
        {
            byte[] command = BuildWriteDMFrame(address, ConvertType.Convert(dataFrame), count);
            byte[] response = SendFinsCommand(command);
            Console.WriteLine("写入数据响应Ascii码：" + BitConverter.ToString(response));
            if (response == null || response.Length < 2)
                return null;
            return response;
        }
        public override void Disconnect()
        {
            try
            {
                _tcpClient.Close();
                _tcpClient.Dispose();
                _tcpClient = null;
                _stream = null;
                _ipAddress = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"断开连接失败: {ex.Message}");
            }
        }
    }
}