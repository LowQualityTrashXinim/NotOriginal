using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Weapons.Summon;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>Per-NPC marks used by reworked weapons. Kept on the owner's client (where the hits are computed).</summary>
	public class ReworkNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public int wispBrands;
		public int wispBrandTime;
		public int dawnMark;
		public int duskMark;
		public int knells;
		public int knellTime;
		public int shades;
		public int shadeTime;
		public int serpentHits;
		public int serpentTime;
		public int kaleidoId = -1;
		public int kaleidoHits;
		public int vineHits;
		public int vineTime;
		public int spectrumMask;
		public int spectrumTime;
		public int leafHits;
		public int leafTime;

		public override void ResetEffects(NPC npc) {
			if (wispBrandTime > 0) {
				wispBrandTime--;
			}
			if (dawnMark > 0) {
				dawnMark--;
			}
			if (duskMark > 0) {
				duskMark--;
			}
			if (knellTime > 0) {
				knellTime--;
			}
			if (shadeTime > 0) {
				shadeTime--;
			}
			if (serpentTime > 0 && --serpentTime == 0) {
				serpentHits = 0;
			}
			if (vineTime > 0 && --vineTime == 0) {
				vineHits = 0;
			}
			if (spectrumTime > 0 && --spectrumTime == 0) {
				spectrumMask = 0;
			}
			if (leafTime > 0 && --leafTime == 0) {
				leafHits = 0;
			}
		}

		// Canopic jars collect the souls of enemies that die near them. HitEffect runs on every client,
		// so the jar's owner counts it locally and syncs the jar.
		public override void HitEffect(NPC npc, NPC.HitInfo hit) {
			if (npc.life > 0 || npc.lifeMax <= 5 || npc.friendly || Main.netMode == NetmodeID.Server) {
				return;
			}
			int jar = ModContent.ProjectileType<CanopicJar>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == jar && p.owner == Main.myPlayer && Vector2.Distance(p.Center, npc.Center) < 300f && p.ModProjectile is CanopicJar j) {
					j.AddSoul();
					break;
				}
			}
		}
	}
}
