using SentinelFIM.Core.Hashing;
using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Infrastructure.Hashing
{
	public class HashProviderFactory : IHashProviderFactory
	{
		private readonly IEnumerable<IHashProvider> _hashProviders;
		public HashProviderFactory(IEnumerable<IHashProvider> hashProviders)
		{
			_hashProviders = hashProviders;
		}


		public IHashProvider Create(string algorithm)
		{
			var providerInstance = _hashProviders.FirstOrDefault(p => p.Algorithm.Equals(algorithm, StringComparison.OrdinalIgnoreCase));

			return providerInstance ?? throw new ArgumentException($"No hash provider found for identifier '{algorithm}'", nameof(algorithm));
		}
	}
}
