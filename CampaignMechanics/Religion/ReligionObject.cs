using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics.Religion
{
	// Token: 0x020001D6 RID: 470
	public class ReligionObject : MBObjectBase
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0008B2D0 File Offset: 0x000894D0
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x0008B2D8 File Offset: 0x000894D8
		public TextObject Name { get; set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0008B2E1 File Offset: 0x000894E1
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x0008B2E9 File Offset: 0x000894E9
		public TextObject DeityName { get; set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0008B2F2 File Offset: 0x000894F2
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0008B2FA File Offset: 0x000894FA
		public TextObject LoreText { get; private set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0008B303 File Offset: 0x00089503
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0008B30B File Offset: 0x0008950B
		public TextObject BlessingEffectDescription { get; private set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0008B314 File Offset: 0x00089514
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x0008B31C File Offset: 0x0008951C
		public TextObject BlessingEffectName { get; private set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x0008B325 File Offset: 0x00089525
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x0008B32D File Offset: 0x0008952D
		public CultureObject Culture { get; private set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x0008B336 File Offset: 0x00089536
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x0008B33E File Offset: 0x0008953E
		public List<ReligionObject> HostileReligions { get; private set; } = new List<ReligionObject>();

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x0008B347 File Offset: 0x00089547
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x0008B34F File Offset: 0x0008954F
		public List<CharacterObject> ReligiousTroops { get; private set; } = new List<CharacterObject>();

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x0008B358 File Offset: 0x00089558
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x0008B360 File Offset: 0x00089560
		public List<CharacterObject> EliteUnits { get; private set; } = new List<CharacterObject>();

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x0008B369 File Offset: 0x00089569
		// (set) Token: 0x06000EFE RID: 3838 RVA: 0x0008B371 File Offset: 0x00089571
		public List<ItemObject> ReligiousArtifacts { get; private set; } = new List<ItemObject>();

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0008B37A File Offset: 0x0008957A
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x0008B382 File Offset: 0x00089582
		public List<string> InitialClans { get; private set; } = new List<string>();

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x0008B38B File Offset: 0x0008958B
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x0008B393 File Offset: 0x00089593
		public Pantheon Pantheon { get; private set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x0008B39C File Offset: 0x0008959C
		public static MBReadOnlyList<ReligionObject> All
		{
			get
			{
				return ReligionObject._all ?? new MBReadOnlyList<ReligionObject>();
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0008B3AC File Offset: 0x000895AC
		public static void FillAll()
		{
			ReligionObject._all = MBObjectManager.Instance.GetObjectTypeList<ReligionObject>();
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x0008B3BD File Offset: 0x000895BD
		public MBReadOnlyList<Hero> CurrentFollowers
		{
			get
			{
				return new MBReadOnlyList<Hero>(Hero.AllAliveHeroes.Where((Hero x) => x.GetDominantReligion() == this).ToList<Hero>());
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x0008B3DF File Offset: 0x000895DF
		public string EncyclopediaLink
		{
			get
			{
				return Campaign.Current.EncyclopediaManager.GetIdentifier(typeof(ReligionObject)) + "-" + base.StringId;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x0008B40A File Offset: 0x0008960A
		public TextObject EncyclopediaLinkWithName
		{
			get
			{
				return HyperlinkTexts.GetSettlementHyperlinkText(this.EncyclopediaLink, this.Name);
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0008B420 File Offset: 0x00089620
		public float GetHostilityFactor(ReligionObject other)
		{
			bool flag = other == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				num = (this.HostileReligions.Contains(other) ? (-0.5f) : 0f);
			}
			return num;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0008B45C File Offset: 0x0008965C
		public override void Deserialize(MBObjectManager objectManager, XmlNode node)
		{
			base.Deserialize(objectManager, node);
			this.Name = new TextObject(node.Attributes.GetNamedItem("Name").Value, null);
			this.DeityName = new TextObject(node.Attributes.GetNamedItem("DeityName").Value, null);
			this.Culture = MBObjectManager.Instance.ReadObjectReferenceFromXml<CultureObject>("Culture", node);
			this.Pantheon = (Pantheon)Enum.Parse(typeof(Pantheon), node.Attributes.GetNamedItem("Pantheon").Value);
			this.LoreText = GameTexts.FindText("tor_religion_description", base.StringId);
			TextObject textObject;
			bool flag = GameTexts.TryGetText("tor_religion_blessing_name", out textObject, base.StringId);
			if (flag)
			{
				this.BlessingEffectName = textObject;
			}
			TextObject textObject2;
			bool flag2 = GameTexts.TryGetText("tor_religion_blessing_effect_description", out textObject2, base.StringId);
			if (flag2)
			{
				this.BlessingEffectDescription = textObject2;
			}
			bool hasChildNodes = node.HasChildNodes;
			if (hasChildNodes)
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					bool flag3 = xmlNode.Name == "HostileReligions";
					if (flag3)
					{
						foreach (object obj2 in xmlNode.ChildNodes)
						{
							XmlNode xmlNode2 = (XmlNode)obj2;
							bool flag4 = xmlNode2.Name == "HostileReligion";
							if (flag4)
							{
								ReligionObject religionObject = MBObjectManager.Instance.ReadObjectReferenceFromXml<ReligionObject>("id", xmlNode2);
								bool flag5 = religionObject != null;
								if (flag5)
								{
									this.HostileReligions.Add(religionObject);
								}
							}
						}
					}
					bool flag6 = xmlNode.Name == "Followers";
					if (flag6)
					{
						foreach (object obj3 in xmlNode.ChildNodes)
						{
							XmlNode xmlNode3 = (XmlNode)obj3;
							bool flag7 = xmlNode3.Name == "FollowerClan";
							if (flag7)
							{
								string value = xmlNode3.Attributes.GetNamedItem("stringId").Value;
								bool flag8 = !string.IsNullOrWhiteSpace(value) && !this.InitialClans.Contains(value);
								if (flag8)
								{
									this.InitialClans.Add(value);
								}
							}
						}
					}
					bool flag9 = xmlNode.Name == "ReligiousTroops";
					if (flag9)
					{
						foreach (object obj4 in xmlNode.ChildNodes)
						{
							XmlNode xmlNode4 = (XmlNode)obj4;
							bool flag10 = xmlNode4.Name == "ReligiousTroop";
							if (flag10)
							{
								CharacterObject characterObject = MBObjectManager.Instance.ReadObjectReferenceFromXml<CharacterObject>("id", xmlNode4);
								bool flag11 = characterObject != null;
								if (flag11)
								{
									this.ReligiousTroops.Add(characterObject);
								}
							}
						}
					}
					bool flag12 = xmlNode.Name == "EliteUnits";
					if (flag12)
					{
						foreach (object obj5 in xmlNode.ChildNodes)
						{
							XmlNode xmlNode5 = (XmlNode)obj5;
							bool flag13 = xmlNode5.Name == "EliteUnit";
							if (flag13)
							{
								CharacterObject characterObject2 = MBObjectManager.Instance.ReadObjectReferenceFromXml<CharacterObject>("id", xmlNode5);
								bool flag14 = characterObject2 != null;
								if (flag14)
								{
									this.EliteUnits.Add(characterObject2);
								}
							}
						}
					}
					bool flag15 = xmlNode.Name == "ReligiousArtifacts";
					if (flag15)
					{
						foreach (object obj6 in xmlNode.ChildNodes)
						{
							XmlNode xmlNode6 = (XmlNode)obj6;
							bool flag16 = xmlNode6.Name == "ArtifactItem";
							if (flag16)
							{
								ItemObject itemObject = MBObjectManager.Instance.ReadObjectReferenceFromXml<ItemObject>("id", xmlNode6);
								bool flag17 = itemObject != null;
								if (flag17)
								{
									this.ReligiousArtifacts.Add(itemObject);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04000936 RID: 2358
		private static MBReadOnlyList<ReligionObject> _all;
	}
}
