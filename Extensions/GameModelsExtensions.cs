using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TOR_Core.CampaignMechanics.Crafting;
using TOR_Core.Models;

namespace TOR_Core.Extensions
{
	// Token: 0x02000179 RID: 377
	public static class GameModelsExtensions
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x000680A0 File Offset: 0x000662A0
		public static TORAbilityModel GetAbilityModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORAbilityModel>().LastOrDefault<TORAbilityModel>();
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000680C4 File Offset: 0x000662C4
		public static TORFaithModel GetFaithModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORFaithModel>().LastOrDefault<TORFaithModel>();
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x000680E8 File Offset: 0x000662E8
		public static TORCustomResourceModel GetCustomResourceModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORCustomResourceModel>().LastOrDefault<TORCustomResourceModel>();
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0006810C File Offset: 0x0006630C
		public static TOREnchantmentIngredientsModel GetEnchantmentIngredientModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TOREnchantmentIngredientsModel>().LastOrDefault<TOREnchantmentIngredientsModel>();
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00068130 File Offset: 0x00066330
		public static TORCompanionTrainingModel GetCompanionTrainingModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORCompanionTrainingModel>().LastOrDefault<TORCompanionTrainingModel>();
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00068154 File Offset: 0x00066354
		public static TORHiringCompatibilityModel GetHiringCompatibilityModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORHiringCompatibilityModel>().LastOrDefault<TORHiringCompatibilityModel>();
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00068178 File Offset: 0x00066378
		public static TORReinforcementRestrictionModel GetReinforcementRestrictionModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORReinforcementRestrictionModel>().LastOrDefault<TORReinforcementRestrictionModel>();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0006819C File Offset: 0x0006639C
		public static TORSiegeEngineCalculationModel GetSiegeEngineCalculationModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORSiegeEngineCalculationModel>().LastOrDefault<TORSiegeEngineCalculationModel>();
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000681C0 File Offset: 0x000663C0
		public static TORSmithingModel GetSmithingModel(this GameModels models)
		{
			return models.GetGameModels().OfType<TORSmithingModel>().LastOrDefault<TORSmithingModel>();
		}
	}
}
