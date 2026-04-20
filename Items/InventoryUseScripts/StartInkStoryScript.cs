using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TOR_Core.Ink;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E9 RID: 233
	public class StartInkStoryScript : BaseInventoryUseScript
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x0002F684 File Offset: 0x0002D884
		public StartInkStoryScript(string[] arguments)
			: base(arguments)
		{
			bool flag = InventoryScreenHelper.GetActiveInventoryState().InventoryMode > InventoryScreenHelper.InventoryMode.Default;
			if (!flag)
			{
				string text = arguments[0];
				InkStory story = InkStoryManager.GetStory(text);
				bool flag2 = story == null;
				if (!flag2)
				{
					InkStoryCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<InkStoryCampaignBehavior>();
					InventoryScreenHelper.CloseScreen(true);
					campaignBehavior.OpenStory(story);
				}
			}
		}
	}
}
