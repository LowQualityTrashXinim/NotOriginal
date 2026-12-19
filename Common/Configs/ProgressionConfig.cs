using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace NotOriginal.Common.Configs
{
	/// <summary>World-wide progression settings: biome gates, faction bonuses and vanilla boss scaling.</summary>
	public class ProgressionConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public static ProgressionConfig Instance => ModContent.GetInstance<ProgressionConfig>();

		[DefaultValue(true)]
		public bool BiomeGates;

		[Range(0, 50)]
		[Increment(5)]
		[DefaultValue(20)]
		[Slider]
		public int FactionBonus;

		[Range(0, 200)]
		[Increment(10)]
		[DefaultValue(100)]
		[Slider]
		public int VanillaBossScaling;
	}
}
