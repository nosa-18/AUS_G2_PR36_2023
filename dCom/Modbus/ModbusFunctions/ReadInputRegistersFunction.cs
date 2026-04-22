using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read input registers functions/requests.
    /// </summary>
    public class ReadInputRegistersFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadInputRegistersFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public ReadInputRegistersFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

        /// <inheritdoc />
        public override byte[] PackRequest()
        {
            //TO DO: IMPLEMENT
            var readParams = (ModbusReadCommandParameters)CommandParameters;
            byte[] request = new byte[12];

            WriteShort(request, 0, CommandParameters.TransactionId);
            WriteShort(request, 2, CommandParameters.ProtocolId);
            WriteShort(request, 4, CommandParameters.Length);

            request[6] = CommandParameters.UnitId;
            request[7] = CommandParameters.FunctionCode;

            WriteShort(request, 8, readParams.StartAddress);
            WriteShort(request, 10, readParams.Quantity);

            return request;
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            //TO DO: IMPLEMENT
            var result = new Dictionary<Tuple<PointType, ushort>, ushort>();

            if ((response[7] & 0x80) != 0)
            {
                HandeException(response[8]);
                return result;
            }

            var readParams = (ModbusReadCommandParameters)CommandParameters;
            ushort baseAddress = readParams.StartAddress;

            int byteCount = response[8];
            int index = 9;
            int registerIndex = 0;

            while (index < 9 + byteCount)
            {
                ushort highByte = response[index];
                ushort lowByte = response[index + 1];

                ushort combinedValue = (ushort)((highByte << 8) | lowByte);

                result.Add(
                    new Tuple<PointType, ushort>(PointType.ANALOG_INPUT, (ushort)(baseAddress + registerIndex)),
                    combinedValue
                );

                index += 2;
                registerIndex++;
            }

            return result;
        }
        private void WriteShort(byte[] buffer, int offset, int value)
        {
            var bytes = BitConverter.GetBytes(
                IPAddress.HostToNetworkOrder((short)value)
            );

            Buffer.BlockCopy(bytes, 0, buffer, offset, 2);
        }
    }
}