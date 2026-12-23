// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Depra.Sound.Unity.Builtin
{
	internal static class UnityAudioRegistry
	{
		private static readonly List<UnityAudioSource> SOURCES = new();
		private static readonly HashSet<AudioMixerGroup> PAUSED_GROUPS = new();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reset()
		{
			SOURCES.Clear();
			PAUSED_GROUPS.Clear();
		}

		public static void Add(UnityAudioSource source) => SOURCES.Add(source);

		public static void Remove(UnityAudioSource source) => SOURCES.Remove(source);

		public static bool IsPaused(AudioMixerGroup group) => group && PAUSED_GROUPS.Contains(group);

		public static void SetPaused(AudioMixerGroup group, bool paused)
		{
			if (paused)
			{
				PAUSED_GROUPS.Add(group);
			}
			else
			{
				PAUSED_GROUPS.Remove(group);
			}

			foreach (var source in SOURCES)
			{
				if (source.Group == group)
				{
					source.SetPaused(paused);
				}
			}
		}

		public static void Stop(AudioMixerGroup group)
		{
			// Stopped handlers may create or destroy sources.
			foreach (var source in SOURCES.ToArray())
			{
				if (source && source.Group == group && source.IsPlaying)
				{
					source.Stop();
				}
			}
		}
	}
}
