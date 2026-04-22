using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read holding registers functions/requests.
    /// </summary>
    public class ReadHoldingRegistersFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadHoldingRegistersFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public ReadHoldingRegistersFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

        /// <inheritdoc />
        public override byte[] PackRequest()
        {
            //TO DO: IMPLEMENT
            var readParams = (ModbusReadCommandParameters)CommandParameters;
            byte[] buffer = new byte[12];

            WriteShort(buffer, 0, CommandParameters.TransactionId);
            WriteShort(buffer, 2, CommandParameters.ProtocolId);
            WriteShort(buffer, 4, CommandParameters.Length);

            buffer[6] = CommandParameters.UnitId;
            buffer[7] = CommandParameters.FunctionCode;

            WriteShort(buffer, 8, readParams.StartAddress);
            WriteShort(buffer, 10, readParams.Quantity);

            return buffer;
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
            ushort startAddress = readParams.StartAddress;
            int registerCount = response[8] / 2;

            int offset = 9;

            for (int i = 0; i < registerCount; i++)
            {
                ushort high = response[offset];
                ushort low = response[offset + 1];

                ushort value = (ushort)((high << 8) | low);

                result.Add(
                    new Tuple<PointType, ushort>(PointType.ANALOG_OUTPUT, (ushort)(startAddress + i)),
                    value
                );

                offset += 2;
            }

            return result;
        }
        private void WriteShort(byte[] buffer, int offset, int value)
        {
            byte[] bytes = BitConverter.GetBytes(
                IPAddress.HostToNetworkOrder((short)value)
            );

            Buffer.BlockCopy(bytes, 0, buffer, offset, 2);
        }
    }
}