using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using TOR_Core.Utilities;

namespace TOR_Core.BattleMechanics.TriggeredEffect
{
	// Token: 0x02000257 RID: 599
	public class AnimationTriggerManager
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x000B987C File Offset: 0x000B7A7C
		public static AnimationTriggerManager Instance
		{
			get
			{
				bool flag = AnimationTriggerManager._instance == null;
				if (flag)
				{
					AnimationTriggerManager._instance = new AnimationTriggerManager();
				}
				return AnimationTriggerManager._instance;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x000B98A9 File Offset: 0x000B7AA9
		// (set) Token: 0x06001497 RID: 5271 RVA: 0x000B98B1 File Offset: 0x000B7AB1
		public List<AnimationTrigger> AnimationTriggers { get; private set; }

		// Token: 0x06001498 RID: 5272 RVA: 0x000B98BA File Offset: 0x000B7ABA
		private AnimationTriggerManager()
		{
			this.AnimationTriggers = new List<AnimationTrigger>();
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x000B98D0 File Offset: 0x000B7AD0
		public static void LoadAnimationTriggers()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<AnimationTrigger>), new XmlRootAttribute("AnimationTriggers"));
			string text = TORPaths.TORCoreModuleExtendedDataPath + AnimationTriggerManager._filename;
			bool flag = File.Exists(text);
			if (flag)
			{
				List<AnimationTrigger> list = xmlSerializer.Deserialize(File.OpenRead(text)) as List<AnimationTrigger>;
				foreach (AnimationTrigger animationTrigger in list)
				{
					AnimationTriggerManager.Instance.AnimationTriggers.Add(animationTrigger);
				}
			}
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x000B9978 File Offset: 0x000B7B78
		public static void ReloadAnimationTriggers()
		{
			AnimationTriggerManager.Instance.AnimationTriggers.Clear();
			AnimationTriggerManager.LoadAnimationTriggers();
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000B9994 File Offset: 0x000B7B94
		public static bool HasTriggersForAction(string actionName)
		{
			return AnimationTriggerManager.Instance.AnimationTriggers.Any((AnimationTrigger x) => x.ActionName == actionName);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000B99D0 File Offset: 0x000B7BD0
		public static AnimationTrigger GetTriggerForAction(string actionName)
		{
			return AnimationTriggerManager.Instance.AnimationTriggers.FirstOrDefault((AnimationTrigger x) => x.ActionName == actionName);
		}

		// Token: 0x04000B2A RID: 2858
		private static string _filename = "tor_animation_triggers.xml";

		// Token: 0x04000B2B RID: 2859
		private static AnimationTriggerManager _instance = null;
	}
}
