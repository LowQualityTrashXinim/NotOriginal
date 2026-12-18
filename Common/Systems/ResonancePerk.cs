using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Systems
{
	public enum ResonancePerk
	{
		/// <summary>Hits echo for 30% a moment later.</summary>
		Echo,
		/// <summary>Hits set enemies ablaze (Hellfire).</summary>
		Ignite,
		/// <summary>Hits chill non-boss enemies.</summary>
		Frost,
		/// <summary>Hits release two seeking shards (once every third of a second).</summary>
		Shards,
		/// <summary>Every fourth use fires an extra shot.</summary>
		Volley,
		/// <summary>Hits heal 1 life (once every third of a second).</summary>
		Vamp,
		/// <summary>+10% critical strike chance with the weapon.</summary>
		Crit,
		/// <summary>+12% attack speed with the weapon.</summary>
		Haste,
		/// <summary>+1 minion slot while held.</summary>
		Slots,
	}
}
