using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>Per-enemy flags that only the local player needs.</summary>
	public class Wave6HitNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool pagedByMe;
	}
}
