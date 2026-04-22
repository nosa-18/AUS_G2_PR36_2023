using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus write single register functions/requests.
    /// </summary>
    public class WriteSingleRegisterFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WriteSingleRegisterFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public WriteSingleRegisterFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusWriteCommandParameters));
        }

        /// <inheritdoc />
        public override byte[] PackRequest()
        {
            //TO DO: IMPLEMENT
            var writeParams = (ModbusWriteCommandParameters)CommandParameters;
            byte[] request = new byte[12];

            WriteShort(request, 0, CommandParameters.TransactionId);
            WriteShort(request, 2, CommandParameters.ProtocolId);
            WriteShort(request, 4, CommandParameters.Length);

            request[6] = CommandParameters.UnitId;
            request[7] = CommandParameters.FunctionCode;

            WriteShort(request, 8, writeParams.OutputAddress);
            WriteShort(request, 10, writeParams.Value);

            return request;
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            //TO DO: IMPLEMENT
            var result = new Dictionary<Tuple<PointType, ushort>, ushort>();

            // Standardna Modbus provera greške
            if ((response[7] & 0x80) != 0)
            {
                HandeException(response[8]);
                return result;
            }

            ushort address = ReadShort(response, 8);
            ushort value = ReadShort(response, 10);

            result.Add(
                new Tuple<PointType, ushort>(PointType.ANALOG_OUTPUT, address),
                value
            );

            return result;
        }
        private void WriteShort(byte[] buffer, int offset, int value)
        {
            var bytes = BitConverter.GetBytes(
                IPAddress.HostToNetworkOrder((short)value)
            );

            Buffer.BlockCopy(bytes, 0, buffer, offset, 2);
        }

        private ushort ReadShort(byte[] buffer, int offset)
        {
            short raw = BitConverter.ToInt16(buffer, offset);
            return (ushort)IPAddress.NetworkToHostOrder(raw);
        }
    }
}