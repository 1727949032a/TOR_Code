using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TOR_Core.CampaignMechanics.Crafting
{
	// Token: 0x0200021D RID: 541
	internal class EnchantingIngredientWidget : RichTextWidget
	{
		// Token: 0x06001268 RID: 4712 RVA: 0x000A7260 File Offset: 0x000A5460
		public EnchantingIngredientWidget(UIContext context)
			: base(context)
		{
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000A726C File Offset: 0x000A546C
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			int num;
			bool flag = int.TryParse(base.Text, out num) && num < 0;
			if (flag)
			{
				base.Brush = base.Context.GetBrush("TorEnchantingIngredientRed");
			}
			base.Brush.FontSize = 30;
			base.OnRender(twoDimensionContext, drawContext);
		}
	}
}
