using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core.ViewModelCollection.Information;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.CustomResources
{
	// Token: 0x020001EF RID: 495
	public static class FavorHelper
	{
		// Token: 0x06000FE0 RID: 4064 RVA: 0x0009157C File Offset: 0x0008F77C
		public static List<TooltipProperty> GetFavorInfo()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			bool flag = Hero.MainHero.GetCustomResourceValue("Prestige") > 0f;
			if (flag)
			{
				CustomResource resourceObject = CustomResourceManager.GetResourceObject("Prestige");
				list.Add(new TooltipProperty(resourceObject.GetCustomResourceIconAsText(false), new Func<string>(Hero.MainHero.GetCustomResourceValue(resourceObject.StringId).ToString), 3, false, TooltipProperty.TooltipPropertyFlags.Title));
			}
			return list;
		}
	}
}
