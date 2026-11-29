using SentinelFIM.Core.Baseline;

namespace SentinelFIM.Core.Export
{
	public interface IExporter
	{
		void Export(BaselineEntry result);
	}
}
