using System;
using NLog;
using SandBox;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem.Load;
using TOR_Core.CampaignMechanics.CharacterCreation;
using TOR_Core.Utilities;

namespace TOR_Core.GameManagers
{
	// Token: 0x02000123 RID: 291
	internal class TorCampaignGameManager : SandBoxGameManager
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0003B0B0 File Offset: 0x000392B0
		public TorCampaignGameManager(SandBoxGameManager.CampaignCreatorDelegate campaignCreator)
			: base(campaignCreator)
		{
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0003B0BB File Offset: 0x000392BB
		public TorCampaignGameManager(LoadResult loadedGameResult)
			: base(loadedGameResult)
		{
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0003B0C6 File Offset: 0x000392C6
		public override void OnLoadFinished()
		{
			this.LaunchCharacterCreation();
			base.IsLoaded = true;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0003B0D8 File Offset: 0x000392D8
		private void LaunchCharacterCreation()
		{
			CampaignEvents.OnCharacterCreationInitializedEvent.AddNonSerializedListener(this, new Action<CharacterCreationManager>(this.OnCharacterCreationInitialized));
			CharacterCreationState characterCreationState = Game.Current.GameStateManager.CreateState<CharacterCreationState>();
			Game.Current.GameStateManager.CleanAndPushState(characterCreationState, 0);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0003B120 File Offset: 0x00039320
		private void OnCharacterCreationInitialized(CharacterCreationManager manager)
		{
			manager.RegisterCharacterCreationContentHandler(new TORCharacterCreationContentHandler(), 0);
			TORCommon.Log("[TOR Campaign] Registered TORCharacterCreationContentHandler", LogLevel.Info);
		}
	}
}
