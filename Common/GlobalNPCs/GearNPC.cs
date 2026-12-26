using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>What <see cref="Templates.GearAccessory"/> items leave on enemies: rust, dents, charge and weight.</summary>
	public class GearNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		/// <summary>Stacks, and ticks until they are gone.</summary>
		public int rust, rustTime, dents, dentTime;
		/// <summary>Ticks left.</summary>
		public int charged, weighed;

		public void AddRust() {
			rust = Math.Min(10, rust + 1);
			rustTime = 300;
		}

		public void AddDent() {
			dents = Math.Min(4, dents + 1);
			dentTime = 240;
		}

		public override void PostAI(NPC npc) {
			if (rustTime > 0 && --rustTime == 0) rust = 0;
			if (dentTime > 0 && --dentTime == 0) dents = 0;
			if (charged > 0) {
				charged--;
				if (Main.rand.NextBool(8)) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Electric, Scale: 0.6f);
			}
			if (weighed <= 0) return;
			weighed--;
			// Taking back part of the movement slows any AI without fighting it.
			if (!npc.boss && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type] && npc.realLife < 0) npc.position.X -= npc.velocity.X * 0.4f;
			if (Main.rand.NextBool(8)) Dust.NewDust(npc.BottomLeft, npc.width, 4, DustID.Lead);
		}
	}
}
