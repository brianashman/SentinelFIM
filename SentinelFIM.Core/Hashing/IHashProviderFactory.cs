using System;
using System.Collections.Generic;
using System.Text;

namespace SentinelFIM.Core.Hashing
{
	public interface IHashProviderFactory
	{
		IHashProvider Create(string algorithm);
	}
}
