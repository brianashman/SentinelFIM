using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Identifiers;
using System.Security.Cryptography;

namespace SentinelFIM.Infrastructure.Hashing
{
	public class SHA512HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA512;

		public string ComputeHash(Stream stream)
		{
			return Convert.ToHexString(SHA512.HashData(stream));
		}
	}
}
