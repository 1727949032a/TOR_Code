using System;
using System.Collections.Generic;
using NLog;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TOR_Core.Extensions;

namespace TOR_Core.Utilities
{
	// Token: 0x0200004F RID: 79
	public class TORParticleSystem
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x00008808 File Offset: 0x00006A08
		public static List<ParticleSystem> ApplyParticleToAgent(Agent agent, string particleId, out List<GameEntity> childEntities, TORParticleSystem.ParticleIntensity intensity = TORParticleSystem.ParticleIntensity.High, bool rootOnly = false)
		{
			List<ParticleSystem> list = new List<ParticleSystem>();
			childEntities = new List<GameEntity>();
			bool flag = intensity == TORParticleSystem.ParticleIntensity.Undefined;
			if (flag)
			{
				TORCommon.Log("Attempted to give an agent a particle with undefined intensity.", LogLevel.Warn);
			}
			else
			{
				int[] array;
				if (rootOnly)
				{
					array = new int[] { 1 };
				}
				else
				{
					array = new int[]
					{
						0, 1, 2, 3, 5, 6, 7, 9, 12, 13,
						15, 17, 22, 24
					};
				}
				byte b = 0;
				while ((TORParticleSystem.ParticleIntensity)b < (TORParticleSystem.ParticleIntensity)array.Length / intensity)
				{
					GameEntity gameEntity;
					ParticleSystem particleSystem = TORParticleSystem.ApplyParticleToAgentBone(agent, particleId, (sbyte)array[(int)b], out gameEntity, 0f, default(Vec3));
					bool flag2 = particleSystem != null && gameEntity != null;
					if (flag2)
					{
						list.Add(particleSystem);
						childEntities.Add(gameEntity);
					}
					b += 1;
				}
			}
			return list;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000088E4 File Offset: 0x00006AE4
		public static ParticleSystem ApplyParticleToAgentBone(Agent agent, string particleId, sbyte boneIndex, out GameEntity childEntity, float elevationOffset = 0f, Vec3 rotationOffset = default(Vec3))
		{
			childEntity = null;
			bool flag = !agent.HasUsableVisuals();
			ParticleSystem particleSystem;
			if (flag)
			{
				particleSystem = null;
			}
			else
			{
				Mission mission = Mission.Current;
				Scene scene = ((mission != null) ? mission.Scene : null);
				bool flag2 = scene == null;
				if (flag2)
				{
					particleSystem = null;
				}
				else
				{
					Skeleton skeleton = agent.AgentVisuals.GetSkeleton();
					bool flag3 = skeleton == null;
					if (flag3)
					{
						particleSystem = null;
					}
					else
					{
						childEntity = GameEntity.CreateEmpty(scene, true, true, true);
						Mat3 identity = Mat3.Identity;
						Vec3 vec = new Vec3(0f, 0f, 0f, -1f);
						MatrixFrame matrixFrame = new MatrixFrame(in identity, in vec);
						matrixFrame.rotation.RotateAboutSide(rotationOffset.x.ToRadians());
						matrixFrame.rotation.RotateAboutForward(rotationOffset.y.ToRadians());
						matrixFrame.rotation.RotateAboutUp(rotationOffset.z.ToRadians());
						matrixFrame.Elevate(elevationOffset);
						ParticleSystem particleSystem2 = ParticleSystem.CreateParticleSystemAttachedToEntity(particleId, childEntity, ref matrixFrame);
						bool flag4 = particleSystem2 == null;
						if (flag4)
						{
							TORCommon.Log("Attempted to apply a null particle to agent bone. Particle ID: " + particleId + ". Agent name: " + agent.Name, LogLevel.Warn);
							childEntity.Remove(0);
							childEntity = null;
							particleSystem = null;
						}
						else
						{
							agent.AgentVisuals.AddChildEntity(childEntity);
							skeleton.AddComponentToBone(boneIndex, particleSystem2);
							particleSystem = particleSystem2;
						}
					}
				}
			}
			return particleSystem;
		}

		// Token: 0x02000345 RID: 837
		public enum ParticleIntensity
		{
			// Token: 0x04000EF4 RID: 3828
			Undefined,
			// Token: 0x04000EF5 RID: 3829
			High,
			// Token: 0x04000EF6 RID: 3830
			Medium,
			// Token: 0x04000EF7 RID: 3831
			Low = 14
		}
	}
}
