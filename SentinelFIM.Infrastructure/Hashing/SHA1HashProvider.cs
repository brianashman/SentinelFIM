using SentinelFIM.Core.Hashing;
using SentinelFIM.Core.Identifiers;
using System.Security.Cryptography;

namespace SentinelFIM.Infrastructure.Hashing
{
	public class SHA1HashProvider : IHashProvider
	{
		public string Algorithm => AlgorithmType.SHA1;


		public string ComputeHash(Stream stream) =>
			Convert.ToHexString(SHA1.HashData(stream));
	}
}
