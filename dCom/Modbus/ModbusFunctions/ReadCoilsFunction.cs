using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read coil functions/requests.
    /// </summary>
    public class ReadCoilsFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadCoilsFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
		public ReadCoilsFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

        /// <inheritdoc/>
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
            int remaining = readParams.Quantity;
            ushort address = readParams.StartAddress;
            int byteCount = response[8];

            for (int i = 0; i < byteCount && remaining > 0; i++)
            {
                byte currentByte = response[9 + i];

                int bitIndex = 0;
                while (bitIndex < 8 && remaining > 0)
                {
                    ushort bitValue = (ushort)(currentByte & 0x01);

                    result.Add(
                        new Tuple<PointType, ushort>(PointType.DIGITAL_OUTPUT, address),
                        bitValue
                    );

                    currentByte >>= 1;
                    address++;
                    remaining--;
                    bitIndex++;
                }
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