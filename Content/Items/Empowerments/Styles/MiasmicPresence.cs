using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Empowerments.Styles
{
	/// <summary>Every 1.8s, inflicts 2 Toxin on every enemy within 10 tiles.</summary>
	public class MiasmicPresence : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.05f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Miasma(p, 10f, Affliction.Toxin, 2, Kit.WorldTier()));
		}
	}
}
