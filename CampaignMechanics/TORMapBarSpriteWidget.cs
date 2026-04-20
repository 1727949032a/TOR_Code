using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.GauntletUI;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TOR_Core.CampaignMechanics.CustomResources;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A8 RID: 424
	public class TORMapBarSpriteWidget : IconBrushWidget
	{
		// Token: 0x06000C85 RID: 3205 RVA: 0x0007627D File Offset: 0x0007447D
		public TORMapBarSpriteWidget(UIContext context)
			: base(context)
		{
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00076288 File Offset: 0x00074488
		protected override void OnLateUpdate(float dt)
		{
			bool flag = base.IconID == "resources";
			if (flag)
			{
				bool flag2 = Game.Current.GameType is Campaign && Hero.MainHero != null;
				if (flag2)
				{
					CustomResource cultureSpecificCustomResource = Hero.MainHero.GetCultureSpecificCustomResource();
					bool flag3 = cultureSpecificCustomResource != null;
					if (flag3)
					{
						base.Sprite = base.Context.SpriteData.GetSprite(cultureSpecificCustomResource.SmallIconName);
					}
				}
			}
		}
	}
}
