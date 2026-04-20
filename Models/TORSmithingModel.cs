using System;
using System.Collections.Generic;
using System.Linq;
using NLog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TOR_Core.CharacterDevelopment;
using TOR_Core.Extensions;
using TOR_Core.Utilities;

namespace TOR_Core.Models
{
	// Token: 0x02000099 RID: 153
	public class TORSmithingModel : DefaultSmithingModel
	{
		// Token: 0x0600040E RID: 1038 RVA: 0x00021AB4 File Offset: 0x0001FCB4
		public virtual bool IsCultureAppropriateOrder(string templateId, string cultureId)
		{
			bool flag = !templateId.StartsWith("tor_");
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				HashSet<TemplateWeaponCategory> hashSet2;
				HashSet<TemplateWeaponCategory> hashSet = (TORSmithingModel.CultureAllowedCategories.TryGetValue(cultureId, out hashSet2) ? hashSet2 : TORSmithingModel.CultureAllowedCategories["empire"]);
				TemplateWeaponCategory templateWeaponCategory;
				bool flag3 = TORSmithingModel.TemplateCategoryMap.TryGetValue(templateId, out templateWeaponCategory);
				flag2 = flag3 && hashSet.Contains(templateWeaponCategory);
			}
			return flag2;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00021B24 File Offset: 0x0001FD24
		public override int GetEnergyCostForRefining(ref Crafting.RefiningFormula refineFormula, Hero hero)
		{
			int energyCostForRefining = base.GetEnergyCostForRefining(ref refineFormula, hero);
			return this.ApplyEnergyCostModifiers(energyCostForRefining, hero);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00021B48 File Offset: 0x0001FD48
		public override int GetEnergyCostForSmelting(ItemObject item, Hero hero)
		{
			int energyCostForSmelting = base.GetEnergyCostForSmelting(item, hero);
			return this.ApplyEnergyCostModifiers(energyCostForSmelting, hero);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00021B6C File Offset: 0x0001FD6C
		public override int GetEnergyCostForSmithing(ItemObject item, Hero hero)
		{
			int energyCostForSmithing = base.GetEnergyCostForSmithing(item, hero);
			return this.ApplyEnergyCostModifiers(energyCostForSmithing, hero);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00021B90 File Offset: 0x0001FD90
		private int ApplyEnergyCostModifiers(int value, Hero hero)
		{
			bool flag = hero.HasCareer(TORCareers.Runelord);
			if (flag)
			{
				bool flag2 = Hero.MainHero.HasCareerChoice("ForgefireBurningPassive3");
				if (flag2)
				{
					float num = (float)value * 0.4f;
					value -= MathF.Round(num);
				}
			}
			bool flag3 = hero.PartyBelongedTo != null && hero.PartyBelongedTo.HasBlessing("cult_of_grungni");
			if (flag3)
			{
				float num2 = (float)value * 0.25f;
				value -= MathF.Round(num2);
			}
			return value;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00021C14 File Offset: 0x0001FE14
		public override IEnumerable<Crafting.RefiningFormula> GetRefiningFormulas(Hero weaponsmith)
		{
			IEnumerable<Crafting.RefiningFormula> enumerable = base.GetRefiningFormulas(weaponsmith);
			bool flag = weaponsmith.HasCareer(TORCareers.Runelord);
			if (flag)
			{
				List<Crafting.RefiningFormula> list = new List<Crafting.RefiningFormula>();
				foreach (Crafting.RefiningFormula refiningFormula in enumerable)
				{
					bool flag2 = weaponsmith.HasCareerChoice("ForgefireBurningPassive1") && refiningFormula.Output == CraftingMaterials.Charcoal;
					if (flag2)
					{
						Crafting.RefiningFormula refiningFormula2 = new Crafting.RefiningFormula(refiningFormula.Input1, refiningFormula.Input1Count, refiningFormula.Input2, refiningFormula.Input2Count, refiningFormula.Output, refiningFormula.OutputCount + 1, CraftingMaterials.IronOre, 0);
						list.Add(refiningFormula2);
					}
					else
					{
						bool flag3 = weaponsmith.HasCareerChoice("ForgefireBurningPassive2");
						bool flag4 = flag3;
						if (flag4)
						{
							CraftingMaterials output = refiningFormula.Output;
							bool flag5 = output - CraftingMaterials.Iron1 <= 3;
							flag4 = flag5;
						}
						bool flag6 = flag4;
						if (flag6)
						{
							Crafting.RefiningFormula refiningFormula3 = new Crafting.RefiningFormula(refiningFormula.Input1, refiningFormula.Input1Count, refiningFormula.Input2, refiningFormula.Input2Count, refiningFormula.Output, refiningFormula.OutputCount * 2, CraftingMaterials.IronOre, 0);
							list.Add(refiningFormula3);
						}
						else
						{
							list.Add(refiningFormula);
						}
					}
				}
				enumerable = list;
			}
			return enumerable;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00021D84 File Offset: 0x0001FF84
		public virtual void ValidateHiddenCraftingTemplates()
		{
			List<string> list = new List<string>();
			List<CraftingTemplate> list2 = new List<CraftingTemplate>();
			foreach (CraftingTemplate craftingTemplate in CraftingTemplate.All)
			{
				bool flag = craftingTemplate.StringId == "tor_dual_wield_mainhand";
				if (flag)
				{
					list.Add(craftingTemplate.StringId);
					TORCommon.Log("TORSmithingModel : invalid crafting template : " + craftingTemplate.ToString() + ". Dual wield hidden from player despite accessible pieces.", LogLevel.Info);
				}
				else
				{
					bool flag2 = true;
					bool flag3 = true;
					bool flag4 = true;
					bool flag5 = true;
					PieceData[] buildOrders = craftingTemplate.BuildOrders;
					foreach (PieceData pieceData in buildOrders)
					{
						switch (pieceData.PieceType)
						{
						case CraftingPiece.PieceTypes.Blade:
							flag3 = false;
							break;
						case CraftingPiece.PieceTypes.Guard:
							flag4 = false;
							break;
						case CraftingPiece.PieceTypes.Handle:
							flag2 = false;
							break;
						case CraftingPiece.PieceTypes.Pommel:
							flag5 = false;
							break;
						}
					}
					foreach (CraftingPiece craftingPiece in craftingTemplate.Pieces)
					{
						switch (craftingPiece.PieceType)
						{
						case CraftingPiece.PieceTypes.Blade:
							if (!flag3 && !craftingPiece.IsHiddenOnDesigner && craftingPiece.PieceTier < 6)
							{
								flag3 = true;
							}
							break;
						case CraftingPiece.PieceTypes.Guard:
							if (!flag4 && !craftingPiece.IsHiddenOnDesigner && craftingPiece.PieceTier < 6)
							{
								flag4 = true;
							}
							break;
						case CraftingPiece.PieceTypes.Handle:
							if (!flag2 && !craftingPiece.IsHiddenOnDesigner && craftingPiece.PieceTier < 6)
							{
								flag2 = true;
							}
							break;
						case CraftingPiece.PieceTypes.Pommel:
							if (!flag5 && !craftingPiece.IsHiddenOnDesigner && craftingPiece.PieceTier < 6)
							{
								flag5 = true;
							}
							break;
						}
					}
					bool flag6 = flag2 && flag3 && flag4 && flag5;
					if (flag6)
					{
						list2.Add(craftingTemplate);
					}
					else
					{
						list.Add(craftingTemplate.StringId);
						TORCommon.Log("TORSmithingModel : invalid crafting template : " + craftingTemplate.ToString() + ". Template hidden from player due to piece categories with no accessible pieces.", LogLevel.Info);
					}
				}
			}
			bool flag7 = list2.Any<CraftingTemplate>();
			if (flag7)
			{
				TORSmithingModel.ValidPlayerCraftingTemplates = list2;
				string templateList = "TORSmithingModel : Valid crafting templates are :";
				TORSmithingModel.ValidPlayerCraftingTemplates.ForEach(delegate(CraftingTemplate x)
				{
					templateList = templateList.Add(" " + x.StringId + ",", false);
				});
				templateList = templateList.TrimEnd(new char[] { ',' });
				TORCommon.Log(templateList, LogLevel.Info);
				TORSmithingModel.templatesValidated = true;
				string oldHiddenListText = "TORSmithingModel : Previous hidden crafting templates :";
				TORSmithingModel.HiddenCraftingTemplateIds.ForEach(delegate(string x)
				{
					oldHiddenListText = oldHiddenListText.Add(" " + x + ",", false);
				});
				oldHiddenListText = oldHiddenListText.TrimEnd(new char[] { ',' });
				TORCommon.Log(oldHiddenListText, LogLevel.Info);
				bool flag8 = list.Any<string>();
				if (flag8)
				{
					TORSmithingModel.HiddenCraftingTemplateIds = list;
					string hiddenTemplateListText = "TORSmithingModel : Hidden crafting templates are :";
					list.ForEach(delegate(string x)
					{
						hiddenTemplateListText = hiddenTemplateListText.Add(" " + x + ",", false);
					});
					hiddenTemplateListText = hiddenTemplateListText.TrimEnd(new char[] { ',' });
					TORCommon.Log(hiddenTemplateListText, LogLevel.Info);
				}
				else
				{
					TORCommon.Log("TORSmithingModel : No new crafting templates to hide.", LogLevel.Info);
				}
				return;
			}
			string text = "TORSmithingModel : No valid crafting templates found. Pieces of all categories are hidden or of tiers above 5 for all templates. Smithy will be empty.";
			TORCommon.Log(text, LogLevel.Error);
			throw new MBIllegalValueException(text);
		}

		// Token: 0x040001C1 RID: 449
		public static bool templatesValidated = false;

		// Token: 0x040001C2 RID: 450
		public static List<string> HiddenCraftingTemplateIds = new List<string>(4) { "tor_large_monster_weapon_template", "tor_dual_wield_mainhand", "tor_trolltwohandedmace", "tor_staff_template" };

		// Token: 0x040001C3 RID: 451
		public static List<CraftingTemplate> ValidPlayerCraftingTemplates = new List<CraftingTemplate>();

		// Token: 0x040001C4 RID: 452
		private static readonly Dictionary<string, TemplateWeaponCategory> TemplateCategoryMap = new Dictionary<string, TemplateWeaponCategory>
		{
			{
				"tor_orc_twohandedsword_template",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_orc_axe_template",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_orc_sword_template",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_orc_mace_template",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_orc_polearm_template",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_orctwohandedaxe",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_orc_staff_template",
				TemplateWeaponCategory.OrcWeapon
			},
			{
				"tor_sword_template",
				TemplateWeaponCategory.Sword
			},
			{
				"tor_twohandedswords_template",
				TemplateWeaponCategory.Sword
			},
			{
				"tor_rapier_template",
				TemplateWeaponCategory.Sword
			},
			{
				"tor_axe_template",
				TemplateWeaponCategory.Axe
			},
			{
				"tor_twohandedaxe",
				TemplateWeaponCategory.Axe
			},
			{
				"tor_dwarven_axe_template",
				TemplateWeaponCategory.DwarfWeapon
			},
			{
				"tor_mace_template",
				TemplateWeaponCategory.Mace
			},
			{
				"tor_twohandedmace",
				TemplateWeaponCategory.Mace
			},
			{
				"tor_polearm_template",
				TemplateWeaponCategory.Polearm
			},
			{
				"tor_scythe_template",
				TemplateWeaponCategory.Polearm
			},
			{
				"tor_lance_template",
				TemplateWeaponCategory.Polearm
			}
		};

		// Token: 0x040001C5 RID: 453
		private static readonly Dictionary<string, HashSet<TemplateWeaponCategory>> CultureAllowedCategories = new Dictionary<string, HashSet<TemplateWeaponCategory>>
		{
			{
				"sturgia",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Axe,
					TemplateWeaponCategory.Mace,
					TemplateWeaponCategory.DwarfWeapon
				}
			},
			{
				"battania",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Sword,
					TemplateWeaponCategory.Polearm
				}
			},
			{
				"eonir",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Sword,
					TemplateWeaponCategory.Polearm
				}
			},
			{
				"aserai",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.OrcWeapon,
					TemplateWeaponCategory.Axe,
					TemplateWeaponCategory.Mace
				}
			},
			{
				"empire",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Sword,
					TemplateWeaponCategory.Axe,
					TemplateWeaponCategory.Mace,
					TemplateWeaponCategory.Polearm
				}
			},
			{
				"vlandia",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Sword,
					TemplateWeaponCategory.Axe,
					TemplateWeaponCategory.Mace,
					TemplateWeaponCategory.Polearm
				}
			},
			{
				"khuzait",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Sword,
					TemplateWeaponCategory.Axe,
					TemplateWeaponCategory.Mace,
					TemplateWeaponCategory.Polearm
				}
			},
			{
				"mousillon",
				new HashSet<TemplateWeaponCategory>
				{
					TemplateWeaponCategory.Sword,
					TemplateWeaponCategory.Axe,
					TemplateWeaponCategory.Mace,
					TemplateWeaponCategory.Polearm
				}
			}
		};
	}
}
