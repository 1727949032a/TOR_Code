using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TOR_Core.Utilities;

namespace TOR_Core.Ink
{
	// Token: 0x020000F0 RID: 240
	public class InkStoryManager
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00031950 File Offset: 0x0002FB50
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00031957 File Offset: 0x0002FB57
		public static string LastStoryId { get; private set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0003195F File Offset: 0x0002FB5F
		public static List<InkStory> AllStories
		{
			get
			{
				return InkStoryManager._instance._stories.Values.ToList<InkStory>();
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00031975 File Offset: 0x0002FB75
		private InkStoryManager()
		{
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0003198A File Offset: 0x0002FB8A
		public static void Initialize()
		{
			InkStoryManager._instance = new InkStoryManager();
			InkStoryManager._instance.LoadStories();
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x000319A4 File Offset: 0x0002FBA4
		private void LoadStories()
		{
			this._stories.Clear();
			string text = TORPaths.TORCoreModuleRootPath + "InkStories/";
			bool flag = Directory.Exists(text);
			if (flag)
			{
				string[] files = Directory.GetFiles(text, "*.ink");
				foreach (string text2 in files)
				{
					this._stories.Add(Path.GetFileNameWithoutExtension(text2), new InkStory(Path.GetFileNameWithoutExtension(text2), text2));
				}
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00031A24 File Offset: 0x0002FC24
		public static void ReloadStories()
		{
			InkStoryManager._instance.LoadStories();
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00031A34 File Offset: 0x0002FC34
		public static InkStory GetStory(string name)
		{
			InkStory inkStory = null;
			InkStoryManager._instance._stories.TryGetValue(name, out inkStory);
			return inkStory;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00031A5C File Offset: 0x0002FC5C
		public static void OpenStory(string name, Action<InkStory> afterClose = null)
		{
			InkStory story = InkStoryManager.GetStory(name);
			bool flag = story != null && Game.Current.GameType is Campaign;
			if (flag)
			{
				InkStoryCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<InkStoryCampaignBehavior>();
				bool flag2 = campaignBehavior != null;
				if (flag2)
				{
					campaignBehavior.OpenStory(story);
					InkStoryManager.LastStoryId = name;
					InkStoryManager._instance._action = afterClose;
				}
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00031AC0 File Offset: 0x0002FCC0
		public static void CloseCurrentStory()
		{
			bool flag = Game.Current.GameType is Campaign;
			if (flag)
			{
				InkStoryCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<InkStoryCampaignBehavior>();
				bool flag2 = campaignBehavior != null;
				if (flag2)
				{
					InkStory currentStory = campaignBehavior.CurrentStory;
					currentStory.CleanUp();
					campaignBehavior.CloseStory();
					bool flag3 = InkStoryManager._instance._action != null;
					if (flag3)
					{
						InkStoryManager._instance._action(currentStory);
					}
				}
			}
		}

		// Token: 0x040002AC RID: 684
		private static InkStoryManager _instance;

		// Token: 0x040002AD RID: 685
		private Dictionary<string, InkStory> _stories = new Dictionary<string, InkStory>();

		// Token: 0x040002AE RID: 686
		private Action<InkStory> _action;
	}
}
