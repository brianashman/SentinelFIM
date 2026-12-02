using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Identifiers;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SentinelFIM.Infrastructure.Hashing
{
	public class MD5HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.MD5;

		public string ComputeHash(Stream stream) => 
			Convert.ToHexString(MD5.HashData(stream));

	}
}
