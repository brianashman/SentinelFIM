using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Identifiers;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SentinelFIM.Infrastructure.Hashing
{
	public class SHA384HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA384;

		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(SHA384.HashData(stream));
	}
}
