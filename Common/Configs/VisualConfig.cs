using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace NotOriginal.Common.Configs
{
	/// <summary>How much of the mod's effects each player sees (see Common/Effects/Fx.cs). Only looks: nothing here changes a number.</summary>
	public class VisualConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ClientSide;

		public static VisualConfig Instance => ModContent.GetInstance<VisualConfig>();

		/// <summary>Brightness and amount of everything below, in percent. 0 turns it all off.</summary>
		[Range(0, 150)]
		[Increment(10)]
		[DefaultValue(100)]
		[Slider]
		public int Strength;

		[DefaultValue(true)]
		public bool Trails;

		/// <summary>Stars, rings and blasts of dust, see Common/Effects/DustArt.cs.</summary>
		[DefaultValue(true)]
		public bool Dust;

		[DefaultValue(true)]
		public bool Impacts;

		[DefaultValue(true)]
		public bool Triggers;

		[DefaultValue(true)]
		public bool Worn;

		[DefaultValue(true)]
		public bool Drops;

		[DefaultValue(true)]
		public bool Shake;
	}
}
